using System;
using System.Collections.Generic;
using System.Text;

namespace IntelOrca.Biohazard.BioRand
{
    public class RandoConfig
    {
        private readonly static char[] _pwdChars = new[]
        {
            '0', '1', '2', '3', '4', '5', '6', '7', '8', '9', 'A', 'B', 'C', 'E', 'F', 'G',
            'H', 'J', 'K', 'L', 'M', 'N', 'P', 'Q', 'R', 'T', 'U', 'V', 'W', 'X', 'Y', 'Z',
        };

        public const int MaxSeed = 0b11111_11111_11111_11111;
        public const byte LatestVersion = 8;
        public const int MaxWeapons = 15;
        public const int MaxEnemies = 12;
        public const int MaxEnemySkins = 64;
        public const int MaxNPCs = 100;
        public const int MaxBGMs = 20;

        // Skins from this index on are stored in an optional block at the end of the string,
        // see docs/divergence-skin-limit.md.
        private const int NumBaseEnemySkins = 35;
        private const int NumExtendedEnemySkins = MaxEnemySkins - NumBaseEnemySkins;
        private const int NumExtendedEnemySkinDigits = (NumExtendedEnemySkins + 4) / 5;
        private const byte NootNootBossesDigit = 1;
        private const byte XmasOnlyRandomPlayerDigit = 1;

        public byte Version { get; set; } = LatestVersion;
        public byte Game { get; set; } = 2;
        public byte GameVariant { get; set; } = 0;
        public int Seed { get; set; }

        // Flags
        public bool Segmented { get; set; } = true;
        public bool HiddenKeyItems { get; set; } = true;
        public bool ChangePlayer { get; set; } = true;
        public bool RandomPlayer { get; set; } = true;
        public bool RandomDoors { get; set; }
        public bool RandomEnemySkins { get; set; } = true;
        public bool RandomNPCs { get; set; } = true;
        public bool RandomEnemies { get; set; } = true;
        public bool RandomItems { get; set; } = true;
        public bool RandomBgm { get; set; } = true;
        public bool ShuffleItems { get; set; }
        public bool AlternativeRoutes { get; set; } = true;
        public bool IncludeDocuments { get; set; } = true;
        public bool RandomInventory { get; set; } = true;
        public bool RandomEnemyPlacement { get; set; } = true;
        public bool AllowEnemiesAnyRoom { get; set; } = true;
        public bool PrioritiseCutscenes { get; set; } = true;
        public bool RandomCutscenes { get; set; } = true;
        public bool AllowAnyVoice { get; set; }
        public bool ReduceSilences { get; set; }
        public bool RandomEvents { get; set; }
        public bool NootNootMode { get; set; }
        public bool NootNootBosses { get; set; }
        public bool XmasOnlyRandomPlayer { get; set; }

        // Numbers
        public byte Player0 { get; set; }
        public byte Player1 { get; set; }
        public bool SwapCharacters { get; set; }
        public byte Weapon0 { get; set; } = 1;
        public byte Weapon1 { get; set; } = 1;
        public byte RatioAmmo { get; set; } = 16;
        public byte RatioHealth { get; set; } = 16;
        public byte RatioInkRibbons { get; set; } = 4;
        public byte RatioGunpowder { get; set; } = 16;
        public byte AmmoQuantity { get; set; } = 4;
        public byte EnemyDifficulty { get; set; } = 2;
        public byte EnemyQuantity { get; set; } = 2;
        public byte EnemyRooms { get; set; } = 5;
        public byte AreaCount { get; set; } = 3;
        public byte AreaSize { get; set; } = 7;

        public bool[] EnabledWeapons { get; set; } = new bool[0];
        public byte[] EnemyRatios { get; set; } = new byte[0];
        public bool[] EnabledEnemySkins { get; set; } = new bool[0];
        public bool[] EnabledNPCs { get; set; } = new bool[0];
        public bool[] EnabledBGMs { get; set; } = new bool[0];

