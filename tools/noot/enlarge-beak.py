"""Writes a copy of the Pingu dog EMD with a larger beak, as input for NootFit.

Usage: enlarge-beak.py <EM020.EMD> <output EMD> <factor>

The beak is the piece of the head (mesh part 0) that reaches furthest forward (+X).
It grows about the middle of its base, so that it stays attached.
"""
import struct
import sys

source, destination, factor = sys.argv[1], sys.argv[2], float(sys.argv[3])
with open(source, "rb") as f:
    data = bytearray(f.read())

directory = struct.unpack_from("<I", data, 0)[0]
md1 = struct.unpack_from("<I", data, directory + 7 * 4)[0]
base = md1 + 12  # offsets in the mesh count from the end of its header
vertex_offset, vertex_count, _, _, triangle_offset, triangle_count = struct.unpack_from("<6I", data, base)

vertices = [list(struct.unpack_from("<3h", data, base + vertex_offset + i * 8)) for i in range(vertex_count)]

# Group the vertex positions that triangles connect.
parents = {}


def find(i):
    key = tuple(vertices[i])
    while parents.setdefault(key, key) != key:
        key = parents[key]
    return key


for i in range(triangle_count):
    # Each triangle is three pairs of normal and vertex indices.
    corners = struct.unpack_from("<6H", data, base + triangle_offset + i * 12)[1::2]
    for corner in corners[1:]:
        parents[find(corner)] = find(corners[0])

pieces = {}
for i in range(vertex_count):
    pieces.setdefault(find(i), []).append(i)
beak = max(pieces.values(), key=lambda piece: min(vertices[i][0] for i in piece))

low = [min(vertices[i][axis] for i in beak) for axis in range(3)]
high = [max(vertices[i][axis] for i in beak) for axis in range(3)]
anchor = [low[0], (low[1] + high[1]) / 2, (low[2] + high[2]) / 2]
for i in beak:
    scaled = [round(a + (v - a) * factor) for v, a in zip(vertices[i], anchor)]
    struct.pack_into("<3h", data, base + vertex_offset + i * 8, *scaled)

with open(destination, "wb") as f:
    f.write(data)
