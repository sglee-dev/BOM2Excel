using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using BOM2Excel.Core.Update;
using Xunit;

namespace BOM2Excel.Tests;

public class UpdateTests
{
    private const string AssetUrl = "https://github.com/sglee-dev/BOM2Excel/releases/download/v0.3.0/BOM2Excel-Setup-0.3.0.exe";

    private static string Json(string assetUrl = AssetUrl, string digest = "", bool prerelease = false, string tag = "v0.3.0") => $$"""
    {
      "tag_name": "{{tag}}", "draft": false, "prerelease": {{(prerelease ? "true" : "false")}},
      "html_url": "https://github.com/sglee-dev/BOM2Excel/releases/tag/{{tag}}",
      "body": "### 변경\n- 새 기능",
      "assets": [
        { "name": "notes.txt", "browser_download_url": "https://github.com/sglee-dev/BOM2Excel/releases/download/{{tag}}/notes.txt", "size": 5 },
        { "name": "BOM2Excel-Setup-0.3.0.exe", "browser_download_url": "{{assetUrl}}", "size": 4, "digest": "{{digest}}" }
      ]
    }
    """;

    [Theory]
    [InlineData("v0.2.3", 0, 2, 3)]
    [InlineData("0.2.3+abc123", 0, 2, 3)]
    [InlineData("1.0", 1, 0, 0)]
    [InlineData("V10.20.30-beta", 10, 20, 30)]
    public void ParsesVersions(string text, int major, int minor, int patch)
    {
        Assert.True(UpdateChecker.TryParseVersion(text, out var v));
        Assert.Equal(new Version(major, minor, patch), v);
    }

    [Theory]
    [InlineData("")]
    [InlineData("latest")]
    [InlineData(null)]
    public void RejectsBadVersions(string? text) => Assert.False(UpdateChecker.TryParseVersion(text, out _));

    [Fact]
    public void ComparesVersionsNumerically()
    {
        Assert.True(UpdateChecker.IsNewer(new Version(0, 10, 0), new Version(0, 9, 9)));   // 문자열 비교였다면 틀리는 경우
        Assert.True(UpdateChecker.IsNewer(new Version(0, 2, 3), new Version(0, 2, 2)));
        Assert.False(UpdateChecker.IsNewer(new Version(0, 2, 2), new Version(0, 2, 2)));
        Assert.False(UpdateChecker.IsNewer(new Version(0, 2, 1), new Version(0, 2, 2)));
    }

    [Fact]
    public void ParsesReleaseAndPicksInstaller()
    {
        var r = UpdateChecker.ParseRelease(Json(digest: "sha256:ABCDEF"));
        Assert.NotNull(r);
        Assert.Equal(new Version(0, 3, 0), r!.Version);
        Assert.Equal("BOM2Excel-Setup-0.3.0.exe", r.AssetName);
        Assert.Equal(AssetUrl, r.AssetUrl);
        Assert.Equal(4, r.AssetSize);
        Assert.Equal("abcdef", r.Sha256);
        Assert.Contains("새 기능", r.Notes);
    }

    [Fact]
    public void IgnoresPrereleaseAndDraft()
    {
        Assert.Null(UpdateChecker.ParseRelease(Json(prerelease: true)));
        Assert.Null(UpdateChecker.ParseRelease("""{ "tag_name": "v9.0.0", "draft": true, "assets": [] }"""));
    }

    [Fact]
    public void RejectsInstallerFromUntrustedHost()
    {
        var r = UpdateChecker.ParseRelease(Json(assetUrl: "https://evil.example.com/BOM2Excel-Setup-0.3.0.exe"));
        Assert.NotNull(r);
        Assert.Null(r!.AssetUrl);   // 신뢰할 수 없는 주소는 내려받기 대상에서 제외
    }

    [Theory]
    [InlineData("http://github.com/sglee-dev/BOM2Excel/releases/download/v1/a.exe")]
    [InlineData("https://github.com/other/repo/releases/download/v1/a.exe")]
    [InlineData("https://github.com.evil.com/sglee-dev/BOM2Excel/releases/download/v1/a.exe")]
    public void UrlWhitelistIsStrict(string url) => Assert.False(UpdateChecker.IsTrustedDownloadUrl(url));

    private sealed class StubHandler(byte[] body) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(body) });
    }

    private static ReleaseInfo Release(byte[] body, string? sha) =>
        new(new Version(0, 3, 0), "v0.3.0", "", "", "BOM2Excel-Setup-0.3.0.exe", AssetUrl, body.Length, sha);

    [Fact]
    public async Task DownloadsAndVerifiesChecksum()
    {
        var body = new byte[] { 1, 2, 3, 4 };
        var sha = Convert.ToHexString(SHA256.HashData(body)).ToLowerInvariant();
        var dest = Path.Combine(Path.GetTempPath(), "b2x-test-" + Guid.NewGuid().ToString("N"), "setup.exe");
        try
        {
            using var http = new HttpClient(new StubHandler(body));
            await UpdateChecker.DownloadAsync(http, Release(body, sha), dest);
            Assert.Equal(body, await File.ReadAllBytesAsync(dest));
            Assert.False(File.Exists(dest + ".part"));
        }
        finally { try { Directory.Delete(Path.GetDirectoryName(dest)!, true); } catch { } }
    }

    [Fact]
    public async Task ChecksumMismatchLeavesNoFile()
    {
        var body = new byte[] { 1, 2, 3, 4 };
        var dest = Path.Combine(Path.GetTempPath(), "b2x-test-" + Guid.NewGuid().ToString("N"), "setup.exe");
        try
        {
            using var http = new HttpClient(new StubHandler(body));
            await Assert.ThrowsAsync<InvalidDataException>(() =>
                UpdateChecker.DownloadAsync(http, Release(body, new string('0', 64)), dest));
            Assert.False(File.Exists(dest));
            Assert.False(File.Exists(dest + ".part"));
        }
        finally { try { Directory.Delete(Path.GetDirectoryName(dest)!, true); } catch { } }
    }
}
