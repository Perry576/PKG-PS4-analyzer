using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace PS4PkgAnalyzer;

public static class PkgParser
{
    const int EntryParamSfo = 0x1000;

    static readonly Dictionary<string, string> Categories = new()
    {
        ["gd"] = "Juego", ["gde"] = "Juego", ["gda"] = "Juego", ["gdb"] = "Juego",
        ["gdc"] = "Juego", ["gdd"] = "Juego", ["gdk"] = "Juego",
        ["gp"] = "Actualización", ["ac"] = "DLC",
    };

    public static PkgInfo Analyze(string path)
    {
        using var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        var head = new byte[0x100];
        if (fs.Read(head, 0, head.Length) < head.Length ||
            head[0] != 0x7F || head[1] != 0x43 || head[2] != 0x4E || head[3] != 0x54)
            throw new InvalidDataException("No es un PKG de PS4 (magic incorrecto)");

        uint count = BinaryPrimitives.ReadUInt32BigEndian(head.AsSpan(0x10));
        uint tableOff = BinaryPrimitives.ReadUInt32BigEndian(head.AsSpan(0x18));
        string contentId = Encoding.ASCII.GetString(head, 0x40, 0x24).Split('\0')[0];
        if (count == 0 || count > 100000) throw new InvalidDataException("Tabla de entradas inválida");

        fs.Seek(tableOff, SeekOrigin.Begin);
        var table = new byte[count * 32];
        fs.ReadExactly(table, 0, table.Length);

        Dictionary<string, object>? sfo = null;
        for (int i = 0; i < count; i++)
        {
            var e = table.AsSpan(i * 32, 32);
            uint id = BinaryPrimitives.ReadUInt32BigEndian(e);
            if (id != EntryParamSfo) continue;

            uint flags1 = BinaryPrimitives.ReadUInt32BigEndian(e[8..]);
            uint off = BinaryPrimitives.ReadUInt32BigEndian(e[16..]);
            uint size = BinaryPrimitives.ReadUInt32BigEndian(e[20..]);
            if ((flags1 & 0x80000000) != 0) throw new InvalidDataException("PARAM.SFO cifrado");
            if (size == 0 || size > (1 << 20)) throw new InvalidDataException("PARAM.SFO con tamaño inválido");

            var buf = new byte[size];
            fs.Seek(off, SeekOrigin.Begin);
            fs.ReadExactly(buf, 0, buf.Length);
            sfo = ParseSfo(buf);
            break;
        }
        if (sfo == null) throw new InvalidDataException("No se encontró PARAM.SFO");

        string Str(string k) => sfo.TryGetValue(k, out var v) ? v?.ToString() ?? "" : "";
        string cat = Str("CATEGORY").ToLowerInvariant();
        string cid = sfo.ContainsKey("CONTENT_ID") ? Str("CONTENT_ID") : contentId;
        string titleId = Str("TITLE_ID");
        if (titleId == "" && cid.Length >= 16) titleId = cid.Substring(7, 9);

        int fw = 0;
        if (sfo.TryGetValue("SYSTEM_VER", out var sv) && sv is uint u) fw = FwFromSysVer(u);

        return new PkgInfo
        {
            Path = path,
            File = System.IO.Path.GetFileName(path),
            ContentId = cid,
            Type = Categories.TryGetValue(cat, out var t) ? t : $"Otro ({(cat == "" ? "?" : cat)})",
            Title = Str("TITLE"),
            TitleId = titleId,
            AppVer = Str("APP_VER"),
            Version = Str("VERSION"),
            FwReq = fw,
            SizeGb = new FileInfo(path).Length / 1024.0 / 1024.0 / 1024.0,
        };
    }

    // SYSTEM_VER viene en BCD: 0x05050000 -> firmware 5.05
    static int FwFromSysVer(uint v)
    {
        try
        {
            int major = int.Parse(((v >> 24) & 0xFF).ToString("X2"));
            int minor = int.Parse(((v >> 16) & 0xFF).ToString("X2"));
            return major * 100 + minor;
        }
        catch { return 0; }
    }

    static Dictionary<string, object> ParseSfo(byte[] d)
    {
        if (d.Length < 20 || d[0] != 0 || d[1] != 'P' || d[2] != 'S' || d[3] != 'F')
            throw new InvalidDataException("PARAM.SFO inválido");

        uint keyOff = BinaryPrimitives.ReadUInt32LittleEndian(d.AsSpan(8));
        uint dataOff = BinaryPrimitives.ReadUInt32LittleEndian(d.AsSpan(12));
        uint count = BinaryPrimitives.ReadUInt32LittleEndian(d.AsSpan(16));
        var result = new Dictionary<string, object>();

        for (int i = 0; i < count; i++)
        {
            var e = d.AsSpan(20 + i * 16, 16);
            int kOff = BinaryPrimitives.ReadUInt16LittleEndian(e);
            ushort fmt = BinaryPrimitives.ReadUInt16LittleEndian(e[2..]);
            int len = (int)BinaryPrimitives.ReadUInt32LittleEndian(e[4..]);
            int dOff = (int)BinaryPrimitives.ReadUInt32LittleEndian(e[12..]);

            int ks = (int)keyOff + kOff;
            int ke = Array.IndexOf(d, (byte)0, ks);
            string key = Encoding.UTF8.GetString(d, ks, ke - ks);
            int ds = (int)dataOff + dOff;

            if (fmt == 0x0404) result[key] = BinaryPrimitives.ReadUInt32LittleEndian(d.AsSpan(ds));
            else result[key] = Encoding.UTF8.GetString(d, ds, len).Split('\0')[0];
        }
        return result;
    }
}
