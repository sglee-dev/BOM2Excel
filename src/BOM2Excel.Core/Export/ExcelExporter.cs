using BOM2Excel.Core.Models;
using ClosedXML.Excel;

namespace BOM2Excel.Core.Export;

/// <summary>샘플 양식(No/Description/Vendor/Qty/Location/Remark)으로 xlsx 작성.</summary>
public static class ExcelExporter
{
    private const string FontName = "맑은 고딕";
    private const int FirstDataRow = 12;
    private const int LocationWrapChars = 32;
    private static readonly XLColor HeaderBlue = XLColor.FromHtml("#0000FF");
    private static readonly XLColor SectionBlue = XLColor.FromHtml("#CCECFF");
    private static readonly XLColor NcYellow = XLColor.FromHtml("#FFFF00");

    public static void Export(BomDocument doc, ExportOptions opt, string outputPath)
    {
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add(MakeSheetName(opt.ProjectName));
        ws.Style.Font.FontName = FontName;
        ws.Style.Font.FontSize = 11;

        double[] widths = { 4.4, 48.6, 27.4, 4.6, 36.6, 27.7 };
        for (int i = 0; i < widths.Length; i++) ws.Column(i + 1).Width = widths[i];

        // 상단 정보 블록
        string[] info =
        {
            $"PROJECT NAME :   {opt.ProjectName}",
            $"문서제목                       {opt.DocumentTitle}",
            $"작성일자                       {opt.Date}",
            $"작성인                          {opt.Author}",
            $"BOARD FAB REVISION      {opt.BoardFabRevision}",
            $"DOCUMENT REVISION      {opt.DocumentRevision}",
        };
        for (int i = 0; i < info.Length; i++)
        {
            var c = ws.Cell(i + 1, 2);
            c.Value = info[i];
            c.Style.Font.Bold = true;
            c.Style.Font.FontSize = 12;
            c.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            ws.Row(i + 1).Height = 19.2;
        }

        // 섹션 라벨 (B8:B9)
        var sec = ws.Range("B8:B9").Merge();
        sec.Value = opt.SectionLabel;
        sec.Style.Font.Bold = true;
        sec.Style.Font.FontSize = 12;
        sec.Style.Fill.BackgroundColor = SectionBlue;
        sec.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        sec.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

        // 표 헤더 (10~11행, 세로 병합)
        string[] heads = { "No", "Description", "Vendor", "Qty", "Location", "Remark" };
        for (int i = 0; i < heads.Length; i++)
        {
            var r = ws.Range(10, i + 1, 11, i + 1).Merge();
            r.Value = heads[i];
            r.Style.Font.Bold = true;
            r.Style.Font.FontSize = 12;
            r.Style.Font.FontColor = XLColor.White;
            r.Style.Fill.BackgroundColor = HeaderBlue;
            r.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            r.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            r.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        }
        ws.Row(10).Height = 19.2;
        ws.Row(11).Height = 19.2;

        // 데이터
        int row = FirstDataRow;
        int no = 0;
        bool anyNc = false;
        foreach (var it in doc.Items)
        {
            no++;
            ws.Cell(row, 1).Value = opt.Renumber ? no : it.Item;
            ws.Cell(row, 2).Value = it.Part;
            ws.Cell(row, 3).Value = "";
            ws.Cell(row, 4).Value = it.Quantity;
            var (loc, lines) = WrapLocation(it.Reference);
            ws.Cell(row, 5).Value = loc;
            ws.Cell(row, 6).Value = "";

            var rng = ws.Range(row, 1, row, 6);
            rng.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            rng.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            rng.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            foreach (var col in new[] { 1, 3, 4 })
                ws.Cell(row, col).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            ws.Cell(row, 1).Style.Font.Bold = true;
            ws.Cell(row, 5).Style.Alignment.WrapText = true;
            ws.Row(row).Height = Math.Max(16.2, 16.2 * lines);

            if (it.IsNc) { rng.Style.Fill.BackgroundColor = NcYellow; anyNc = true; }
            row++;
        }

        int lastRow = row - 1;
        if (anyNc)
        {
            var note = ws.Cell(lastRow + 2, 2);
            note.Value = "*** NC는 미삽파트입니다";
            note.Style.Font.Bold = true;
            note.Style.Font.FontColor = XLColor.Red;
            lastRow += 2;
        }

        // 인쇄/보기
        ws.PageSetup.PrintAreas.Add(1, 1, lastRow + 1, 6);
        ws.PageSetup.PageOrientation = XLPageOrientation.Portrait;
        ws.PageSetup.PagesWide = 1;
        ws.PageSetup.PagesTall = 0;
        ws.SheetView.ZoomScale = 85;

        wb.SaveAs(outputPath);
    }

    /// <summary>Reference 목록을 콤마 기준 줄바꿈. (문자열, 줄 수) 반환.</summary>
    public static (string Text, int Lines) WrapLocation(string reference)
    {
        var parts = reference.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var sb = new System.Text.StringBuilder();
        int lineLen = 0, lines = 1;
        for (int i = 0; i < parts.Length; i++)
        {
            var token = parts[i] + (i < parts.Length - 1 ? "," : "");
            if (lineLen > 0 && lineLen + token.Length > LocationWrapChars)
            {
                sb.Append('\n');
                lineLen = 0;
                lines++;
            }
            sb.Append(token);
            lineLen += token.Length;
        }
        return (sb.ToString(), lines);
    }

    public static string MakeSheetName(string projectName)
    {
        var name = string.IsNullOrWhiteSpace(projectName) ? "BOM" : projectName.Trim() + "_BOM";
        foreach (var ch in new[] { ':', '\\', '/', '?', '*', '[', ']' }) name = name.Replace(ch, '_');
        return name.Length > 31 ? name[..31] : name;
    }
}
