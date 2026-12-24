"""Repaints a 4 bpp or 8 bpp TIM by changing only its palette (CLUT) colours.

Usage: tim_palette_remap.py <input TIM> <output TIM> <mapping JSON> [--report]

Everything but the colours is copied byte for byte: header, CLUT size, number of palettes
and image block. --report prints every palette entry with its colour before and after.

The mapping is a JSON list of rules. All rules are tried in order on every entry, each
matching the colour in the input file, and the last one that matches wins.

    [
      {"rgb": {"r": [100, 255], "g": [0, 80], "b": [0, 80]}, "target": "black"},
      {"hsv": {"h": [340, 20], "s": [0.5, 1], "v": [0.2, 1]}, "target": "orange"},
      {"palette": 0, "index": 5, "target": "#FFFFFF"}
    ]

Ranges include both ends and a channel left out matches anything. r, g and b are 0-255,
h is 0-360 degrees (a range such as [340, 20] wraps through 0), s and v are 0-1.
A target is "#RRGGBB" or one of the names in TARGETS.

A range rule scales its target by the brightness (HSV value) of the source colour, so the
shading survives. A rule with "palette" and "index" sets exactly its target, to fix single
colours by hand. Palettes and indices count from 0, as in --report.

The STP bit of each entry is kept and 0x0000 (transparent) entries are never changed. An
opaque colour that would turn into 0x0000 becomes the darkest grey instead (#080808).
"""
import argparse
import colorsys
import json
import struct
from pathlib import Path

BLACK = "#141414"  # body and wings
WHITE = "#F0F0F0"  # belly
ORANGE = "#F08C1E"  # feet and beak
EYE_WHITE = "#FFFFFF"
PUPIL = "#000000"
TARGETS = {"black": BLACK, "white": WHITE, "orange": ORANGE, "eye_white": EYE_WHITE, "pupil": PUPIL}

STP = 0x8000
DARKEST_GREY = 0x0421


def read_clut(data):
    """Returns the offset of the first CLUT entry, the colours per palette and the palette count."""
    if len(data) < 20 or struct.unpack_from("<I", data, 0)[0] != 0x10:
        raise ValueError("not a TIM file")
    flags = struct.unpack_from("<I", data, 4)[0]
    if flags not in (0x08, 0x09):
        raise ValueError("only 4 bpp and 8 bpp TIMs with a CLUT are supported")
    length, _, _, colours, palettes = struct.unpack_from("<I4H", data, 8)
    if length < 12 + colours * palettes * 2 or 8 + length > len(data):
        raise ValueError("the CLUT block is truncated")
    return 20, colours, palettes


def to_rgb(entry):
    return tuple((c << 3) | (c >> 2) for c in (entry & 31, entry >> 5 & 31, entry >> 10 & 31))


def to_entry(rgb, stp):
    r, g, b = (round(c * 31 / 255) for c in rgb)
    entry = stp | b << 10 | g << 5 | r
    return entry or DARKEST_GREY


def parse_colour(text):
    text = TARGETS.get(text, text)
    if len(text) != 7 or text[0] != "#":
        raise ValueError(f"bad target colour: {text}")
    return tuple(bytes.fromhex(text[1:]))


def in_range(value, bounds, wraps=False):
    low, high = bounds
    if wraps and low > high:
        return value >= low or value <= high
    return low <= value <= high


def matches(rule, rgb):
    if "rgb" in rule:
        values = dict(zip("rgb", rgb))
    else:
        h, s, v = colorsys.rgb_to_hsv(*(c / 255 for c in rgb))
        values = {"h": h * 360, "s": s, "v": v}
    ranges = rule["rgb" if "rgb" in rule else "hsv"]
    unknown = set(ranges) - set(values)
    if unknown:
        raise ValueError(f"unknown channel in rule: {rule}")
    return all(in_range(values[key], bounds, key == "h") for key, bounds in ranges.items())


def check_rules(rules, colours, palettes):
    for rule in rules:
        explicit = "palette" in rule or "index" in rule
        if explicit + ("rgb" in rule) + ("hsv" in rule) != 1:
            raise ValueError(f"a rule needs one of rgb, hsv or palette and index: {rule}")
        if explicit and not (0 <= rule.get("palette", -1) < palettes and 0 <= rule.get("index", -1) < colours):
            raise ValueError(f"no such palette entry: {rule}")
        parse_colour(rule["target"])


def remap(data, rules):
    """Returns the repainted TIM and a (palette, index, before, after) tuple for each entry."""
    start, colours, palettes = read_clut(data)
    check_rules(rules, colours, palettes)
    output = bytearray(data)
    entries = []
    for palette in range(palettes):
        for index in range(colours):
            offset = start + (palette * colours + index) * 2
            before = after = struct.unpack_from("<H", data, offset)[0]
            if before != 0:
                rgb = to_rgb(before)
                for rule in rules:
                    if "palette" in rule:
                        if (rule["palette"], rule["index"]) == (palette, index):
                            after = to_entry(parse_colour(rule["target"]), before & STP)
                    elif matches(rule, rgb):
                        brightness = max(rgb) / 255
                        shade = [c * brightness for c in parse_colour(rule["target"])]
                        after = to_entry(shade, before & STP)
                struct.pack_into("<H", output, offset, after)
            entries.append((palette, index, before, after))
    return bytes(output), entries


def describe(entry):
    if entry == 0:
        return "transparent"
    return "#%02X%02X%02X" % to_rgb(entry) + (" STP" if entry & STP else "")


def main(argv=None):
    parser = argparse.ArgumentParser(description=__doc__.splitlines()[0])
    parser.add_argument("input", type=Path)
    parser.add_argument("output", type=Path)
    parser.add_argument("mapping", type=Path)
    parser.add_argument("--report", action="store_true", help="print each entry before and after")
    args = parser.parse_args(argv)

    rules = json.loads(args.mapping.read_text(encoding="utf-8"))
    output, entries = remap(args.input.read_bytes(), rules)
    args.output.write_bytes(output)
    if args.report:
        for palette, index, before, after in entries:
            print(f"palette {palette} index {index}: {describe(before)} -> {describe(after)}")


if __name__ == "__main__":
    main()
