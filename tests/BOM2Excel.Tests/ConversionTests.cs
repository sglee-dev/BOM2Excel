using BOM2Excel.Core.Export;
using BOM2Excel.Core.Models;
using BOM2Excel.Core.Parsers;
using ClosedXML.Excel;
using Xunit;

namespace BOM2Excel.Tests;

public class ConversionTests
{
    private static string Sample => Path.Combine(AppContext.BaseDirectory, "samples", "example.BOM");

    [Fact]
    public void Parses_sample_bom()
    {
        var doc = BomFileParser.ParseFile(Sample);
        Assert.Equal(11, doc.Items.Count);
        Assert.Equal(new DateTime(2024, 3, 5), doc.ReportDate);
        var first = doc.Items[0];
        Assert.Equal(6, first.Quantity);
        Assert.StartsWith("C1,C2", first.Reference);
        Assert.Equal("10uF_16V_2012", first.Part);
        Assert.False(first.IsNc);
    }

    [Fact]
    public void Detects_nc_parts()
    {
        var doc = BomFileParser.ParseFile(Sample);
        Assert.Contains(doc.Items, i => i.Part == "10K_1005 / NC" && i.IsNc);
        Assert.Contains(doc.Items, i => i.Part == "1K_1005_NC" && i.IsNc);
        Assert.DoesNotContain(doc.Items, i => i.Part == "0_1005" && i.IsNc);
    }

    [Fact]
    public void Keeps_duplicate_reference_rows()
    {
        var doc = BomFileParser.ParseFile(Sample);
        Assert.Equal(2, doc.Items.Count(i => i.Reference == "U2"));
    }

    [Fact]
    public void Ignores_repeated_page_headers()
    {
        var text = "Bill Of Materials  July 17,2019  10:19:45\tPage1\n\nItem\tQuantity\tReference\tPart\n____\n" +
                   "1\t2\tR1,R2\t10K_1005\n" +
                   "Bill Of Materials  July 17,2019\tPage2\nItem\tQuantity\tReference\tPart\n____\n" +
                   "2\t1\tC1\t1uF / NC\n";
        var doc = BomFileParser.Parse(text);
        Assert.Equal(2, doc.Items.Count);
        Assert.True(doc.Items[1].IsNc);
    }

    [Fact]
    public void Exports_expected_layout()
    {
        var doc = BomFileParser.ParseFile(Sample);
        var path = Path.Combine(Path.GetTempPath(), $"bom2excel_{Guid.NewGuid():N}.xlsx");
        try
        {
            ExcelExporter.Export(doc, new ExportOptions { ProjectName = "example", Date = "2024-03-05" }, path);
            using var wb = new XLWorkbook(path);
            var ws = wb.Worksheet(1);
            Assert.Equal("example_BOM", ws.Name);
            Assert.Equal("Description", ws.Cell(10, 2).GetString());
            Assert.Equal("Location", ws.Cell(10, 5).GetString());
            Assert.Equal(6, ws.Cell(12, 4).GetDouble());
            Assert.Equal("10uF_16V_2012", ws.Cell(12, 2).GetString());
            // NC 행 노란색 (Item 3: 18pF_1005 / NC → 14행)
            Assert.Equal("18pF_1005 / NC", ws.Cell(14, 2).GetString());
            Assert.Equal(XLColor.FromHtml("#FFFF00"), ws.Cell(14, 2).Style.Fill.BackgroundColor);
            Assert.Contains("미삽", ws.Cell(12 + doc.Items.Count + 1, 2).GetString());
        }
        finally { File.Delete(path); }
    }

    [Fact]
    public void Long_reference_row_is_wrapped_in_export()
    {
        var doc = BomFileParser.ParseFile(Sample);
        var item = doc.Items.Single(i => i.Quantity == 20);
        var (text, lines) = ExcelExporter.WrapLocation(item.Reference);
        Assert.True(lines >= 2);
        Assert.Equal(item.Reference, text.Replace("\n", ""));
    }

    [Fact]
    public void Wraps_long_location_by_comma()
    {
        var (text, lines) = ExcelExporter.WrapLocation("C12,C35,C38,C39,C40,C42,C43,C47,C49,C51,C54,C55,C56,C57");
        Assert.True(lines > 1);
        Assert.All(text.Split('\n'), l => Assert.True(l.Length <= 33));
    }
}
