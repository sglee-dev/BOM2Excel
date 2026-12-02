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
    /// <summary>시작할 때 GitHub 에서 새 버전이 있는지 확인한다.</summary>
    public bool AutoCheckUpdates { get; set; } = true;
    /// <summary>"이 버전 건너뛰기"를 누른 릴리스 태그. 시작 시 자동 확인에서 이 버전은 알리지 않는다.</summary>
    public string SkippedVersion { get; set; } = "";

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
