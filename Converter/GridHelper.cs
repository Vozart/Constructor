using SkiaSharp;

namespace Converter;

public class GridHelper
{
    /// <summary>Рисует сетку без внешней рамки.</summary>
    public void DrawAnswerGrid(SKCanvas canvas, float left, float startY, float textWidth, float cellSize = 12f, int rows = 5)
    {
        int columns = (int)MathF.Floor(textWidth / cellSize);
        if (columns < 1 || rows < 1) return;

        using var paint = new SKPaint
        {
            Color = new SKColor(200, 200, 200),
            StrokeWidth = 0.5f,
            Style = SKPaintStyle.Stroke,
            IsAntialias = true
        };

        float right = left + columns * cellSize;
        float bottom = startY + rows * cellSize;
        for (int column = 1; column < columns; column++)
        {
            float x = left + column * cellSize;
            canvas.DrawLine(x, startY, x, bottom, paint);
        }

        for (int row = 1; row < rows; row++)
        {
            float y = startY + row * cellSize;
            canvas.DrawLine(left, y, right, y, paint);
        }
    }
}