        public static RandoConfig FromString(string code)
        {
            var result = new RandoConfig();
            if (string.IsNullOrEmpty(code))
                return result;

            var reader = new Reader(code);
            reader.ReadDigit();
            result.Version = reader.ReadDigit();
            result.Game = reader.ReadDigit();
            result.GameVariant = Math.Min(reader.ReadDigit(), (byte)1);

            result.Seed = reader.ReadInt32(20);

            result.Segmented = reader.ReadFlag();
            result.RandomDoors = reader.ReadFlag();
            result.RandomNPCs = reader.ReadFlag();
            result.RandomEnemies = reader.ReadFlag();
            result.RandomItems = reader.ReadFlag();

            result.RandomBgm = reader.ReadFlag();
            result.ShuffleItems = reader.ReadFlag();
            result.AlternativeRoutes = reader.ReadFlag();
            result.IncludeDocuments = reader.ReadFlag();
            result.ChangePlayer = reader.ReadFlag();

            result.RatioAmmo = reader.ReadDigit();
            result.RatioHealth = reader.ReadDigit();
            result.RatioInkRibbons = reader.ReadDigit();
            result.RatioGunpowder = reader.ReadDigit();

            result.EnabledWeapons = reader.ReadBooleanArray(15);

            result.AmmoQuantity = reader.ReadByte(3);
            result.EnemyDifficulty = reader.ReadByte(2);
            result.EnemyRooms = reader.ReadByte(3);
            result.HiddenKeyItems = reader.ReadFlag();
            reader.ReadByte(1);

            result.AreaCount = reader.ReadByte(2);
            result.AreaSize = reader.ReadByte(3);

            result.Weapon0 = reader.ReadByte(3);
            result.Weapon1 = reader.ReadByte(3);
            reader.ReadByte(3);
            result.PrioritiseCutscenes = reader.ReadFlag();

            result.Player0 = reader.ReadByte(7);
            result.Player1 = reader.ReadByte(7);
            result.SwapCharacters = reader.ReadFlag();

            result.RandomInventory = reader.ReadFlag();
            result.RandomEnemyPlacement = reader.ReadFlag();
            result.AllowEnemiesAnyRoom = reader.ReadFlag();
            reader.ReadByte(2);

            result.RandomCutscenes = reader.ReadFlag();
            result.AllowAnyVoice = reader.ReadFlag();
            result.ReduceSilences = reader.ReadFlag();
            result.RandomEvents = reader.ReadFlag();
            result.RandomEnemySkins = reader.ReadFlag();

            var values = new List<byte>();
            for (int i = 0; i < MaxEnemies; i++)
            {
                values.Add(reader.ReadByte(3));
            }
            result.EnemyQuantity = reader.ReadByte(4);
            result.EnemyRatios = values.ToArray();
            result.EnabledNPCs = reader.ReadBooleanArray(MaxNPCs);
            result.EnabledBGMs = reader.ReadBooleanArray(MaxBGMs);

            var enemySkins = reader.ReadBooleanArray(NumBaseEnemySkins);
            Array.Resize(ref enemySkins, MaxEnemySkins);
            if (reader.HasDigits(NumExtendedEnemySkinDigits))
            {
                var extendedEnemySkins = reader.ReadBooleanArray(NumExtendedEnemySkins);
                extendedEnemySkins.CopyTo(enemySkins, NumBaseEnemySkins);

                // The spare bit of the block, see docs/divergence-noot-config.md
                result.NootNootMode = reader.ReadFlag();

                // An optional digit after the block, see docs/noot/bosses-config.md
                result.NootNootBosses = reader.ReadDigit() == NootNootBossesDigit;

                // A second optional digit, after the NootNootBosses one
                result.XmasOnlyRandomPlayer = reader.ReadDigit() == XmasOnlyRandomPlayerDigit;
            }
            result.EnabledEnemySkins = enemySkins;

            return result;
        }

        public RandoConfig Clone() => FromString(ToString());

        public RandoConfig WithPlayerScenario(int player, int scenario)
        {
            var result = Clone();
            result.Player = player;
            result.Scenario = scenario;
            return result;
        }

        public RandoConfig WithSeed(int seed)
        {
            var result = Clone();
            result.Seed = seed;
            return result;
        }

