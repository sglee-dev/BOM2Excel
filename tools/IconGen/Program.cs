// BOM2Excel 앱 아이콘 생성기 (후보 C): 보라→파랑 그라데이션 라운드 타일 + 문서(.BOM) → 표(엑셀) 그림.
// 사용: dotnet run --project tools\IconGen -- <출력.ico> [로고.png]
using SkiaSharp;

if (args.Length < 1) { Console.Error.WriteLine("usage: IconGen <out.ico> [preview.png]"); return 1; }

int[] sizes = { 16, 24, 32, 48, 64, 128, 256 };
var pngs = sizes.Select(Render).ToList();

// ICO 작성 (PNG 압축 엔트리)
using (var fs = File.Create(args[0]))
using (var w = new BinaryWriter(fs))
{
    w.Write((short)0); w.Write((short)1); w.Write((short)sizes.Length);
    int offset = 6 + 16 * sizes.Length;
    for (int i = 0; i < sizes.Length; i++)
    {
        int s = sizes[i];
        w.Write((byte)(s >= 256 ? 0 : s)); w.Write((byte)(s >= 256 ? 0 : s));
        w.Write((byte)0); w.Write((byte)0);
        w.Write((short)1); w.Write((short)32);
        w.Write(pngs[i].Length); w.Write(offset);
        offset += pngs[i].Length;
    }
    foreach (var p in pngs) w.Write(p);
}
if (args.Length > 1) File.WriteAllBytes(args[1], pngs[^1]);
Console.WriteLine($"wrote {args[0]} ({sizes.Length} sizes)");
return 0;

static byte[] Render(int size)
{
    using var bmp = new SKBitmap(size, size, SKColorType.Rgba8888, SKAlphaType.Premul);
    using var canvas = new SKCanvas(bmp);
    canvas.Clear(SKColors.Transparent);

    float r = size * 0.23f;
    using (var tile = new SKPaint { IsAntialias = true })
    {
        tile.Shader = SKShader.CreateLinearGradient(
            new SKPoint(0, 0), new SKPoint(size, size),
            new[] { SKColor.Parse("#B56BFF"), SKColor.Parse("#5B8DFF") }, null, SKShaderTileMode.Clamp);
        canvas.DrawRoundRect(new SKRect(0, 0, size, size), r, r, tile);
    }

    // 후보 C: 문서(.BOM) → 표(엑셀). 160 단위 좌표계로 그린다.
    canvas.Scale(size / 160f);
    var white = new SKPaint { IsAntialias = true, Color = SKColors.White };
    var line = new SKPaint { IsAntialias = true, Color = SKColor.Parse("#B9B4FF") };
    var lineStroke = new SKPaint { IsAntialias = true, Color = SKColor.Parse("#B9B4FF"), Style = SKPaintStyle.Stroke, StrokeWidth = 3 };
    var head = new SKPaint { IsAntialias = true, Color = SKColor.Parse("#4C7DFF") };
    var arrow = new SKPaint { IsAntialias = true, Color = SKColors.White, Style = SKPaintStyle.Stroke, StrokeWidth = 6, StrokeCap = SKStrokeCap.Round, StrokeJoin = SKStrokeJoin.Round };

    // 문서
    canvas.DrawRoundRect(new SKRect(22, 42, 66, 118), 7, 7, white);
    canvas.DrawRoundRect(new SKRect(30, 56, 58, 61), 2.5f, 2.5f, line);
    canvas.DrawRoundRect(new SKRect(30, 68, 58, 73), 2.5f, 2.5f, line);
    canvas.DrawRoundRect(new SKRect(30, 80, 50, 85), 2.5f, 2.5f, line);

    // 화살표
    using (var path = new SKPath())
    {
        path.MoveTo(74, 80); path.LineTo(94, 80);
        path.MoveTo(87, 72); path.LineTo(95, 80); path.LineTo(87, 88);
        canvas.DrawPath(path, arrow);
    }

    // 표 (파란 머리글 + 격자)
    var table = new SKRoundRect(new SKRect(102, 46, 144, 114), 7, 7);
    canvas.DrawRoundRect(table, white);
    canvas.Save();
    canvas.ClipRoundRect(table, antialias: true);
    canvas.DrawRect(new SKRect(102, 46, 144, 62), head);
    canvas.DrawLine(102, 78, 144, 78, lineStroke);
    canvas.DrawLine(102, 94, 144, 94, lineStroke);
    canvas.DrawLine(123, 62, 123, 114, lineStroke);
    canvas.Restore();

    using var img = SKImage.FromBitmap(bmp);
    return img.Encode(SKEncodedImageFormat.Png, 100).ToArray();
}
