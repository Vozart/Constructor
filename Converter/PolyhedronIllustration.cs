using Core;
using SkiaSharp;
using System.Globalization;
using System.Numerics;

namespace Converter;

public static class PolyhedronIllustration
{
    private const int Width = 760;
    private const int Height = 460;

    public static byte[] GeneratePng(TaskData task)
    {
        using var surface = SKSurface.Create(new SKImageInfo(Width, Height));
        surface.Canvas.Clear(SKColors.White);
        Draw(surface.Canvas, new SKRect(0, 0, Width, Height), task);
        using var image = surface.Snapshot();
        using var png = image.Encode(SKEncodedImageFormat.Png, 100);
        return png.ToArray();
    }

    public static void Draw(SKCanvas canvas, SKRect area, TaskData task)
    {
        ArgumentNullException.ThrowIfNull(task);
        if (task.ID is not ("3.1.4" or "3.1.8"))
            throw new ArgumentException("Чертёж поддерживается для задач 3.1.4 и 3.1.8.", nameof(task));
        if (area.Width <= 0 || area.Height <= 0)
            throw new ArgumentException("Область чертежа должна иметь положительные размеры.", nameof(area));

        var shape = OrthogonalPrism.FromInputData(task.InputData);
        float scale = Math.Min(area.Width / Width, area.Height / Height);
        canvas.Save();
        try
        {
            canvas.Translate(area.MidX - Width * scale / 2, area.MidY - Height * scale / 2);
            canvas.Scale(scale);
            DrawPrism(canvas, shape);
        }
        finally
        {
            canvas.Restore();
        }
    }

    private static void DrawPrism(SKCanvas canvas, OrthogonalPrism shape)
    {
        var profile = new List<Point3D> { new(0, 0, 0), new(shape.Width, 0, 0) };
        int x = shape.Width;
        foreach (var (width, height) in shape.Sections.Reverse())
        {
            profile.Add(new Point3D(x, height, 0));
            x -= width;
            profile.Add(new Point3D(x, height, 0));
        }

        var depth = new Point3D(0, 0, shape.Depth);
        var camera = new Camera3D();
        // Квадратная область даёт один и тот же масштаб фигуре стоя и на боку.
        const float drawingSize = Height - 80;
        camera.FitToArea(profile.Concat(profile.Select(point => point + depth)),
            (Width - drawingSize) / 2, 30, (Width + drawingSize) / 2, Height - 50);

        DrawEdges(canvas, camera, profile, shape, depth);
        DrawDimensions(canvas, camera, shape, depth);
    }

    private static void DrawEdges(SKCanvas canvas, Camera3D camera,
        IReadOnlyList<Point3D> profile, OrthogonalPrism shape, Point3D depth)
    {
        var edges = new List<(Point3D Start, Point3D End)>();
        for (int i = 0; i < profile.Count; i++)
        {
            var start = profile[i];
            var end = profile[(i + 1) % profile.Count];
            edges.Add((start, end));
            edges.Add((start + depth, end + depth));
            edges.Add((start, start + depth));
        }

        var projected = edges.Select(edge => (Start: Project(edge.Start), End: Project(edge.End))).ToArray();
        var nearer = (Project(new Point3D(0, 0, 1)) - Project(new Point3D(0, 0, 0))) / camera.Scale;
        var segments = new List<(Vector2 Start, Vector2 End, bool Hidden)>();
        const float epsilon = 0.00001f;
        for (int i = 0; i < edges.Count; i++)
        {
            var (start, end) = edges[i];
            var (screenStart, screenEnd) = projected[i];
            var cuts = EdgeCuts(screenStart, screenEnd, projected);
            float previous = 0;
            float runStart = 0;
            bool? runHidden = null;
            foreach (float cut in cuts)
            {
                if (cut - previous <= epsilon)
                    continue;

                // Между пересечениями проекций рёбер видимость постоянна.
                var midpoint = start + (end - start) * ((previous + cut) / 2);
                bool hidden = IsOccluded(midpoint, shape, nearer.X, -nearer.Y);
                if (runHidden is bool current && current != hidden)
                {
                    AddSegment(runStart, previous, current);
                    runStart = previous;
                }

                runHidden = hidden;
                previous = cut;
            }

            if (runHidden is bool last)
                AddSegment(runStart, 1, last);

            void AddSegment(float from, float to, bool hidden) =>
                segments.Add((Vector2.Lerp(screenStart, screenEnd, from),
                    Vector2.Lerp(screenStart, screenEnd, to), hidden));
        }

        using var hiddenPattern = SKPathEffect.CreateDash([6, 4], 0);
        using var hiddenPaint = new SKPaint
        {
            Color = SKColors.Gray, Style = SKPaintStyle.Stroke, StrokeWidth = 1.5f,
            IsAntialias = true, PathEffect = hiddenPattern
        };
        using var visiblePaint = new SKPaint
        {
            Color = SKColors.Black, Style = SKPaintStyle.Stroke, StrokeWidth = 2, IsAntialias = true
        };
        foreach (var segment in segments.OrderByDescending(segment => segment.Hidden))
            canvas.DrawLine(segment.Start.X, segment.Start.Y, segment.End.X, segment.End.Y,
                segment.Hidden ? hiddenPaint : visiblePaint);

        Vector2 Project(Point3D point)
        {
            var projectedPoint = camera.Project(point);
            return new Vector2(projectedPoint.X, projectedPoint.Y);
        }
    }

