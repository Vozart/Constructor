using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Converter

{
    public class TriangleHelper : ImageHelper
{
    private const float LabelPadding = 16f;

    #region Методы равностороннено, прямоугольного, отсроугольного, тупоугольного треугольников.
    /// <summary>
    /// Рвносторонний треугольник.
    /// </summary>
    public SKPoint[]? Ravnostoronny(SKCanvas canvas, float left, float top, float right, float bottom)
    {
        GetArea(left, top, right, bottom, out float areaLeft, out float areaTop, out float areaRight, out float areaBottom);

        float W = areaRight - areaLeft;
        float H = areaBottom - areaTop;
        if (W <= 0 || H <= 0) return null;

        float sqrt3 = (float)Math.Sqrt(3.0);
        float s = Math.Min(W, H * 2f / sqrt3);
        float h = s * sqrt3 / 2f;
        float cx = (areaLeft + areaRight) / 2f;

        SKPoint A = new SKPoint(cx, areaTop);
        SKPoint B = new SKPoint(cx + s / 2f, areaTop + h);
        SKPoint C = new SKPoint(cx - s / 2f, areaTop + h);

        DrawFigure(canvas, A, B, C);
        return new[] { A, B, C };
    }
    /// <summary>
    /// Прямоугольный треугольник с прямым углом в вершине B (снизу справа),
    /// гипотенуза AC слева — идёт от верхнего угла A к нижнему левому C.
    /// </summary>
    public SKPoint[]? Pryamougolny(SKCanvas canvas, float left, float top, float right, float bottom)
    {
        GetArea(left, top, right, bottom, out float areaLeft, out float areaTop, out float areaRight, out float areaBottom);

        float W = areaRight - areaLeft;
        float H = areaBottom - areaTop;
        if (W <= 0 || H <= 0) return null;

        SKPoint A = new SKPoint(areaLeft, areaTop);
        SKPoint B = new SKPoint(areaRight, areaBottom);
        SKPoint C = new SKPoint(areaLeft, areaBottom);

        DrawFigure(canvas, A, B, C);
        return new[] { A, B, C };
    }
    /// <summary>
    /// Остроугольный треугольник. Разносторонний.
    /// Вершины: A сверху по центру, B справа снизу, C слева снизу,
    /// но сдвинуты так, чтобы треугольник выглядел остроугольным.
    /// </summary>
    public SKPoint[]? Ostrougolny(SKCanvas canvas, float left, float top, float right, float bottom)
    {
        GetArea(left, top, right, bottom, out float areaLeft, out float areaTop, out float areaRight, out float areaBottom);

        float W = areaRight - areaLeft;
        float H = areaBottom - areaTop;
        if (W <= 0 || H <= 0) return null;

        SKPoint A = new SKPoint(areaLeft + W * 0.30f, areaTop);
        SKPoint B = new SKPoint(areaLeft + W * 0.90f, areaBottom);
        SKPoint C = new SKPoint(areaLeft + W * 0.05f, areaBottom);

        DrawFigure(canvas, A, B, C);
        return new[] { A, B, C };
    }
    /// <summary>
    /// Тупоугольный треугольник. Разносторонний.
    /// Вершина A смещена далеко вправо, угол при ней острый,
    /// угол при B (справа снизу) — тупой.
    /// </summary>
    public SKPoint[]? Tupougolny(SKCanvas canvas, float left, float top, float right, float bottom)
    {
        GetArea(left, top, right, bottom, out float areaLeft, out float areaTop, out float areaRight, out float areaBottom);

        float W = areaRight - areaLeft;
        float H = areaBottom - areaTop;
        if (W <= 0 || H <= 0) return null;

        SKPoint A = new SKPoint(areaRight, areaTop);
        SKPoint B = new SKPoint(areaLeft + W * 0.70f, areaBottom);
        SKPoint C = new SKPoint(areaLeft, areaBottom);

        DrawFigure(canvas, A, B, C);
        return new[] { A, B, C };
    }
    /// <summary>
/// Равнобедренный треугольник (AC = BC) с внешним углом при основании (при вершине B).
/// Рисует треугольник, продолжает сторону AB за точку B и подписывает внешний угол.
/// </summary>
public void RavnobedrennyWithExternalAngle(SKCanvas canvas, float left, float top, float right, float bottom)
{
    GetArea(left, top, right, bottom, out float areaLeft, out float areaTop, out float areaRight, out float areaBottom);

    float W = areaRight - areaLeft;
    float H = areaBottom - areaTop;
    if (W <= 0 || H <= 0) return;
    float cx = (areaLeft + areaRight) / 2f;

    SKPoint C = new SKPoint(cx, areaTop);
    float halfBase = W * 0.35f;
    SKPoint A = new SKPoint(cx - halfBase, areaBottom);
    SKPoint B = new SKPoint(cx + halfBase, areaBottom);

    DrawFigure(canvas, A, B, C);

    float dx = B.X - A.X;
    float dy = B.Y - A.Y;
    float extensionLength = (float)Math.Sqrt(dx * dx + dy * dy) * 0.3f;

    // Нормализуем вектор и откладываем длину
    float len = (float)Math.Sqrt(dx * dx + dy * dy);
    if (len > 0)
    {
        dx = (dx / len) * extensionLength;
        dy = (dy / len) * extensionLength;
    }

    SKPoint D = new SKPoint(B.X + dx, B.Y + dy);
    canvas.DrawLine(B, D, _strokePaint);
    SKPoint centroid = GetCentroid(A, B, C);
    DrawLabelNearPoint(canvas, D, "D", centroid.X, centroid.Y);
}
    #endregion

    /// <summary>Полезная область с учётом отступа под подписи.</summary>
    private void GetArea(float left, float top, float right, float bottom, out float areaLeft, out float areaTop, out float areaRight, out float areaBottom)
    {
        areaLeft = left + LabelPadding;
        areaTop = top + LabelPadding;
        areaRight = right - LabelPadding;
        areaBottom = bottom - LabelPadding;
    }

    #region Методы высоты, медианы и биссектрисы.
    /// <summary>
    /// Высота из вершины triangle[0] к противолежащей стороне (triangle[1], triangle[2]). label — подпись основания (например, "H").
    /// </summary>
    public void DrawHeight(SKCanvas canvas, SKPoint[] triangle, string label)
    {
        if (triangle == null || triangle.Length < 3) return;

        SKPoint A = triangle[0];
        SKPoint B = triangle[1];
        SKPoint C = triangle[2];

        SKPoint foot = ProjectPointOnLine(A, B, C);
        DrawAuxiliaryLine(canvas, A, foot, label);
    }
    /// <summary>
    /// Медиана из вершины triangle[0] к противолежащей стороне (triangle[1], triangle[2]). label — подпись основания (например, "L").
    /// </summary>
    public void DrawMedian(SKCanvas canvas, SKPoint[] triangle, string label)
    {
        SKPoint A = triangle[0];
        SKPoint B = triangle[1];
        SKPoint C = triangle[2];
        // Середина BC
        SKPoint mid = new SKPoint((B.X + C.X) / 2f, (B.Y + C.Y) / 2f);
        DrawAuxiliaryLine(canvas, A, mid, label);
    }
    /// <summary>
    /// Биссектриса из вершины triangle[0] к противолежащей стороне (triangle[1], triangle[2]). label — подпись основания (например, "L").
    /// </summary>
    public void DrawBisector(SKCanvas canvas, SKPoint[] triangle, string label)
    {
        if (triangle == null || triangle.Length < 3) return;

        SKPoint A = triangle[0];
        SKPoint B = triangle[1];
        SKPoint C = triangle[2];

        SKPoint foot = BisectorIntersection(A, B, C);
        DrawAuxiliaryLine(canvas, A, foot, label);
    }
    /// <summary>
    /// Точка пересечения биссектрисы угла при вершине vertex с противолежащей стороной (a, b).
    /// Использует теорему о биссектрисе: делит сторону в отношении длин прилежащих сторон.
    /// </summary>
    public SKPoint BisectorIntersection(SKPoint vertex, SKPoint a, SKPoint b)
    {
        // Векторы от вершины к концам противолежащей стороны
        float ax = a.X - vertex.X, ay = a.Y - vertex.Y;
        float bx = b.X - vertex.X, by = b.Y - vertex.Y;

        // Длины прилежащих сторон
        float la = (float)Math.Sqrt(ax * ax + ay * ay);
        float lb = (float)Math.Sqrt(bx * bx + by * by);

        // Защита от вырожденного случая
        if (la < 0.001f || lb < 0.001f) return a;

        // По теореме о биссектрисе: точка делит сторону в отношении la : lb
        // Значит, параметр t на отрезке (a, b) равен la / (la + lb)
        float t = la / (la + lb);

        return new SKPoint(a.X + (b.X - a.X) * t, a.Y + (b.Y - a.Y) * t);
    }
    #endregion
}
}
