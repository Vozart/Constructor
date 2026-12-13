using SkiaSharp;

namespace Converter;

public sealed class SphereHelper : ImageHelper
{
    public SphereHelper()
    {
        _strokePaint.StrokeWidth = 1.6f;
        _dashPaint.StrokeWidth = 1.2f;
    }

    public void DrawSphere(SKCanvas canvas, SKPoint center, float radius,
        float sectionCompression = 0.36f, bool markCenter = false)
    {
        float sectionHeight = radius * sectionCompression;
        var section = new SKRect(center.X - radius, center.Y - sectionHeight,
            center.X + radius, center.Y + sectionHeight);

        canvas.DrawArc(section, 180, 180, false, _dashPaint);
        canvas.DrawArc(section, 0, 180, false, _strokePaint);
        canvas.DrawCircle(center, radius, _strokePaint);
        if (markCenter)
            canvas.DrawCircle(center, 2.5f, _vertexPaint);
    }

    public void DrawInCube(SKCanvas canvas, SKRect area)
    {
        const float radius = 1f;
        using var box = BoxHelper.Cube(2 * radius);
        using var mesh = box.Build();

        // Ортогональная проекция сохраняет круглый силуэт сферы.
        const float yaw = 0.58f;
        const float pitch = 0.39f;
        float sinPitch = MathF.Sin(pitch);
        var horizontal = new Point3D(MathF.Cos(yaw), 0, MathF.Sin(yaw));
        var vertical = new Point3D(-MathF.Sin(yaw) * sinPitch, MathF.Cos(pitch), MathF.Cos(yaw) * sinPitch);
        var center3D = new Point3D(radius, radius, radius);
        var center = new SKPoint(area.MidX, area.MidY);

        var points = mesh.Vertices.Select(point => point - center3D).ToArray();
        float halfWidth = points.Max(point => MathF.Abs(point.Dot(horizontal)));
        float halfHeight = points.Max(point => MathF.Abs(point.Dot(vertical)));
        float scale = MathF.Min(MathF.Max(1f, area.Width - 2 * LabelPadding) / (2 * halfWidth),
            MathF.Max(1f, area.Height - 2 * LabelPadding) / (2 * halfHeight));
        var projected = points.Select(point => new SKPoint(center.X + scale * point.Dot(horizontal),
            center.Y - scale * point.Dot(vertical))).ToArray();

        DrawEdges(hidden: true, _dashPaint);
        float projectedRadius = radius * scale;
        canvas.DrawOval(center.X, center.Y, projectedRadius, projectedRadius * sinPitch, _black_dashPaint);
        canvas.DrawCircle(center, projectedRadius, _black_dashPaint);
        DrawEdges(hidden: false, _strokePaint);

        void DrawEdges(bool hidden, SKPaint paint)
        {
            foreach (var (a, b) in mesh.Edges)
            {
                bool isHidden = mesh.HiddenEdges.Contains((a, b)) || mesh.HiddenEdges.Contains((b, a));
                if (isHidden == hidden)
                    canvas.DrawLine(projected[a], projected[b], paint);
            }
        }
    }
}
