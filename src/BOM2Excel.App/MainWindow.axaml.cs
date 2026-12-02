using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Reflection;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using Avalonia.Styling;
using BOM2Excel.Core.Export;
using BOM2Excel.Core.Models;
using BOM2Excel.Core.Parsers;

namespace BOM2Excel.App;

public partial class MainWindow : Window
{
    private readonly ObservableCollection<FileEntry> _files = new();
    private readonly AppSettings _settings = AppSettings.Load();
    private readonly Dictionary<Button, (Control Page, string Title)> _nav = new();
    private bool _loading = true;

    public MainWindow() : this(Array.Empty<string>()) { }

    /// <param name="startupFiles">명령줄 인수로 받은 파일 경로 (exe 위에 파일을 끌어놓은 경우 등)</param>
    public MainWindow(string[] startupFiles)
    {
        InitializeComponent();

        FileList.ItemsSource = _files;
        _files.CollectionChanged += (_, _) => EmptyText.IsVisible = _files.Count == 0;

        _nav[NavConvert] = (PageConvert, "BOM 변환");
        _nav[NavDoc] = (PageDoc, "문서정보");
        _nav[NavSettings] = (PageSettings, "설정");
        _nav[NavAbout] = (PageAbout, "정보");
        foreach (var b in _nav.Keys) b.Click += (s, _) => Navigate((Button)s!);

        DropZone.AddHandler(DragDrop.DragEnterEvent, (_, _) => DropZone.Classes.Set("over", true));
        DropZone.AddHandler(DragDrop.DragLeaveEvent, (_, _) => DropZone.Classes.Set("over", false));
        DropZone.AddHandler(DragDrop.DragOverEvent, OnDragOver);
        DropZone.AddHandler(DragDrop.DropEvent, OnDrop);

        BrowseButton.Click += async (_, _) => await BrowseAsync();
        ClearButton.Click += (_, _) => { _files.Clear(); StatusText.Text = "대기 중"; };
        ConvertButton.Click += (_, _) => ConvertAll();
        ThemeButton.Click += (_, _) => ToggleTheme();

        ActualThemeVariantChanged += (_, _) => UpdateThemeIcon();
        LoadSettingsToUi();
        HookSettings();
        ApplyTheme();
        UpdateThemeIcon();

        var ver = typeof(MainWindow).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion ?? "0.0.0";
        VersionText.Text = "버전 " + ver.Split('+')[0];
        _loading = false;

        var existing = startupFiles.Where(File.Exists).ToList();
        if (existing.Count > 0) AddFiles(existing.Select(f => System.IO.Path.GetFullPath(f)));
    }

    // ---------- 네비게이션 ----------
    private void Navigate(Button target)
    {
        foreach (var (btn, (page, title)) in _nav)
        {
            bool active = btn == target;
            btn.Classes.Set("active", active);
            page.IsVisible = active;
            if (active) PageTitle.Text = title;
        }
    }

    // ---------- 테마 ----------
    private void ApplyTheme()
    {
        Application.Current!.RequestedThemeVariant = _settings.Theme switch
        {
            1 => ThemeVariant.Light,
            2 => ThemeVariant.Dark,
            _ => ThemeVariant.Default,
        };
    }

    /// <summary>다크일 때는 해(라이트로 전환), 라이트일 때는 달(다크로 전환) 아이콘.</summary>
    private void UpdateThemeIcon() =>
        ThemeIcon.Kind = ActualThemeVariant == ThemeVariant.Dark ? "sun" : "moon";

    private void ToggleTheme()
    {
        bool isDark = ActualThemeVariant == ThemeVariant.Dark;        _settings.Theme = isDark ? 1 : 2;
        ThemeCombo.SelectedIndex = _settings.Theme;   // 선택 변경 핸들러가 적용·저장
    }

