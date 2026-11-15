using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Converter
{
    public class FourAngleHelper : ImageHelper
    {
        public SKPoint[]? Parallelogram(SKCanvas canvas, float left, float top, float right, float bottom)
{
    Area area = GetArea(left, top, right, bottom);
    if (!area.IsValid) return null;

    // Задаем точки так, чтобы стороны были попарно параллельны
    SKPoint A = new SKPoint(area.Left + area.W * 0.2f, area.Top);
    SKPoint B = new SKPoint(area.Right, area.Top);
    SKPoint C = new SKPoint(area.Right - area.W * 0.2f, area.Bottom);
    SKPoint D = new SKPoint(area.Left, area.Bottom);

    DrawFigure(canvas, A, B, C, D);
    return new[] { A, B, C, D };
}
public SKPoint[]? Trapezoid(SKCanvas canvas, float left, float top, float right, float bottom)
{
    Area area = GetArea(left, top, right, bottom);
    if (!area.IsValid) return null;

    // Верхнее основание короче нижнего
    SKPoint A = new SKPoint(area.Left + area.W * 0.25f, area.Top);
    SKPoint B = new SKPoint(area.Right - area.W * 0.25f, area.Top);
    SKPoint C = new SKPoint(area.Right, area.Bottom);
    SKPoint D = new SKPoint(area.Left, area.Bottom);

    DrawFigure(canvas, A, B, C, D);
    return new[] { A, B, C, D };
}
    public SKPoint[]? Rhombus(SKCanvas canvas, float left, float top, float right, float bottom)
    {
        Area area = GetArea(left, top, right, bottom);
        if (!area.IsValid) return null;

        // Центр ромба
        float cx = (area.Left + area.Right) / 2f;
        float cy = (area.Top + area.Bottom) / 2f;

        // Половины диагоналей (уменьшены, чтобы подписи вершин поместились)
        float halfW = area.W * 0.45f;
        float halfH = area.H * 0.45f;

        // Координаты вершин
        SKPoint A = new SKPoint(cx, cy - halfH); // Верхняя
        SKPoint B = new SKPoint(cx + halfW, cy); // Правая
        SKPoint C = new SKPoint(cx, cy + halfH); // Нижняя
        SKPoint D = new SKPoint(cx - halfW, cy); // Левая

        // Рисуем фигуру и подписываем вершины
        DrawFigure(canvas, A, B, C, D);

        return new[] { A, B, C, D };
    }
    }
}