        public override string ToString()
        {
            var writer = new Writer();
            writer.Write('R');
            writer.WriteDigit(Version);
            writer.WriteDigit(Game);
            writer.WriteDigit(GameVariant);
            writer.Write('-');
            writer.Write(20, Seed);
            writer.Write('-');

            writer.Write(Segmented);
            writer.Write(RandomDoors);
            writer.Write(RandomNPCs);
            writer.Write(RandomEnemies);
            writer.Write(RandomItems);

            writer.Write(RandomBgm);
            writer.Write(ShuffleItems);
            writer.Write(AlternativeRoutes);
            writer.Write(IncludeDocuments);
            writer.Write(ChangePlayer);

            writer.WriteDigit(RatioAmmo);
            writer.WriteDigit(RatioHealth);
            writer.WriteDigit(RatioInkRibbons);
            writer.WriteDigit(RatioGunpowder);

            writer.WriteArray(MaxWeapons, EnabledWeapons);

            writer.Write(3, AmmoQuantity);
            writer.Write(2, EnemyDifficulty);

            writer.Write(3, EnemyRooms);
            writer.Write(HiddenKeyItems);
            writer.Write(1, 0);

            writer.Write(2, AreaCount);
            writer.Write(3, AreaSize);

            writer.Write(3, Weapon0);
            writer.Write(3, Weapon1);
            writer.Write(3, 0);
            writer.Write(PrioritiseCutscenes);

            writer.Write(7, Player0);
            writer.Write(7, Player1);
            writer.Write(SwapCharacters);

            writer.Write(RandomInventory);
            writer.Write(RandomEnemyPlacement);
            writer.Write(AllowEnemiesAnyRoom);
            writer.Write(2, 0);

            writer.Write(RandomCutscenes);
            writer.Write(AllowAnyVoice);
            writer.Write(ReduceSilences);
            writer.Write(RandomEvents);
            writer.Write(RandomEnemySkins);

            for (int i = 0; i < MaxEnemies; i++)
            {
                if (EnemyRatios.Length > i)
                {
                    writer.Write(3, EnemyRatios[i]);
                }
                else
                {
                    writer.Write(3, 7);
                }
            }
            writer.Write(4, EnemyQuantity);
            writer.WriteArray(MaxNPCs, EnabledNPCs);
            writer.WriteArray(MaxBGMs, EnabledBGMs);
            writer.WriteArray(NumBaseEnemySkins, EnabledEnemySkins);

            // Only written when needed, so that all other strings stay the same as upstream
            var extendedEnemySkins = new bool[NumExtendedEnemySkinDigits * 5];
            for (int i = NumBaseEnemySkins; i < Math.Min(MaxEnemySkins, EnabledEnemySkins.Length); i++)
            {
                extendedEnemySkins[i - NumBaseEnemySkins] = EnabledEnemySkins[i];
            }
            extendedEnemySkins[NumExtendedEnemySkins] = NootNootMode;
            if (NootNootBosses || XmasOnlyRandomPlayer || Array.IndexOf(extendedEnemySkins, true) != -1)
            {
                writer.WriteArray(extendedEnemySkins.Length, extendedEnemySkins);
            }
            // Digits are read by position, so a later one needs those before it
            if (NootNootBosses || XmasOnlyRandomPlayer)
            {
                writer.WriteDigit(NootNootBosses ? NootNootBossesDigit : (byte)0);
            }
            if (XmasOnlyRandomPlayer)
            {
                writer.WriteDigit(XmasOnlyRandomPlayerDigit);
            }

            return writer.ToString();
        }

        private static char ToPwdChar(byte c)
        {
            return _pwdChars[c];
        }

        public int Scenario
        {
            get => GameVariant & 1;
            set => GameVariant = (byte)((GameVariant & ~1) | (value & 1));
        }

        public int Player
        {
            get => (GameVariant >> 1) & 1;
            set => GameVariant = (byte)((GameVariant & ~2) | ((value & 1) << 1));
        }

        private class Reader
        {
            private string _s;
            private int _index;
            private int _current;
            private int _bitsRemaining;

            public Reader(string s)
            {
                _s = s;
            }

            /// <summary>
            /// Whether at least <paramref name="count"/> unread digits are left in the string.
            /// </summary>
            public bool HasDigits(int count)
            {
                for (int i = _index; i < _s.Length; i++)
                {
                    if (_s[i] != '-')
                        count--;
                }
                return count <= 0;
            }

            private byte PeekByte()
            {
                if (_index < _s.Length)
                {
                    var c = _s[_index++];
                    if (c == '-')
                        return PeekByte();

                    var v = Array.IndexOf(_pwdChars, char.ToUpper(c));
                    var result = v == -1 ? (byte)0 : (byte)v;
                    return result;
                }
                return 0;
            }

            private void EnsureBits(int count)
            {
                while (_bitsRemaining < count)
                {
                    var next = PeekByte();
                    _current |= next << _bitsRemaining;
                    _bitsRemaining += 5;
                }
            }

            public bool ReadFlag() => ReadInt32(1) == 1;

            public byte ReadDigit() => (byte)ReadInt32(5);

            public byte ReadByte(int numBits) => (byte)ReadInt32(numBits);

            public int ReadInt32(int numBits)
            {
                EnsureBits(numBits);
                var result = _current & ((1 << numBits) - 1);
                _current >>= numBits;
                _bitsRemaining -= numBits;
                return result;
            }

            public bool[] ReadBooleanArray(int numBits)
            {
                var result = new bool[numBits];
                for (int i = 0; i < numBits; i++)
                {
                    result[i] = ReadFlag();
                }
                return result;
            }
        }

        private class Writer
        {
            private StringBuilder _sb = new StringBuilder();
            private int _current;
            private int _currentBitCount;

            public void Write(bool value) => Write(1, value ? 1 : 0);

            public void WriteDigit(byte value) => Write(5, value);

            public void Write(int numBits, int value)
            {
                var mask = (1 << numBits) - 1;
                value &= mask;
                _current |= value << _currentBitCount;
                _currentBitCount += numBits;
                Flush();
            }

            public void Write(char c)
            {
                _sb.Append(c);
            }

            public void WriteArray(int max, bool[] values)
            {
                for (int i = 0; i < max; i++)
                {
                    var flag = values.Length > i ? values[i] : true;
                    Write(flag);
                }
            }

            private void Flush()
            {
                while (_currentBitCount >= 5)
                {
                    var value = (byte)(_current & 0b11111);
                    var c = ToPwdChar(value);
                    _sb.Append(c);
                    _current >>= 5;
                    _currentBitCount -= 5;
                }
            }

            public override string ToString() => _sb.ToString();
        }
    }
}
