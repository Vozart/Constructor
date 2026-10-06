using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using SkiaSharp;
using System;
using System.IO;
using System.Text;

namespace Converter 
{
    /// <summary>
    /// Класс-помощник, без которого SkiaSharp и QuestPDF вместе не работают.
    /// </summary>
    public static class Skia_Quest_HelperClass
    {
        public static void SkiaSharpSvgCanvas(this IContainer container, Action<SKCanvas, Size> drawOnCanvas)
        {
            container.Svg(size =>
            {
                using (var stream = new MemoryStream())
                {
                    using (var canvas = SKSvgCanvas.Create(new SKRect(0, 0, size.Width, size.Height), stream))
                    {
                        drawOnCanvas(canvas, size);
                    }
                    return System.Text.Encoding.UTF8.GetString(stream.ToArray());
                }
            });
        }
    }
}