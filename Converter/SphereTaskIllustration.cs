using SkiaSharp;

namespace Converter;

public static class SphereTaskIllustration
{
    public static void Draw(SKCanvas canvas, SKRect area, string taskId)
    {
        using var sphere = new SphereHelper();
        switch (taskId)
        {
            case "3.6.1":
                float radius = MathF.Max(1f, MathF.Min(area.Width, area.Height) / 2 - ImageHelper.LabelPadding);
                sphere.DrawSphere(canvas, new SKPoint(area.MidX, area.MidY), radius, markCenter: true);
                break;
            case "3.6.2":
                DrawComparison(canvas, area, sphere, [3f, 4f, 5f]);
                break;
            case "3.6.3":
            case "3.6.4":
                DrawComparison(canvas, area, sphere, [5f, 3f]);
                break;
            case "3.8.1":
            case "3.8.2":
            case "3.8.3":
                sphere.DrawInCube(canvas, area);
                break;
            default:
                throw new ArgumentException("Нет схемы шара для этой задачи.", nameof(taskId));
        }
    }

    private static void DrawComparison(SKCanvas canvas, SKRect area, SphereHelper sphere, float[] radii)
    {
        const float gap = 1.4f;
        float width = 2 * radii.Sum() + (radii.Length - 1) * gap;
        float height = 2 * radii.Max();
        float scale = MathF.Min(MathF.Max(1f, area.Width - 2 * ImageHelper.LabelPadding) / width,
            MathF.Max(1f, area.Height - 2 * ImageHelper.LabelPadding) / height);
        float x = area.MidX - width * scale / 2;
        foreach (float radius in radii)
        {
            sphere.DrawSphere(canvas, new SKPoint(x + radius * scale, area.MidY), radius * scale);
            x += (2 * radius + gap) * scale;
        }
    }
}