    private static List<float> EdgeCuts(Vector2 start, Vector2 end,
        (Vector2 Start, Vector2 End)[] edges)
    {
        var cuts = new List<float> { 1 };
        Vector2 direction = end - start;
        float lengthSquared = direction.LengthSquared();
        foreach (var edge in edges)
        {
            Vector2 other = edge.End - edge.Start;
            Vector2 offset = edge.Start - start;
            float determinant = Cross(direction, other);
            if (Math.Abs(determinant) < 0.01f)
            {
                if (Math.Abs(Cross(offset, direction)) < 0.01f)
                {
                    TryAdd(Vector2.Dot(offset, direction) / lengthSquared);
                    TryAdd(Vector2.Dot(edge.End - start, direction) / lengthSquared);
                }
                continue;
            }

            float alongOther = Cross(offset, direction) / determinant;
            if (alongOther is >= 0 and <= 1)
                TryAdd(Cross(offset, other) / determinant);
        }

        cuts.Sort();
        return cuts;

        void TryAdd(float value)
        {
            if (value is > 0 and < 1)
                cuts.Add(value);
        }

        static float Cross(Vector2 a, Vector2 b) => a.X * b.Y - a.Y * b.X;
    }

    private static bool IsOccluded(Point3D point, OrthogonalPrism shape, float towardX, float towardY)
    {
        const float epsilon = 0.0001f;
        int left = 0;
        foreach (var (width, height) in shape.Sections)
        {
            int right = left + width;
            // Луч (towardX, towardY, -1) идёт к камере вдоль линии той же проекции.
            float enter = Math.Max(Math.Max((left - point.X) / towardX, -point.Y / towardY), point.Z - shape.Depth);
            float exit = Math.Min(Math.Min((right - point.X) / towardX, (height - point.Y) / towardY), point.Z);
            if (exit > Math.Max(enter, epsilon) + epsilon)
                return true;

            left = right;
        }

        return false;
    }

    private static void DrawDimensions(SKCanvas canvas, Camera3D camera, OrthogonalPrism shape, Point3D depth)
    {
        using var font = new SKFont { Size = 20 };
        using var paint = new SKPaint { Color = SKColors.Black, TextAlign = SKTextAlign.Center, IsAntialias = true };

        var origin = camera.Project(new Point3D(0, 0, 0));
        var baseRight = camera.Project(new Point3D(shape.Width, 0, 0));
        DrawLength(canvas, font, paint, shape.Width, (origin.X + baseRight.X) / 2, origin.Y + 18);

        int x = 0;
        foreach (var (width, height) in shape.Sections)
        {
            var middle = camera.Project(new Point3D(x + width / 2f, height, 0));
            DrawLength(canvas, font, paint, width, middle.X, middle.Y + 15);
            x += width;
        }

        var left = shape.Sections[0];
        var right = shape.Sections[^1];
        var leftMiddle = camera.Project(new Point3D(0, left.Height / 2f, 0));
        var rightMiddle = camera.Project(new Point3D(shape.Width, right.Height / 2f, depth.Z));
        DrawLength(canvas, font, paint, left.Height, leftMiddle.X - 17, leftMiddle.Y);
        DrawLength(canvas, font, paint, right.Height, rightMiddle.X + 17, rightMiddle.Y);

        if (shape.Sections.Count == 3 && left.Height == right.Height)
        {
            int step = shape.Sections[1].Height - left.Height;
            var riser = camera.Project(new Point3D(left.Width, left.Height + step / 2f, 0));
            DrawLength(canvas, font, paint, Math.Abs(step), riser.X + (step < 0 ? 17 : -17), riser.Y);
        }

        var depthMiddle = camera.Project(new Point3D(shape.Width, right.Height, depth.Z * 0.38f));
        DrawLength(canvas, font, paint, shape.Depth, depthMiddle.X - 11, depthMiddle.Y - 6);
    }

    private static void DrawLength(SKCanvas canvas, SKFont font, SKPaint paint, int length, float x, float y)
    {
        string label = length.ToString(CultureInfo.InvariantCulture);
        canvas.DrawText(label, x, y + 6, font, paint);
    }
}
