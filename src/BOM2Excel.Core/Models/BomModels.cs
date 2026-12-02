namespace BOM2Excel.Core.Models;

/// <summary>BOM 한 행.</summary>
public sealed record BomItem(int Item, int Quantity, string Reference, string Part, bool IsNc);

/// <summary>파싱된 BOM 문서.</summary>
public sealed class BomDocument
{
    public List<BomItem> Items { get; } = new();
    /// <summary>리포트 헤더에서 추출한 날짜 (없으면 null).</summary>
    public DateTime? ReportDate { get; set; }
}

/// <summary>엑셀 상단 정보 블록 + 옵션.</summary>
public sealed class ExportOptions
{
    public string ProjectName { get; set; } = "";
    public string DocumentTitle { get; set; } = "";
    public string Date { get; set; } = "";
    public string Author { get; set; } = "";
    public string BoardFabRevision { get; set; } = "";
    public string DocumentRevision { get; set; } = "";
    public string SectionLabel { get; set; } = "SMD, DIP";
    /// <summary>true면 No를 1부터 다시 매긴다. false면 원본 Item 사용.</summary>
    public bool Renumber { get; set; } = false;
}
