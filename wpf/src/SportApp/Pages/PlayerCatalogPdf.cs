using System.Globalization;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using SportApp.Models;

namespace SportApp.Pages;

internal static class PlayerCatalogPdf
{
    private const int PageWidth = 595;
    private const int PageHeight = 842;
    private const int Scale = 2;
    private const int PlayersPerPage = 4;
    private static readonly Brush Plum = new SolidColorBrush(Color.FromRgb(88, 48, 73));
    private static readonly Brush Ink = new SolidColorBrush(Color.FromRgb(37, 28, 38));
    private static readonly Brush Card = new SolidColorBrush(Color.FromRgb(255, 246, 238));
    private static readonly CultureInfo Russian = CultureInfo.GetCultureInfo("ru-RU");

    public static void Save(string path, string team, IReadOnlyList<Player> players)
    {
        var pages = players.Chunk(PlayersPerPage).ToArray();
        using var file = File.Create(path);
        var offsets = new List<long> { 0 };

        void Write(string value) => file.Write(Encoding.ASCII.GetBytes(value));

        void StartObject()
        {
            var number = offsets.Count;
            offsets.Add(file.Position);
            Write(FormattableString.Invariant($"{number} 0 obj\n"));
        }

        void WriteStream(string attributes, byte[] bytes)
        {
            Write(FormattableString.Invariant($"<< {attributes} /Length {bytes.Length} >>\nstream\n"));
            file.Write(bytes);
            Write("\nendstream\nendobj\n");
        }

        Write("%PDF-1.4\n");
        StartObject();
        Write("<< /Type /Catalog /Pages 2 0 R >>\nendobj\n");
        StartObject();
        var children = string.Join(" ", Enumerable.Range(0, pages.Length)
            .Select(index => FormattableString.Invariant($"{3 + index * 3} 0 R")));
        Write(FormattableString.Invariant($"<< /Type /Pages /Count {pages.Length} /Kids [{children}] >>\nendobj\n"));

        for (var index = 0; index < pages.Length; index++)
        {
            var image = RenderPage(team, pages[index], index + 1, pages.Length);
            var pageObject = 3 + index * 3;

            StartObject();
            Write(FormattableString.Invariant($"<< /Type /Page /Parent 2 0 R /MediaBox [0 0 {PageWidth} {PageHeight}] /Resources << /XObject << /PageImage {pageObject + 2} 0 R >> >> /Contents {pageObject + 1} 0 R >>\nendobj\n"));

            StartObject();
            WriteStream("", Encoding.ASCII.GetBytes(FormattableString.Invariant(
                $"q {PageWidth} 0 0 {PageHeight} 0 0 cm /PageImage Do Q")));

            StartObject();
            WriteStream(FormattableString.Invariant(
                $"/Type /XObject /Subtype /Image /Width {PageWidth * Scale} /Height {PageHeight * Scale} /ColorSpace /DeviceRGB /BitsPerComponent 8 /Filter /DCTDecode"), image);
        }

        var xref = file.Position;
        Write(FormattableString.Invariant($"xref\n0 {offsets.Count}\n0000000000 65535 f \n"));
        foreach (var offset in offsets.Skip(1))
        {
            Write(FormattableString.Invariant($"{offset:D10} 00000 n \n"));
        }

        Write(FormattableString.Invariant($"trailer\n<< /Size {offsets.Count} /Root 1 0 R >>\nstartxref\n{xref}\n%%EOF\n"));
    }

    private static byte[] RenderPage(string team, Player[] players, int page, int pageCount)
    {
        var visual = new DrawingVisual();
        using (var drawing = visual.RenderOpen())
        {
            drawing.PushTransform(new ScaleTransform(Scale, Scale));
            drawing.DrawRectangle(Brushes.White, null, new Rect(0, 0, PageWidth, PageHeight));
            drawing.DrawRectangle(Plum, null, new Rect(0, 0, PageWidth, 110));
            DrawText(drawing, "Каталог игроков", 36, 24, 29, Brushes.White, bold: true);
            DrawText(drawing, team == "Все" ? "Все команды" : $"Команда: {team}", 37, 70, 14, Brushes.White);
            for (var index = 0; index < players.Length; index++)
            {
                var player = players[index];
                var top = 130 + index * 156;
                drawing.DrawRoundedRectangle(Card, null, new Rect(36, top, 523, 142), 8, 8);
                DrawPhoto(drawing, player.PhotoPlayerPath, new Rect(48, top + 12, 98, 118));
                DrawText(drawing, player.Name, 164, top + 12, 18, Plum, bold: true, maxLines: 2);
                DrawText(drawing, $"Позиция: {player.Position}", 164, top + 62, 12, Ink);
                DrawText(drawing, $"Возраст: {player.Age}", 164, top + 81, 12, Ink);
                DrawText(drawing, $"Команда: {player.TeamName}", 164, top + 100, 12, Ink);
                DrawText(drawing, $"Тренер: {player.TeamCoach}", 164, top + 119, 12, Ink);
            }

            DrawText(drawing, $"Страница {page} из {pageCount}", 36, 798, 11, Plum);
            drawing.Pop();
        }

        var bitmap = new RenderTargetBitmap(PageWidth * Scale, PageHeight * Scale, 96, 96, PixelFormats.Pbgra32);
        bitmap.Render(visual);
        var encoder = new JpegBitmapEncoder { QualityLevel = 92 };
        encoder.Frames.Add(BitmapFrame.Create(bitmap));
        using var output = new MemoryStream();
        encoder.Save(output);
        return output.ToArray();
    }

    private static void DrawPhoto(DrawingContext drawing, string path, Rect box)
    {
        var image = ReadPhoto(path) ?? ReadPhoto(Path.Combine(AppContext.BaseDirectory, "Images", "noPhoto.png"));
        if (image is null)
        {
            DrawText(drawing, "Нет фото", box.Left, box.Top + 48, 12, Plum);
            return;
        }

        var scale = Math.Min(box.Width / image.PixelWidth, box.Height / image.PixelHeight);
        var width = image.PixelWidth * scale;
        var height = image.PixelHeight * scale;
        drawing.DrawImage(image, new Rect(box.X + (box.Width - width) / 2, box.Y + (box.Height - height) / 2, width, height));
    }

    private static BitmapImage? ReadPhoto(string path)
    {
        try
        {
            using var stream = File.OpenRead(path);
            var image = new BitmapImage();
            image.BeginInit();
            image.CacheOption = BitmapCacheOption.OnLoad;
            image.DecodePixelWidth = 360;
            image.StreamSource = stream;
            image.EndInit();
            return image;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or NotSupportedException or FormatException)
        {
            return null;
        }
    }

    private static void DrawText(DrawingContext drawing, string text, double x, double y, double size,
        Brush brush, bool bold = false, int maxLines = 1)
    {
        var typeface = new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal,
            bold ? FontWeights.SemiBold : FontWeights.Normal, FontStretches.Normal);
        var formatted = new FormattedText(text, Russian, FlowDirection.LeftToRight, typeface, size, brush, Scale)
        {
            MaxTextWidth = PageWidth - x - 48,
            MaxLineCount = maxLines,
            Trimming = TextTrimming.CharacterEllipsis
        };
        drawing.DrawText(formatted, new Point(x, y));
    }
}
