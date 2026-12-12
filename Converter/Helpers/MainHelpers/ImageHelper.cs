using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SkiaSharp;

namespace Converter
{
    public class ImageHelper : IDisposable
    {
        public readonly SKFont _font;
        public readonly SKPaint _strokePaint;
        public readonly SKPaint _textPaint;
        public readonly SKPaint _dashPaint;    // пунктир для вспомогательных линий
        public readonly SKPaint _black_dashPaint;
        public readonly SKPaint _vertexPaint;  // заливка для маркеров оснований

        #region Границы области
        public const float LabelPadding = 16f;
        // Структура для хранения вычисленных границ области
        public struct Area
        {
            public float Left, Top, Right, Bottom;
            public float W => Right - Left;
            public float H => Bottom - Top;
            public bool IsValid => W > 0 && H > 0;
        }
        /// <summary>Полезная область с учётом отступа под подписи.</summary>
        public Area GetArea(float left, float top, float right, float bottom)
        {
            return new Area
            {
                Left = left + LabelPadding,
                Top = top + LabelPadding,
                Right = right - LabelPadding,
                Bottom = bottom - LabelPadding
            };
        }
        #endregion

        public ImageHelper()
        {
            _font = new SKFont
            {
                Size = 14,
                Typeface = SKTypeface.FromFamilyName("Times New Roman")
            };
            _strokePaint = new SKPaint
            {
                Color = SKColors.Black,
                StrokeWidth = 2,
                IsAntialias = true,
                Style = SKPaintStyle.Stroke
            };
            _textPaint = new SKPaint
            {
                Color = SKColors.Black,
                IsAntialias = true
            };
            // Пунктирная кисть для высот, биссектрис и прочих вспомогательных линий
            _dashPaint = new SKPaint
            {
                Color = SKColors.Gray,
                StrokeWidth = 1.5f,
                IsAntialias = true,
                Style = SKPaintStyle.Stroke,
                PathEffect = SKPathEffect.CreateDash(new float[] { 6, 4 }, 0)
            };
            // Чёрная пунктирная кисть для высот, биссектрис и прочих вспомогательных линий
            _black_dashPaint = new SKPaint
            {
                Color = SKColors.Black,
                StrokeWidth = 1.5f,
                IsAntialias = true,
                Style = SKPaintStyle.Stroke,
                PathEffect = SKPathEffect.CreateDash(new float[] { 6, 4 }, 0)
            };
            // Кисть для маленьких залитых маркеров (точки оснований)
            _vertexPaint = new SKPaint
            {
                Color = SKColors.Black,
                IsAntialias = true,
                Style = SKPaintStyle.Fill
            };
        }       
        /// <summary>
        /// Подписывает вершины буквами A, B, C, D, ... по порядку.
        /// Буквы отодвигаются от центроида наружу.
        /// </summary>
        public void DrawVertexLabels(SKCanvas canvas, params SKPoint[] points)
        {
            if (points == null || points.Length == 0) return;

            SKPoint centroid = GetCentroid(points);

            for (int i = 0; i < points.Length; i++)
            {
                string label = ((char)('A' + i)).ToString();
                DrawVertexLabel(canvas, points[i], label, centroid);
            }
        }
        /// <summary>Центроид — среднее арифметическое вершин.</summary>
        public SKPoint GetCentroid(params SKPoint[] points)
        {
            if (points == null || points.Length == 0)
                return new SKPoint(0, 0);

            float sumX = 0, sumY = 0;
            foreach (var p in points)
            {
                sumX += p.X;
                sumY += p.Y;
            }
            return new SKPoint(sumX / points.Length, sumY / points.Length);
        }
        /// <summary>Рисует замкнутый многоугольник по вершинам.</summary>
        public void DrawPolygon(SKCanvas canvas, params SKPoint[] points)
        {
            if (points == null || points.Length < 2) return;

            for (int i = 0; i < points.Length; i++)
            {
                SKPoint a = points[i];
                SKPoint b = points[(i + 1) % points.Length];
                canvas.DrawLine(a, b, _strokePaint);
            }
        }
        /// <summary>Рисует одну подпись рядом с вершиной.</summary>
        public void DrawVertexLabel(SKCanvas canvas, SKPoint vertex, string label, SKPoint centroid)
        {
            float dx = vertex.X - centroid.X;
            float dy = vertex.Y - centroid.Y;
            float len = (float)Math.Sqrt(dx * dx + dy * dy);
            if (len < 0.001f) return;

            dx /= len;
            dy /= len;
            const float offset = 12f;

            // Сохраняем старые настройки (на случай если они где-то ещё нужны)
            var oldTypeface = _textPaint.Typeface;
            var oldSize = _textPaint.TextSize;
            // Передаём параметры шрифта в кисть
            _textPaint.Typeface = _font.Typeface;
            _textPaint.TextSize = _font.Size;
            // Измеряем через SKPaint (эта перегрузка точно работает в 2.88)
            float textWidth = _textPaint.MeasureText(label);
            // Возвращаем как было (или не возвращаем, если кисть используется только для текста)
            _textPaint.Typeface = oldTypeface;
            _textPaint.TextSize = oldSize;
            // Иначе не работает

            SKFontMetrics m = _font.Metrics;
            float textHeight = m.Descent - m.Ascent;

            float tx = vertex.X + dx * offset - textWidth / 2f;
            float ty = vertex.Y + dy * offset + textHeight / 4f;

            canvas.DrawText(label, tx, ty, _font, _textPaint);
        }
        /// <summary>
        /// Рисует многоугольник по вершинам и подписывает их A, B, C, ...
        /// </summary>
        public void DrawFigure(SKCanvas canvas, params SKPoint[] points)
        {
            if (points == null || points.Length < 2) return;

            DrawPolygon(canvas, points);
            DrawVertexLabels(canvas, points);
        }

