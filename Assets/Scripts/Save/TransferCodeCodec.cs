using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;

/// <summary>
/// セーブデータ <-> 引継ぎコード（バイナリ化 → チェックサム付与 → XOR → Base64URL）の変換。
/// 音量設定はコードに含めない。
/// </summary>
public static class TransferCodeCodec
{
    const byte Version = 1;
    const int ChecksumLength = 3;
    static readonly byte[] Key = Encoding.UTF8.GetBytes("BombCrash-OverDrive-Transfer-Key");

    public static string Encode(PlayerSaveData data)
    {
        byte[] body;
        using (var ms = new MemoryStream())
        {
            ms.WriteByte(Version);
            WriteVarInt(ms, Math.Max(0, data.scrap));

            var levels = data.bombUpgradeLevels ?? new PlayerSaveData.BombUpgradeLevels();
            WriteVarInt(ms, levels.strength);
            WriteVarInt(ms, levels.throwPower);
            WriteVarInt(ms, levels.throwDuration);
            WriteVarInt(ms, levels.explosionRadius);

            var states = data.bombCharacteristics?.states ?? new List<PlayerSaveData.CharacteristicState>();
            WriteVarInt(ms, states.Count);
            foreach (var s in states)
                ms.WriteByte((byte)(((int)s.type + 1) << 2 | (int)s.state));

            body = ms.ToArray();
        }

        byte[] payload = new byte[ChecksumLength + body.Length];
        Buffer.BlockCopy(Checksum(body), 0, payload, 0, ChecksumLength);
        Buffer.BlockCopy(body, 0, payload, ChecksumLength, body.Length);

        return Convert.ToBase64String(Xor(payload)).TrimEnd('=').Replace('+', '-').Replace('/', '_');
    }

    public static bool TryDecode(string code, out PlayerSaveData data, out string error)
    {
        data = null;
        error = "引継ぎコードを読み取れませんでした。";

        code = code?.Trim();
        if (string.IsNullOrEmpty(code)) return false;

        try
        {
            string b64 = code.Replace('-', '+').Replace('_', '/');
            b64 = b64.PadRight(b64.Length + (4 - b64.Length % 4) % 4, '=');
            byte[] payload = Xor(Convert.FromBase64String(b64));
            if (payload.Length <= ChecksumLength) return false;

            byte[] body = new byte[payload.Length - ChecksumLength];
            Buffer.BlockCopy(payload, ChecksumLength, body, 0, body.Length);

            byte[] expected = Checksum(body);
            for (int i = 0; i < ChecksumLength; i++)
            {
                if (payload[i] != expected[i])
                {
                    error = "引継ぎコードが壊れているか、改ざんされています。";
                    return false;
                }
            }

            using (var ms = new MemoryStream(body))
            {
                if (ms.ReadByte() != Version) return false;

                int scrap = ReadVarInt(ms);
                var levels = new PlayerSaveData.BombUpgradeLevels
                {
                    strength = ReadVarInt(ms),
                    throwPower = ReadVarInt(ms),
                    throwDuration = ReadVarInt(ms),
                    explosionRadius = ReadVarInt(ms)
                };

                int count = ReadVarInt(ms);
                if (count < 0 || count > 64) return false;
                var progress = new PlayerSaveData.CharacteristicProgress();
                for (int i = 0; i < count; i++)
                {
                    int b = ms.ReadByte();
                    if (b < 0) return false;
                    int state = b & 3;
                    if (state > (int)State.Equipped) return false;
                    progress.states.Add(new PlayerSaveData.CharacteristicState
                    {
                        type = (BombCharacteristic)((b >> 2) - 1),
                        state = (State)state
                    });
                }

                data = new PlayerSaveData(scrap, new UpgradeBombCalculator(), new List<PlayerSaveData.AudioSettings>())
                {
                    bombUpgradeLevels = levels,
                    bombCharacteristics = progress
                };
                return true;
            }
        }
        catch (Exception ex) when (ex is FormatException || ex is InvalidDataException || ex is ArgumentException)
        {
            return false;
        }
    }

    static void WriteVarInt(Stream s, int value)
    {
        uint v = (uint)value;
        while (v >= 0x80)
        {
            s.WriteByte((byte)(v | 0x80));
            v >>= 7;
        }
        s.WriteByte((byte)v);
    }

    static int ReadVarInt(Stream s)
    {
        uint result = 0;
        for (int shift = 0; shift < 35; shift += 7)
        {
            int b = s.ReadByte();
            if (b < 0) throw new InvalidDataException();
            result |= (uint)(b & 0x7F) << shift;
            if ((b & 0x80) == 0) return (int)result;
        }
        throw new InvalidDataException();
    }

    static byte[] Xor(byte[] src)
    {
        byte[] dst = new byte[src.Length];
        for (int i = 0; i < src.Length; i++)
            dst[i] = (byte)(src[i] ^ Key[i % Key.Length]);
        return dst;
    }

    static byte[] Checksum(byte[] bytes)
    {
        using (var sha = SHA256.Create())
        {
            byte[] keyed = new byte[Key.Length + bytes.Length];
            Buffer.BlockCopy(Key, 0, keyed, 0, Key.Length);
            Buffer.BlockCopy(bytes, 0, keyed, Key.Length, bytes.Length);
            byte[] hash = sha.ComputeHash(keyed);
            byte[] result = new byte[ChecksumLength];
            Buffer.BlockCopy(hash, 0, result, 0, ChecksumLength);
            return result;
        }
    }
}
