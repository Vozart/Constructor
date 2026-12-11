using Core;
using SkiaSharp;
using System.Globalization;
using System.Numerics;

namespace Converter;

public static class PolyhedronIllustration
{
    private const int Width = 760;
    private const int Height = 520;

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
        const float drawingSize = 380;
        camera.FitToArea(profile.Concat(profile.Select(point => point + depth)),
            (Width - drawingSize) / 2, 80, (Width + drawingSize) / 2, Height - 80);

        using var helper = new ImageHelper();
        var edges = DrawEdges(canvas, camera, profile, shape, depth, helper);
        DrawDimensions(canvas, camera, shape, depth, helper, edges);
    }

    private static (Vector2 Start, Vector2 End)[] DrawEdges(SKCanvas canvas, Camera3D camera,
        IReadOnlyList<Point3D> profile, OrthogonalPrism shape, Point3D depth, ImageHelper helper)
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

        foreach (var segment in segments.OrderByDescending(segment => segment.Hidden))
            canvas.DrawLine(segment.Start.X, segment.Start.Y, segment.End.X, segment.End.Y,
                segment.Hidden ? helper._dashPaint : helper._strokePaint);

        return projected;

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

    private static void DrawDimensions(SKCanvas canvas, Camera3D camera,
        OrthogonalPrism shape, Point3D depth, ImageHelper helper, (Vector2 Start, Vector2 End)[] edges)
    {
        helper._font.Size = 80;
        helper._textPaint.Typeface = helper._font.Typeface;
        helper._textPaint.TextSize = helper._font.Size;
        helper._textPaint.TextAlign = SKTextAlign.Center;
        float halfHeight = helper._font.Metrics.CapHeight / 2;
        var labels = new List<SKRect>();
        using var leader = helper._strokePaint.Clone();
        leader.Color = SKColors.DimGray;

        Label(shape.Width, new(0, 0, 0), new(shape.Width, 0, 0), Vector2.UnitY);

        var left = shape.Sections[0];
        var right = shape.Sections[^1];
        Label(left.Height, new(0, 0, 0), new(0, left.Height, 0), -Vector2.UnitX);
        Label(right.Height, new(shape.Width, 0, depth.Z), new(shape.Width, right.Height, depth.Z), Vector2.UnitX);
        Label(shape.Depth, new(shape.Width, right.Height, 0), new(shape.Width, right.Height, depth.Z),
            new Vector2(0.6f, -1f));

        int x = 0;
        foreach (var (width, height) in shape.Sections)
        {
            Label(width, new(x, height, 0), new(x + width, height, 0), -Vector2.UnitY);
            x += width;
        }

        if (shape.Sections.Count == 3 && left.Height == right.Height)
        {
            int middleHeight = shape.Sections[1].Height;
            Label(Math.Abs(middleHeight - left.Height), new(left.Width, left.Height, 0),
                new(left.Width, middleHeight, 0), middleHeight < left.Height ? Vector2.UnitX : -Vector2.UnitX);
        }

        void Label(int length, Point3D start, Point3D end, Vector2 outward)
        {
            SKPoint a = camera.Project(start);
            SKPoint b = camera.Project(end);
            var middle = new Vector2((a.X + b.X) / 2, (a.Y + b.Y) / 2);
            var along = Vector2.Normalize(new Vector2(b.X - a.X, b.Y - a.Y));
            outward = Vector2.Normalize(outward);
            string text = length.ToString(CultureInfo.InvariantCulture);
            float halfWidth = helper._textPaint.MeasureText(text) / 2 + 6;
            float paddedHeight = halfHeight + 6;

            foreach (float side in new[] { 1f, -1f })
            foreach (int distance in new[] { 44, 64, 88, 112, 136, 160 })
            foreach (int offset in new[] { 0, -24, 24, -48, 48, -72, 72, -96, 96, -120, 120 })
            {
                Vector2 center = middle + side * distance * outward + offset * along;
                var bounds = new SKRect(center.X - halfWidth, center.Y - paddedHeight,
                    center.X + halfWidth, center.Y + paddedHeight);
                if (bounds.Left < 3 || bounds.Top < 3 || bounds.Right > Width - 3 || bounds.Bottom > Height - 3 ||
                    labels.Any(label => label.IntersectsWith(bounds)) ||
                    edges.Any(edge => Crosses(bounds, edge.Start, edge.End)))
                    continue;

                labels.Add(bounds);
                if (distance > 44 || offset != 0 || side < 0)
                {
                    Vector2 delta = center - middle;
                    float fraction = MathF.Min(halfWidth / MathF.Abs(delta.X), paddedHeight / MathF.Abs(delta.Y));
                    Vector2 tip = center - delta * fraction;
                    canvas.DrawLine(middle.X, middle.Y, tip.X, tip.Y, leader);
                }
                canvas.DrawText(text, center.X, center.Y + halfHeight, helper._font, helper._textPaint);
                return;
            }
        }

        static bool Crosses(SKRect bounds, Vector2 a, Vector2 b)
        {
            if (MathF.Max(a.X, b.X) < bounds.Left || MathF.Min(a.X, b.X) > bounds.Right ||
                MathF.Max(a.Y, b.Y) < bounds.Top || MathF.Min(a.Y, b.Y) > bounds.Bottom)
                return false;

            Vector2 direction = b - a;
            float cross = direction.X * (bounds.MidY - a.Y) - direction.Y * (bounds.MidX - a.X);
            return MathF.Abs(cross) <= (MathF.Abs(direction.X) * bounds.Height +
                MathF.Abs(direction.Y) * bounds.Width) / 2;
        }
    }
}
