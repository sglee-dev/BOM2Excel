using System.Text.Json;

namespace BOM2Excel.App;

/// <summary>%APPDATA%\BOM2Excel\settings.json 에 저장되는 사용자 설정.</summary>
public sealed class AppSettings
{
    /// <summary>0=시스템, 1=라이트, 2=다크</summary>
    public int Theme { get; set; } = 0;
    public bool UseCustomOutputFolder { get; set; } = false;
    public string OutputFolder { get; set; } = "";
    public bool OpenFolderAfterConvert { get; set; } = true;
    public bool Renumber { get; set; } = false;
    public string SectionLabel { get; set; } = "SMD, DIP";

    private static string FilePath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "BOM2Excel", "settings.json");

    public static AppSettings Load()
    {
        try
        {
            if (File.Exists(FilePath))
                return JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(FilePath)) ?? new();
        }
        catch { /* 손상된 설정은 기본값으로 */ }
        return new();
    }

    public void Save()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
            File.WriteAllText(FilePath, JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));
        }
        catch { /* 저장 실패는 무시 */ }
    }
}
