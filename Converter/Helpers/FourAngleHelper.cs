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
        #region Методы параллелограмма, трапеции и ромба
        public SKPoint[]? Parallelogram(SKCanvas canvas, float left, float top, float right, float bottom)
        {
            Area area = GetArea(left, top, right, bottom);
            if (!area.IsValid) return null;

            // A - левая нижняя, далее по часовой стрелке
            SKPoint A = new SKPoint(area.Left, area.Bottom);
            SKPoint B = new SKPoint(area.Left + area.W * 0.2f, area.Top);
            SKPoint C = new SKPoint(area.Right, area.Top);
            SKPoint D = new SKPoint(area.Right - area.W * 0.2f, area.Bottom);

            DrawFigure(canvas, A, B, C, D);
            return new[] { A, B, C, D };
        }
        public SKPoint[]? Trapezia(SKCanvas canvas, float left, float top, float right, float bottom)
        {
            Area area = GetArea(left, top, right, bottom);
            if (!area.IsValid) return null;

            // A - левая нижняя, далее по часовой стрелке.
            // Нижнее основание AD, верхнее BC (BC короче).
            SKPoint A = new SKPoint(area.Left, area.Bottom);
            SKPoint B = new SKPoint(area.Left + area.W * 0.25f, area.Top);
            SKPoint C = new SKPoint(area.Right - area.W * 0.25f, area.Top);
            SKPoint D = new SKPoint(area.Right, area.Bottom);

            DrawFigure(canvas, A, B, C, D);
            return new[] { A, B, C, D };
        }
        public SKPoint[]? Rhomb(SKCanvas canvas, float left, float top, float right, float bottom)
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
        #endregion

        #region Методы добавления
        /// <summary>
        /// Рисует отрезок от указанной вершины до середины противоположной стороны.
        /// </summary>
        /// <param name="vertexIndex">Индекс вершины, откуда идет отрезок (0-3).</param>
        /// <param name="sideStartIndex">Индекс начала стороны, чью середину ищем.</param>
        /// <param name="label">Подпись для точки на стороне (например, "F").</param>
        public void Draw_to_midlle_another_side_for_parallelogram(SKCanvas canvas, SKPoint[] quad, int vertexIndex, int sideStartIndex, string label, AnglesMarkersHelper? markers = null)
        {
            if (quad == null || quad.Length < 4) return;

            SKPoint vertex = quad[vertexIndex];
            SKPoint p1 = quad[sideStartIndex];
            SKPoint p2 = quad[(sideStartIndex + 1) % 4];

            // Середина стороны
            SKPoint mid = new SKPoint((p1.X + p2.X) / 2f, (p1.Y + p2.Y) / 2f);

            // Ставим точку
            canvas.DrawCircle(mid, 2.5f, _vertexPaint);
            // Рисуем линию
            canvas.DrawLine(vertex, mid, _strokePaint);
            markers?.DrawSegmentTicks(canvas, p1, mid);
            markers?.DrawSegmentTicks(canvas, mid, p2);

            // Подписываем точку (отодвигаем от центра четырехугольника)
            SKPoint centroid = GetCentroid(quad);
            DrawVertexLabel(canvas, mid, label, centroid);
        }
        /// <summary>
        /// Опускает высоту из указанной вершины на указанную сторону.
        /// </summary>
        public void Draw_two_heights_for_parallelogram(SKCanvas canvas, SKPoint[] quad, int vertexIndex, int sideStartIndex, AnglesMarkersHelper? markers = null)
        {
            if (quad == null || quad.Length < 4) return;
            SKPoint vertex = quad[vertexIndex];
            SKPoint p1 = quad[sideStartIndex];
            SKPoint p2 = quad[(sideStartIndex + 1) % 4];
            // Находим основание перпендикуляра (может лежать на продолжении стороны)
            SKPoint foot = ProjectPointOnLine(vertex, p1, p2);
            // Рисуем пунктирную линию высоты
            canvas.DrawLine(vertex, foot, _dashPaint);
            // Ставим точку в основании высоты
            canvas.DrawCircle(foot, 2.5f, _vertexPaint);
            SKPoint sidePoint = (p1 - foot).Length > (p2 - foot).Length ? p1 : p2;
            markers?.DrawRightAngleMark(canvas, foot, vertex, sidePoint, size: 7);
        }
        /// <summary>
        /// Рисует диагональ и среднюю линию трапеции, а также подписывает точку их пересечения.
        /// </summary>
        /// <param name="diagStartIndex">Индекс вершины, откуда выходит диагональ.</param>
        public void Draw_diagonal_and_midline_for_trapezia(SKCanvas canvas, SKPoint[] trapezoid, int diagStartIndex, string intersectionLabel = "O")
        {
            if (trapezoid == null || trapezoid.Length < 4) return;

            // 1. Рисуем диагональ
            int diagEndIndex = (diagStartIndex + 2) % 4;
            SKPoint diagStart = trapezoid[diagStartIndex];
            SKPoint diagEnd = trapezoid[diagEndIndex];
            canvas.DrawLine(diagStart, diagEnd, _strokePaint);

            // 2. Рисуем среднюю линию (соединяем середины боковых сторон AB и CD).
            SKPoint midAB = new SKPoint((trapezoid[0].X + trapezoid[1].X) / 2f, (trapezoid[0].Y + trapezoid[1].Y) / 2f);
            SKPoint midCD = new SKPoint((trapezoid[2].X + trapezoid[3].X) / 2f, (trapezoid[2].Y + trapezoid[3].Y) / 2f);
            canvas.DrawLine(midAB, midCD, _strokePaint);

            // 3. Ищем точку пересечения и ставим маркер (без текста)
            SKPoint? intersection = GetLinesIntersection(diagStart, diagEnd, midAB, midCD);
            if (intersection.HasValue) canvas.DrawCircle(intersection.Value, 2.5f, _vertexPaint);
        }
        #endregion
    }
}