        #region Вспомогательные методы отрисовки биссектрисы и высоты.
        /// <summary>
        /// Рисует отрезок от вершины до точки на противолежащей стороне и подписывает основание буквой.
        /// </summary>
        public void DrawAuxiliaryLine(SKCanvas canvas, SKPoint vertex, SKPoint foot, string label)
        {
            // Сам отрезок — пунктиром
            canvas.DrawLine(vertex, foot, _dashPaint);
            // Точка на стороне — маленький маркер
            canvas.DrawCircle(foot, 2.5f, _vertexPaint);
            // Подпись рядом с основанием
            DrawLabelNearPoint(canvas, foot, label, referenceX: vertex.X, referenceY: vertex.Y);
        }
        /// <summary>
        /// Рисует подпись рядом с точкой, отодвигая её от опорной точки (обычно — от противоположной вершины, чтобы буква не легла на линию).
        /// </summary>
        public void DrawLabelNearPoint(SKCanvas canvas, SKPoint point, string label, float referenceX, float referenceY)
        {
            float dx = point.X - referenceX;
            float dy = point.Y - referenceY;
            float len = (float)Math.Sqrt(dx * dx + dy * dy);
            if (len < 0.001f) return;

            dx /= len;
            dy /= len;
            const float offset = 12f;

            // Сохраняем старые настройки (на случай если они где-то ещё нужны)
            var oldTypeface = _textPaint.Typeface;
            var oldSize = _textPaint.TextSize;
            // Передаём параметры шрифта в кисть
            _textPaint.Typeface = _font.Typeface;
            _textPaint.TextSize = _font.Size;
            // Измеряем через SKPaint (эта перегрузка точно работает в 2.88)
            float textWidth = _textPaint.MeasureText(label);
            // Возвращаем как было (или не возвращаем, если кисть используется только для текста)
            _textPaint.Typeface = oldTypeface;
            _textPaint.TextSize = oldSize;
            // Иначе не работает

            SKFontMetrics m = _font.Metrics;
            float textHeight = m.Descent - m.Ascent;

            float tx = point.X + dx * offset - textWidth / 2f;
            float ty = point.Y + dy * offset + textHeight / 4f;

            canvas.DrawText(label, tx, ty, _font, _textPaint);
        }
        /// <summary>Проекция точки p на прямую (a, b).</summary>
        public SKPoint ProjectPointOnLine(SKPoint p, SKPoint a, SKPoint b)
        {
            float abx = b.X - a.X;
            float aby = b.Y - a.Y;
            float len2 = abx * abx + aby * aby;
            if (len2 < 0.001f) return a;

            float t = ((p.X - a.X) * abx + (p.Y - a.Y) * aby) / len2;
            return new SKPoint(a.X + t * abx, a.Y + t * aby);
        }
        #endregion
        #region Вспомогательные методы точки пересечения прямых внутри фигуры.
        /// <summary>
        /// Находит точку пересечения двух прямых, заданных отрезками.
        /// Рассчитан на то, что пересечение гарантированно лежит внутри фигуры.
        /// </summary>
        public SKPoint? GetLinesIntersection(SKPoint p1, SKPoint p2, SKPoint p3, SKPoint p4)
        {
            float x1 = p1.X, y1 = p1.Y;
            float x2 = p2.X, y2 = p2.Y;
            float x3 = p3.X, y3 = p3.Y;
            float x4 = p4.X, y4 = p4.Y;
            // Знаменатель (определитель системы)
            float denom = (y4 - y3) * (x2 - x1) - (x4 - x3) * (y2 - y1);
            // Если знаменатель близок к нулю, прямые параллельны
            if (Math.Abs(denom) < 0.0001f) return null;
            // Находим параметр t для первой прямой (от p1 к p2)
            float t = ((x4 - x3) * (y1 - y3) - (y4 - y3) * (x1 - x3)) / denom;
            // Вычисляем координаты точки пересечения
            float x = x1 + t * (x2 - x1);
            float y = y1 + t * (y2 - y1);
            return new SKPoint(x, y);
        }
        /// <summary>
        /// Рисует маркер в точке пересечения и подписывает её.
        /// </summary>
        public void DrawIntersectionPoint(SKCanvas canvas, SKPoint point, string label, float offsetX = 8f, float offsetY = -8f)
        {
            // 1. Рисуем маркер
            canvas.DrawCircle(point, 2.5f, _vertexPaint);
            // 2. Рисуем подпись
            float tx = point.X + offsetX;
            float ty = point.Y + offsetY;
            canvas.DrawText(label, tx, ty, _font, _textPaint);
        }
        #endregion
        public void Dispose()
        {
            _font?.Dispose();
            _strokePaint?.Dispose();
            _textPaint?.Dispose();
            _dashPaint?.Dispose();
            _vertexPaint?.Dispose();
        }
    } 
}
