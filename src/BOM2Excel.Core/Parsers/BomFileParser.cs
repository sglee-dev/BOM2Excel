using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using BOM2Excel.Core.Models;

namespace BOM2Excel.Core.Parsers;

/// <summary>탭 구분 .BOM 리포트 파서.</summary>
public static class BomFileParser
{
    private static readonly Regex NcRegex = new(@"(?<![A-Za-z0-9])NC(?![A-Za-z0-9])", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static readonly Regex DateRegex = new(@"([A-Za-z]+)\s+(\d{1,2})\s*,\s*(\d{4})", RegexOptions.Compiled);

    public static BomDocument ParseFile(string path) => Parse(DecodeFile(path));

    /// <summary>UTF-8(BOM 포함 허용)로 읽고, 실패하면 CP949로 읽는다.</summary>
    public static string DecodeFile(string path)
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        var bytes = File.ReadAllBytes(path);
        try
        {
            return new UTF8Encoding(false, true).GetString(bytes).TrimStart('﻿');
        }
        catch (DecoderFallbackException)
        {
            return Encoding.GetEncoding(949).GetString(bytes);
        }
    }

    public static BomDocument Parse(string text)
    {
        var doc = new BomDocument();
        var lines = text.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');

        int headerIdx = -1;
        for (int i = 0; i < lines.Length; i++)
        {
            if (IsHeaderLine(lines[i])) { headerIdx = i; break; }
        }
        if (headerIdx < 0)
            throw new FormatException("BOM 헤더 행(Item / Quantity / Reference / Part)을 찾을 수 없습니다.");

        // 헤더 위쪽에서 날짜 추출: 'Bill Of Materials' 줄 우선, 없으면 'Revised:' 줄
        doc.ReportDate = FindDate(lines, headerIdx, "Bill Of Materials") ?? FindDate(lines, headerIdx, "Revised");

        var cols = lines[headerIdx].Split('\t').Select(c => c.Trim()).ToList();
        int iItem = IndexOf(cols, "Item"), iQty = IndexOf(cols, "Quantity"),
            iRef = IndexOf(cols, "Reference"), iPart = IndexOf(cols, "Part");

        for (int i = headerIdx + 1; i < lines.Length; i++)
        {
            var line = lines[i];
            if (string.IsNullOrWhiteSpace(line)) continue;
            if (line.TrimStart().StartsWith("___")) continue;   // 구분선
            if (IsHeaderLine(line)) continue;                   // 페이지 반복 헤더
            var f = line.Split('\t');
            if (f.Length <= Math.Max(iPart, iRef)) continue;    // 페이지 제목 등
            if (!int.TryParse(f[iItem].Trim(), out var item)) continue;
            if (!int.TryParse(f[iQty].Trim(), out var qty)) continue;
            var part = f[iPart].Trim();
            doc.Items.Add(new BomItem(item, qty, f[iRef].Trim(), part, NcRegex.IsMatch(part)));
        }
        return doc;
    }

    private static bool IsHeaderLine(string line)
    {
        var f = line.Split('\t').Select(c => c.Trim()).ToList();
        return IndexOf(f, "Item") >= 0 && IndexOf(f, "Quantity") >= 0
            && IndexOf(f, "Reference") >= 0 && IndexOf(f, "Part") >= 0;
    }

    private static int IndexOf(List<string> cols, string name) =>
        cols.FindIndex(c => c.Equals(name, StringComparison.OrdinalIgnoreCase));

    private static DateTime? FindDate(string[] lines, int limit, string key)
    {
        for (int i = 0; i < limit; i++)
        {
            if (!lines[i].Contains(key, StringComparison.OrdinalIgnoreCase)) continue;
            var m = DateRegex.Match(lines[i]);
            if (!m.Success) continue;
            var s = $"{m.Groups[1].Value} {m.Groups[2].Value} {m.Groups[3].Value}";
            foreach (var fmt in new[] { "MMMM d yyyy", "MMM d yyyy" })
                if (DateTime.TryParseExact(s, fmt, CultureInfo.InvariantCulture, DateTimeStyles.None, out var d))
                    return d;
        }
        return null;
    }
}
