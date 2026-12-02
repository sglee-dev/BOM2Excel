// BOM2Excel 앱 아이콘 생성기 (후보 B): 보라→파랑 그라데이션 라운드 타일 + 흰색 Phosphor "swap" Duotone.
// 사용: dotnet run --project tools\IconGen -- <출력.ico> [미리보기.png]
// Phosphor Icons © Phosphor Icons, MIT License.
using SkiaSharp;

const string SwapBg = "M216,48V152a8,8,0,0,1-8,8H168v48a8,8,0,0,1-8,8H48a8,8,0,0,1-8-8V104a8,8,0,0,1,8-8H88V48a8,8,0,0,1,8-8H208A8,8,0,0,1,216,48Z";
const string SwapFg = "M224,48V152a16,16,0,0,1-16,16H99.31l10.35,10.34a8,8,0,0,1-11.32,11.32l-24-24a8,8,0,0,1,0-11.32l24-24a8,8,0,0,1,11.32,11.32L99.31,152H208V48H96v8a8,8,0,0,1-16,0V48A16,16,0,0,1,96,32H208A16,16,0,0,1,224,48ZM168,192a8,8,0,0,0-8,8v8H48V104H156.69l-10.35,10.34a8,8,0,0,0,11.32,11.32l24-24a8,8,0,0,0,0-11.32l-24-24a8,8,0,0,0-11.32,11.32L156.69,88H48a16,16,0,0,0-16,16V208a16,16,0,0,0,16,16H160a16,16,0,0,0,16-16v-8A8,8,0,0,0,168,192Z";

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

    // 아이콘은 타일의 약 62% 크기로 중앙 배치
    float icon = size * 0.62f, scale = icon / 256f, off = (size - icon) / 2f;
    canvas.Translate(off, off);
    canvas.Scale(scale);
    using (var bg = new SKPaint { IsAntialias = true, Color = new SKColor(255, 255, 255, 51) })   // 20%
        canvas.DrawPath(SKPath.ParseSvgPathData(SwapBg), bg);
    using (var fg = new SKPaint { IsAntialias = true, Color = SKColors.White })
        canvas.DrawPath(SKPath.ParseSvgPathData(SwapFg), fg);

    using var img = SKImage.FromBitmap(bmp);
    return img.Encode(SKEncodedImageFormat.Png, 100).ToArray();
}
