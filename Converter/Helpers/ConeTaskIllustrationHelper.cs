using SkiaSharp;

namespace Converter;

public sealed class ConeTaskIllustrationHelper : ImageHelper
{
    private const float HeightToRadius = 1.65f;
    private const float EllipseCompression = 0.24f;

    private ConeTaskIllustrationHelper()
    {
        _strokePaint.StrokeWidth = 1.6f;
        _dashPaint.StrokeWidth = 1.2f;
    }

    public static void Draw(SKCanvas canvas, SKRect area, string taskId)
    {
        using var illustration = new ConeTaskIllustrationHelper();
        illustration.DrawTask(canvas, area, taskId);
    }

    private void DrawTask(SKCanvas canvas, SKRect area, string taskId)
    {
        float radius = MathF.Max(1f, MathF.Min((area.Width - 2 * LabelPadding) / 2,
            (area.Height - 2 * LabelPadding) / (HeightToRadius + EllipseCompression)));
        float height = radius * HeightToRadius;
        float direction = taskId == "3.4.10" ? -1f : 1f;
        var baseCenter = new SKPoint(area.MidX,
            area.MidY + direction * (height - radius * EllipseCompression) / 2);
        var apex = new SKPoint(baseCenter.X, baseCenter.Y - direction * height);
        float tangentAngle = MathF.Asin(radius * EllipseCompression / (apex.Y - baseCenter.Y));
        var rim = new Rim(baseCenter, radius, tangentAngle);

        using var emphasis = _strokePaint.Clone();
        emphasis.StrokeWidth = 2.6f;
        using var hiddenEmphasis = _dashPaint.Clone();
        hiddenEmphasis.StrokeWidth = 1.8f;

        Rim Section(float fraction) => new(
            new SKPoint(apex.X, apex.Y + (baseCenter.Y - apex.Y) * fraction),
            radius * fraction, tangentAngle);

        if (taskId == "3.4.10")
        {
            DrawVessel(canvas, apex, rim, Section(0.55f));
            return;
        }

        bool emphasizeBase = taskId == "3.4.11";
        DrawRim(canvas, rim, emphasizeBase ? emphasis : _strokePaint, emphasizeBase ? hiddenEmphasis : _dashPaint);
        canvas.DrawLine(apex, rim.Left, _strokePaint);
        canvas.DrawLine(apex, rim.Right, _strokePaint);

        switch (taskId)
        {
            case "3.4.1" or "3.4.2" or "3.4.3":
                canvas.DrawLine(apex, baseCenter, _dashPaint);
                canvas.DrawLine(rim.At(MathF.PI), rim.At(0), _dashPaint);
                using (var marker = new AnglesMarkersHelper())
                {
                    marker._strokePaint.Color = _dashPaint.Color;
                    marker._strokePaint.StrokeWidth = _dashPaint.StrokeWidth;
                    marker.DrawRightAngleMark(canvas, baseCenter, apex, rim.At(0), MathF.Min(7f, radius * 0.24f));
                }
                break;
            case "3.4.4" or "3.4.5" or "3.4.6":
                DrawAxialSection(canvas, apex, rim, emphasis, hiddenEmphasis);
                break;
            case "3.4.7":
                DrawRim(canvas, Section(0.57f), emphasis, hiddenEmphasis);
                canvas.DrawLine(apex, baseCenter, _dashPaint);
                break;
            case "3.4.8":
                canvas.DrawLine(baseCenter, rim.At(0), hiddenEmphasis);
                break;
            case "3.4.9":
                canvas.DrawLine(apex, baseCenter, hiddenEmphasis);
                break;
            case "3.4.11":
                var upperRim = Section(0.42f);
                DrawRim(canvas, upperRim, emphasis, hiddenEmphasis);
                canvas.DrawLine(upperRim.Left, rim.Left, emphasis);
                canvas.DrawLine(upperRim.Right, rim.Right, emphasis);
                break;
            case "3.4.12":
                var lowerRim = Section(0.58f);
                DrawRim(canvas, lowerRim, emphasis, hiddenEmphasis);
                canvas.DrawLine(apex, lowerRim.Left, emphasis);
                canvas.DrawLine(apex, lowerRim.Right, emphasis);
                break;
            default:
                throw new ArgumentException("Нет схемы конуса для этой задачи.", nameof(taskId));
        }
    }

    private void DrawAxialSection(SKCanvas canvas, SKPoint apex, Rim rim, SKPaint visible, SKPaint hidden)
    {
        // Два конца одного диаметра задают наклонную на чертеже плоскость осевого сечения.
        const float diameterAngle = MathF.PI / 4;
        var front = rim.At(diameterAngle);
        var back = rim.At(diameterAngle + MathF.PI);
        canvas.DrawLine(apex, back, hidden);
        canvas.DrawLine(back, front, hidden);
        canvas.DrawLine(apex, rim.Center, _dashPaint);
        canvas.DrawLine(apex, front, visible);
    }

    private void DrawVessel(SKCanvas canvas, SKPoint apex, Rim opening, Rim level)
    {
        using var water = _vertexPaint.Clone();
        water.Color = SKColors.LightGray.WithAlpha(110);
        using var volume = new SKPath();
        volume.MoveTo(apex);
        volume.LineTo(level.Left);
        volume.ArcTo(level.Bounds, 180 - level.StartAngle, 180 + 2 * level.StartAngle, false);
        volume.Close();
        canvas.DrawPath(volume, water);

        DrawRim(canvas, level, _strokePaint, _dashPaint);
        canvas.DrawLine(apex, opening.Left, _strokePaint);
        canvas.DrawLine(apex, opening.Right, _strokePaint);
        canvas.DrawOval(opening.Bounds, _strokePaint);
    }

    private static void DrawRim(SKCanvas canvas, Rim rim, SKPaint front, SKPaint back)
    {
        canvas.DrawArc(rim.Bounds, 180 - rim.StartAngle, 180 + 2 * rim.StartAngle, false, back);
        canvas.DrawArc(rim.Bounds, rim.StartAngle, 180 - 2 * rim.StartAngle, false, front);
    }

    private readonly record struct Rim(SKPoint Center, float Radius, float TangentAngle)
    {
        public float StartAngle => TangentAngle * 180 / MathF.PI;
        public SKRect Bounds => new(Center.X - Radius, Center.Y - Radius * EllipseCompression,
            Center.X + Radius, Center.Y + Radius * EllipseCompression);
        public SKPoint Right => At(TangentAngle);
        public SKPoint Left => At(MathF.PI - TangentAngle);

        public SKPoint At(float angle) => new(
            Center.X + Radius * MathF.Cos(angle),
            Center.Y + Radius * EllipseCompression * MathF.Sin(angle));
    }
}
