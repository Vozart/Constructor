using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SkiaSharp;

namespace Converter
{
    public class AnglesMarkersHelper : ImageHelper
    {
        #region Обозначение углов (прямой угол, дуги 1/2/3)

        /// <summary>
        /// Рисует маркер прямого угла (квадратик) в вершине угла
        /// </summary>
        /// <param name="canvas">Канва</param>
        /// <param name="vertex">Вершина прямого угла</param>
        /// <param name="p1">Точка на первой стороне угла</param>
        /// <param name="p2">Точка на второй стороне угла</param>
        /// <param name="size">Размер стороны квадратика (по умолчанию 10)</param>
        public void DrawRightAngleMark(SKCanvas canvas, SKPoint vertex, SKPoint p1, SKPoint p2, float size = 10f)
        {
            // Единичные векторы вдоль сторон угла
            float dx1 = p1.X - vertex.X, dy1 = p1.Y - vertex.Y;
            float len1 = (float)Math.Sqrt(dx1 * dx1 + dy1 * dy1);
            if (len1 < 0.001f) return;
            dx1 /= len1; dy1 /= len1;

            float dx2 = p2.X - vertex.X, dy2 = p2.Y - vertex.Y;
            float len2 = (float)Math.Sqrt(dx2 * dx2 + dy2 * dy2);
            if (len2 < 0.001f) return;
            dx2 /= len2; dy2 /= len2;

            // Точки квадратика
            SKPoint a = new SKPoint(vertex.X + dx1 * size, vertex.Y + dy1 * size);
            SKPoint b = new SKPoint(a.X + dx2 * size, a.Y + dy2 * size);
            SKPoint c = new SKPoint(vertex.X + dx2 * size, vertex.Y + dy2 * size);

            // Рисуем две линии (без замыкания, чтобы не перекрывать стороны угла)
            canvas.DrawLine(a, b, _strokePaint);
            canvas.DrawLine(b, c, _strokePaint);
        }

        /// <summary>
        /// Рисует дугу (или несколько концентрических дуг) для обозначения угла.
        /// </summary>
        /// <param name="canvas">Канва</param>
        /// <param name="vertex">Вершина угла</param>
        /// <param name="p1">Точка на первой стороне угла</param>
        /// <param name="p2">Точка на второй стороне угла</param>
        /// <param name="arcCount">Количество дуг (1, 2 или 3)</param>
        /// <param name="radius">Базовый радиус дуги (по умолчанию 20)</param>
        /// <param name="spacing">Расстояние между дугами при count > 1 (по умолчанию 4).</param>
        public void DrawAngleArc(SKCanvas canvas, SKPoint vertex, SKPoint p1, SKPoint p2, int arcCount = 1, float radius = 20f, float spacing = 4f)
        {
            if (arcCount < 1) arcCount = 1;
            if (arcCount > 3) arcCount = 3;

            using var arcPaint = _strokePaint.Clone();
            arcPaint.StrokeWidth *= 0.65f;

            // Углы направлений от вершины к p1 и p2
            float angle1 = (float)Math.Atan2(p1.Y - vertex.Y, p1.X - vertex.X);
            float angle2 = (float)Math.Atan2(p2.Y - vertex.Y, p2.X - vertex.X);

            // Нормализуем разницу углов в диапазон (-PI, PI]
            float diff = angle2 - angle1;
            while (diff <= -(float)Math.PI) diff += 2f * (float)Math.PI;
            while (diff > (float)Math.PI) diff -= 2f * (float)Math.PI;

            // Определяем направление обхода (по часовой или против)
            bool clockwise = diff < 0;
            float sweep = Math.Abs(diff);

            // Если угол больше PI (тупой), рисуем дугу с "внешней" стороны (противоположной)
            // Здесь рисуем дугу от angle1 к angle2 по кратчайшему пути

            for (int i = 0; i < arcCount; i++)
            {
                float r = radius + i * spacing;

                // Создаём путь для дуги
                using var path = new SKPath();
                // Начальная точка дуги
                float startX = vertex.X + r * (float)Math.Cos(angle1);
                float startY = vertex.Y + r * (float)Math.Sin(angle1);
                path.MoveTo(startX, startY);

                // Добавляем дугу
                // SkiaSharp: AddArc(oval, startAngle, sweepAngle) — углы в градусах
                // Но проще использовать ArcTo с точкой и параметрами.
                // Используем AddArc с прямоугольником, описывающим окружность.
                SKRect oval = new SKRect(vertex.X - r, vertex.Y - r, vertex.X + r, vertex.Y + r);
                float startDeg = angle1 * 180f / (float)Math.PI;
                float sweepDeg = (clockwise ? -1f : 1f) * sweep * 180f / (float)Math.PI;

                // Для корректной отрисовки используем AddArc
                path.Reset();
                path.AddArc(oval, startDeg, sweepDeg);

                canvas.DrawPath(path, arcPaint);
            }
        }

        public void DrawSegmentTicks(SKCanvas canvas, SKPoint start, SKPoint end, int count = 1)
        {
            SKPoint delta = end - start;
            float length = delta.Length;
            if (length < 0.001f || count < 1) return;

            var direction = new SKPoint(delta.X / length, delta.Y / length);
            var normal = new SKPoint(-direction.Y, direction.X);
            var middle = new SKPoint((start.X + end.X) / 2, (start.Y + end.Y) / 2);
            float halfSize = MathF.Min(3.5f, length / 5);
            float spacing = MathF.Min(3.5f, length / (count + 1));

            for (int i = 0; i < count; i++)
            {
                float offset = (i - (count - 1) / 2f) * spacing;
                var center = new SKPoint(middle.X + direction.X * offset, middle.Y + direction.Y * offset);
                canvas.DrawLine(center.X - normal.X * halfSize, center.Y - normal.Y * halfSize,
                    center.X + normal.X * halfSize, center.Y + normal.Y * halfSize, _strokePaint);
            }
        }

        #endregion
    }
}
