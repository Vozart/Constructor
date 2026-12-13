using SkiaSharp;

namespace Converter;

public sealed class CylinderTaskIllustrationHelper : ImageHelper
{
    private const float EllipseCompression = 0.24f;
    private const float HandleWidthToRadius = 0.7f;

    private CylinderTaskIllustrationHelper()
    {
        _strokePaint.StrokeWidth = 1.6f;
        _dashPaint.StrokeWidth = 1.2f;
    }

    public static void Draw(SKCanvas canvas, SKRect area, string taskId)
    {
        using var diagram = new CylinderTaskIllustrationHelper();
        diagram.DrawTask(canvas, area, taskId);
    }

    private void DrawTask(SKCanvas canvas, SKRect area, string taskId)
    {
        switch (taskId)
        {
            case "3.5.1" or "3.5.2":
                DrawCylinders(canvas, area, [new(1, 2.8f)], showDimensions: true);
                break;
            case "3.5.3" or "3.5.4":
                DrawCylinders(canvas, area, [new(1, 2.8f, WaterDepth: 1.72f, PreviousWaterDepth: 1.05f)]);
                break;
            case "3.5.5" or "3.5.6":
                const float narrowRadius = 0.85f;
                const float wideRadius = 1.25f;
                const float narrowDepth = 1.65f;
                float radiusRatio = narrowRadius / wideRadius;
                float wideDepth = narrowDepth * radiusRatio * radiusRatio;
                var narrow = new Cylinder(narrowRadius, 2.7f, WaterDepth: narrowDepth);
                var wide = new Cylinder(wideRadius, 1.8f, WaterDepth: wideDepth);
                DrawCylinders(canvas, area, taskId == "3.5.5" ? [narrow, wide] : [wide, narrow]);
                break;
            case "3.5.7":
                DrawCylinders(canvas, area, [new(0.85f, 2.8f), new(1.25f, 1.6f)]);
                break;
            case "3.5.8":
                DrawCylinders(canvas, area, [new(0.8f, 3f, HasHandle: true), new(1.3f, 1.5f, HasHandle: true)]);
                break;
            case "3.7.4":
                DrawCylinders(canvas, area, [new(1, 2.4f)], showInscribedPrism: true);
                break;
            default:
                throw new ArgumentException("Нет схемы цилиндра для этой задачи.", nameof(taskId));
        }
    }

    private void DrawCylinders(SKCanvas canvas, SKRect area, Cylinder[] cylinders, bool showDimensions = false,
        bool showInscribedPrism = false)
    {
        const float gap = 0.5f;
        float width = cylinders.Sum(shape => 2 * shape.Radius + shape.HandleWidth) + gap * (cylinders.Length - 1);
        float aboveBase = cylinders.Max(shape => shape.Height + shape.Radius * EllipseCompression);
        float belowBase = cylinders.Max(shape => shape.Radius * EllipseCompression);
        float scale = MathF.Min(MathF.Max(1f, area.Width - 2 * LabelPadding) / width,
            MathF.Max(1f, area.Height - 2 * LabelPadding) / (aboveBase + belowBase));
        float left = area.MidX - width * scale / 2;
        float baseY = area.MidY + (aboveBase - belowBase) * scale / 2;

        foreach (var shape in cylinders)
        {
            float radius = shape.Radius * scale;
            var baseCenter = new SKPoint(left + radius, baseY);
            DrawCylinder(canvas, shape, baseCenter, scale, showDimensions, showInscribedPrism);
            left += (2 * shape.Radius + shape.HandleWidth + gap) * scale;
        }
    }