    // ---------- 설정 ----------
    private void LoadSettingsToUi()
    {
        ThemeCombo.SelectedIndex = Math.Clamp(_settings.Theme, 0, 2);
        OutputSame.IsChecked = !_settings.UseCustomOutputFolder;
        OutputCustom.IsChecked = _settings.UseCustomOutputFolder;
        OutputFolderBox.Text = _settings.OutputFolder;
        OpenAfterCheck.IsChecked = _settings.OpenFolderAfterConvert;
        RenumberCheck.IsChecked = _settings.Renumber;
        SectionBox.Text = _settings.SectionLabel;
        SettingsPathText.Text = "설정 파일: " + Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "BOM2Excel", "settings.json");
        UpdateOutputUi();
    }

    private void HookSettings()
    {
        ThemeCombo.SelectionChanged += (_, _) =>
        {
            _settings.Theme = ThemeCombo.SelectedIndex;
            ApplyTheme();
            SaveSettings();
        };
        OutputSame.IsCheckedChanged += (_, _) => OnOutputModeChanged();
        OutputCustom.IsCheckedChanged += (_, _) => OnOutputModeChanged();
        OpenAfterCheck.IsCheckedChanged += (_, _) => { _settings.OpenFolderAfterConvert = OpenAfterCheck.IsChecked == true; SaveSettings(); };
        RenumberCheck.IsCheckedChanged += (_, _) => { _settings.Renumber = RenumberCheck.IsChecked == true; SaveSettings(); };
        SectionBox.LostFocus += (_, _) => { _settings.SectionLabel = SectionBox.Text ?? ""; SaveSettings(); };
        BrowseFolderButton.Click += async (_, _) => await BrowseFolderAsync();
    }

    private void OnOutputModeChanged()
    {
        _settings.UseCustomOutputFolder = OutputCustom.IsChecked == true;
        UpdateOutputUi();
        SaveSettings();
    }

    private void UpdateOutputUi()
    {
        bool custom = OutputCustom.IsChecked == true;
        OutputFolderBox.IsEnabled = custom;
        BrowseFolderButton.IsEnabled = custom;
    }

    private void SaveSettings() { if (!_loading) _settings.Save(); }

    private async Task BrowseFolderAsync()
    {
        var res = await StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions { Title = "저장할 폴더 선택" });
        var path = res.FirstOrDefault()?.TryGetLocalPath();
        if (string.IsNullOrEmpty(path)) return;
        _settings.OutputFolder = path;
        OutputFolderBox.Text = path;
        SaveSettings();
    }

    // ---------- 파일 추가 ----------
    private void OnDragOver(object? sender, DragEventArgs e) =>
        e.DragEffects = e.Data.Contains(DataFormats.Files) ? DragDropEffects.Copy : DragDropEffects.None;

    private void OnDrop(object? sender, DragEventArgs e)
    {
        DropZone.Classes.Set("over", false);
        var items = e.Data.GetFiles();
        if (items == null) return;
        AddFiles(items.Select(i => i.TryGetLocalPath()));
    }

    private async Task BrowseAsync()
    {
        var res = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            AllowMultiple = true,
            Title = "BOM 파일 선택",
            FileTypeFilter = new[]
            {
                new FilePickerFileType("BOM 파일") { Patterns = new[] { "*.bom", "*.BOM", "*.txt", "*.tsv" } },
                FilePickerFileTypes.All,
            },
        });
        AddFiles(res.Select(f => f.TryGetLocalPath()));
    }

    private void AddFiles(IEnumerable<string?> paths)
    {
        foreach (var p in paths)
            if (!string.IsNullOrEmpty(p) && !_files.Any(f => f.Path == p)) _files.Add(new FileEntry(p));
        // 프로젝트명 칸은 자동으로 채우지 않는다. (비워 두면 변환 시 각 파일 이름을 사용)
        StatusText.Text = $"{_files.Count}개 파일 대기 중";
    }

    private void OnRemoveClick(object? sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: FileEntry entry }) _files.Remove(entry);
    }

    // ---------- 변환 ----------
    private void ConvertAll()
    {
        if (_files.Count == 0) { StatusText.Text = "변환할 파일이 없습니다. 파일을 끌어다 놓아 주세요."; return; }

        int ok = 0, fail = 0;
        string? lastOut = null;
        foreach (var entry in _files)
        {
            try
            {
                var doc = BomFileParser.ParseFile(entry.Path);
                var baseName = System.IO.Path.GetFileNameWithoutExtension(entry.Path);
                var opt = new ExportOptions
                {
                    ProjectName = _files.Count == 1 && !string.IsNullOrWhiteSpace(ProjectName.Text) ? ProjectName.Text!.Trim() : baseName,
                    DocumentTitle = DocTitle.Text ?? "",
                    Date = !string.IsNullOrWhiteSpace(DateText.Text) ? DateText.Text!.Trim() : doc.ReportDate?.ToString("yyyy-MM-dd") ?? "",
                    Author = Author.Text ?? "",
                    BoardFabRevision = FabRev.Text ?? "",
                    DocumentRevision = DocRev.Text ?? "",
                    SectionLabel = string.IsNullOrWhiteSpace(_settings.SectionLabel) ? "SMD, DIP" : _settings.SectionLabel,
                    Renumber = _settings.Renumber,
                };

                var outDir = _settings.UseCustomOutputFolder && Directory.Exists(_settings.OutputFolder)
                    ? _settings.OutputFolder
                    : System.IO.Path.GetDirectoryName(entry.Path)!;
                var outPath = System.IO.Path.Combine(outDir, baseName + ".xlsx");
                ExcelExporter.Export(doc, opt, outPath);

                entry.OutputPath = outPath;
                entry.Status = $"완료 · {doc.Items.Count}행";
                entry.StatusBrush = (IBrush)Application.Current!.Resources["OkBrush"]!;
                lastOut = outPath;
                ok++;
            }
            catch (Exception ex)
            {
                entry.Status = "실패";
                entry.StatusBrush = (IBrush)Application.Current!.Resources["ErrBrush"]!;
                fail++;
                StatusText.Text = $"{entry.Name}: {ex.Message}";
            }
        }

        if (fail == 0) StatusText.Text = $"{ok}개 파일 변환 완료" + (lastOut != null ? $" → {lastOut}" : "");
        else StatusText.Text = $"성공 {ok} · 실패 {fail} — {StatusText.Text}";

        if (ok > 0 && _settings.OpenFolderAfterConvert && lastOut != null)
        {
            try { Process.Start(new ProcessStartInfo("explorer.exe", $"/select,\"{lastOut}\"") { UseShellExecute = true }); }
            catch { /* 탐색기 실행 실패는 무시 */ }
        }
    }
}
