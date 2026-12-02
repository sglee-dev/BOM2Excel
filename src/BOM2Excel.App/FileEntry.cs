using System.ComponentModel;
using Avalonia.Media;

namespace BOM2Excel.App;

/// <summary>변환 목록의 한 줄.</summary>
public sealed class FileEntry : INotifyPropertyChanged
{
    private string _status = "대기";
    private IBrush? _statusBrush = new SolidColorBrush(Color.Parse("#8A8FB5"));

    public FileEntry(string path) { Path = path; }

    public string Path { get; }
    public string Name => System.IO.Path.GetFileName(Path);
    public string Dir => System.IO.Path.GetDirectoryName(Path) ?? "";
    public string? OutputPath { get; set; }

    public string Status
    {
        get => _status;
        set { _status = value; Raise(nameof(Status)); }
    }

    /// <summary>null이면 테마의 muted 색을 쓰도록 XAML이 처리하지 않고 기본 전경색을 사용.</summary>
    public IBrush? StatusBrush
    {
        get => _statusBrush;
        set { _statusBrush = value; Raise(nameof(StatusBrush)); }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    private void Raise(string n) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));
}