    private void DrawCylinder(SKCanvas canvas, Cylinder shape, SKPoint baseCenter, float scale, bool showDimensions,
        bool showInscribedPrism)
    {
        float radius = shape.Radius * scale;
        float topY = baseCenter.Y - shape.Height * scale;
        var bottom = Rim(baseCenter.X, baseCenter.Y, radius);
        var top = Rim(baseCenter.X, topY, radius);

        if (shape.WaterDepth > 0)
        {
            var level = Rim(baseCenter.X, baseCenter.Y - shape.WaterDepth * scale, radius);
            DrawWater(canvas, bottom, level);
            if (shape.PreviousWaterDepth > 0)
            {
                var previous = Rim(baseCenter.X, baseCenter.Y - shape.PreviousWaterDepth * scale, radius);
                canvas.DrawOval(previous, _dashPaint);
            }
        }

        if (showDimensions)
        {
            canvas.DrawLine(baseCenter.X, topY, baseCenter.X, baseCenter.Y, _dashPaint);
            canvas.DrawLine(bottom.Left, baseCenter.Y, bottom.Right, baseCenter.Y, _dashPaint);
        }

        canvas.DrawArc(bottom, 180, 180, false, _dashPaint);
        canvas.DrawArc(bottom, 0, 180, false, _strokePaint);
        canvas.DrawLine(top.Left, topY, bottom.Left, baseCenter.Y, _strokePaint);
        canvas.DrawLine(top.Right, topY, bottom.Right, baseCenter.Y, _strokePaint);
        canvas.DrawOval(top, _strokePaint);
        if (showInscribedPrism)
            DrawInscribedRightPrism(canvas, top, bottom);
        if (shape.HasHandle)
            DrawHandle(canvas, top.Right, topY, shape.Height * scale, shape.HandleWidth * scale);
    }

    private void DrawInscribedRightPrism(SKCanvas canvas, SKRect top, SKRect bottom)
    {
        // Концы диаметра образуют гипотенузу. Третья вершина на окружности.
        float[] directions = [210, 30, 120];
        SKPoint[] upper = directions.Select(degrees => PointOnRim(top, degrees)).ToArray();
        SKPoint[] lower = directions.Select(degrees => PointOnRim(bottom, degrees)).ToArray();

        for (int i = 0; i < upper.Length; i++)
        {
            int next = (i + 1) % upper.Length;
            canvas.DrawLine(lower[i], lower[next], _black_dashPaint);
            canvas.DrawLine(upper[i], lower[i], upper[i].Y < top.MidY ? _black_dashPaint : _strokePaint);
            canvas.DrawLine(upper[i], upper[next], _strokePaint);
        }

        using var markers = new AnglesMarkersHelper();
        float size = MathF.Min(7, top.Width * 0.07f);
        markers.DrawRightAngleMark(canvas, upper[2], upper[0], upper[1], size);
        markers._strokePaint.PathEffect = _black_dashPaint.PathEffect;
        markers.DrawRightAngleMark(canvas, lower[2], lower[0], lower[1], size);

        static SKPoint PointOnRim(SKRect rim, float degrees)
        {
            float radians = degrees * MathF.PI / 180;
            return new SKPoint(rim.MidX + rim.Width / 2 * MathF.Cos(radians),
                rim.MidY + rim.Height / 2 * MathF.Sin(radians));
        }
    }

    private void DrawWater(SKCanvas canvas, SKRect bottom, SKRect level)
    {
        using var water = _vertexPaint.Clone();
        water.Color = SKColors.LightGray.WithAlpha(110);
        using var volume = new SKPath();
        volume.MoveTo(level.Left, level.MidY);
        volume.ArcTo(level, 180, 180, false);
        volume.LineTo(bottom.Right, bottom.MidY);
        volume.ArcTo(bottom, 0, 180, false);
        volume.Close();
        canvas.DrawPath(volume, water);
        canvas.DrawArc(level, 180, 180, false, _dashPaint);
        canvas.DrawArc(level, 0, 180, false, _strokePaint);
    }

    private void DrawHandle(SKCanvas canvas, float side, float top, float height, float width)
    {
        // Две кривые начинаются и заканчиваются на боковой стенке кружки.
        using var path = new SKPath();
        path.MoveTo(side, top + height * 0.28f);
        path.CubicTo(side + width * 1.32f, top + height * 0.14f,
            side + width * 1.32f, top + height * 0.93f, side, top + height * 0.79f);
        path.MoveTo(side, top + height * 0.38f);
        path.CubicTo(side + width * 0.9f, top + height * 0.31f,
            side + width * 0.9f, top + height * 0.76f, side, top + height * 0.69f);
        canvas.DrawPath(path, _strokePaint);
    }

    private static SKRect Rim(float x, float y, float radius) =>
        new(x - radius, y - radius * EllipseCompression, x + radius, y + radius * EllipseCompression);

    private readonly record struct Cylinder(float Radius, float Height,
        float WaterDepth = 0, float PreviousWaterDepth = 0, bool HasHandle = false)
    {
        public float HandleWidth => HasHandle ? Radius * HandleWidthToRadius : 0;
    }
}
