using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Converter
{
    public class CircleHelper: ImageHelper
    {
        /// <summary>
/// Рисует окружность и точку центра.
/// </summary>
public void DrawCircle(SKCanvas canvas, float left, float top, float right, float bottom, out SKPoint center, out float radius)
{
    Area area = GetArea(left, top, right, bottom);
    if (!area.IsValid) { center = new SKPoint(); radius = 0; return; }
    radius = Math.Min(area.W, area.H) / 2f;
    center = new SKPoint((area.Left + area.Right) / 2f, (area.Top + area.Bottom) / 2f);
    canvas.DrawCircle(center, radius, _strokePaint);
    canvas.DrawCircle(center, 2.5f, _vertexPaint);
    DrawVertexLabel(canvas, center, "O", new SKPoint(center.X - 1, center.Y + 1));
}
/// <summary>
/// Рисует точку на окружности и подписывает её.
/// </summary>
public SKPoint DrawPointOnCircle(SKCanvas canvas, SKPoint center, float radius, float ugol, string label)
{
    SKPoint pt = GetPointOnCircle(center, radius, ugol);
    canvas.DrawCircle(pt, 2.5f, _vertexPaint);
    // Подпись отодвигается наружу от центра
    float dx = pt.X - center.X;
    float dy = pt.Y - center.Y;
    float len = (float)Math.Sqrt(dx * dx + dy * dy);
    if (len > 0.001f) { dx = (dx / len) * 15f; dy = (dy / len) * 15f; }
    DrawVertexLabel(canvas, new SKPoint(pt.X + dx, pt.Y + dy), label, center);
    return pt;
}
/// <summary>
/// Рисует хорду и дугу между точками.
/// </summary>
public void DrawChordAndArc(SKCanvas canvas, SKPoint center, float radius, float ugol_start, float ugol_end, string label1, string label2)
{
    SKPoint p1 = DrawPointOnCircle(canvas, center, radius, ugol_start, label1);
    SKPoint p2 = DrawPointOnCircle(canvas, center, radius, ugol_end, label2);
    // Рисуем хорду
    canvas.DrawLine(p1, p2, _strokePaint);
    // Рисуем дугу (для наглядности угла)
    using (var path = new SKPath())
    {
        // Skia нарисует дугу по часовой стрелке от ugol_start до d
        float d = ugol_end - ugol_start;
        path.AddArc(new SKRect(center.X - radius, center.Y - radius, center.X + radius, center.Y + radius), -ugol_end, d);
        canvas.DrawPath(path, _dashPaint);
    }
}
/// <summary>
/// Рисует центральный угол.
/// </summary>
public void DrawCentralnyUgol(SKCanvas canvas, SKPoint center, float radius, float ugol_start, float ugol_end, string label1, string label2)
{
    SKPoint p1 = DrawPointOnCircle(canvas, center, radius, ugol_start, label1);
    SKPoint p2 = DrawPointOnCircle(canvas, center, radius, ugol_end, label2);
    canvas.DrawLine(center, p1, _strokePaint);
    canvas.DrawLine(center, p2, _strokePaint);
}
/// <summary>
/// Рисует вписанный угол.
/// </summary>
/// <param name="canvas"></param>
/// <param name="center"></param>
/// <param name="radius"></param>
/// <param name="vertexAngle">Угол, на котором находится вершина вписанного угла.</param>
/// <param name="targetAngle1">Первое пересечение угла с окружностью.</param>
/// <param name="targetAngle2">Второе пересечение угла с окружностью.</param>
/// <param name="vertexLabel"></param>
/// <param name="label1"></param>
/// <param name="label2"></param>
public void DrawVpisannyUgol(SKCanvas canvas, SKPoint center, float radius, float vertexAngle, 
    float targetAngle1, float targetAngle2, string vertexLabel, string label1, string label2)
{
    SKPoint vertex = DrawPointOnCircle(canvas, center, radius, vertexAngle, vertexLabel);
    SKPoint p1 = DrawPointOnCircle(canvas, center, radius, targetAngle1, label1);
    SKPoint p2 = DrawPointOnCircle(canvas, center, radius, targetAngle2, label2);
    canvas.DrawLine(vertex, p1, _strokePaint);
    canvas.DrawLine(vertex, p2, _strokePaint);
}
/// <summary>
/// Вспомогательный метод: точка на окружности по углу в градусах.
/// 0 градусов — это правая точка (на 3 часа), отсчет против часовой стрелки.
/// </summary>
/// <param name="center"></param>
/// <param name="radius"></param>
/// <param name="ugol"></param>
/// <returns>Возвращает точку с координатами, соответствующими углу.</returns>
public SKPoint GetPointOnCircle(SKPoint center, float radius, float ugol)
{
    float ugol_rad = ugol * (float)Math.PI / 180f;
    float x = center.X + radius * (float)Math.Cos(ugol_rad);
    float y = center.Y - radius * (float)Math.Sin(ugol_rad); // минус тут потому что ось у в Skia направлена вниз
    return new SKPoint(x, y);
}
    }
}
