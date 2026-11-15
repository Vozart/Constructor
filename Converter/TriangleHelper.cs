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

        // Структура для хранения вычисленных границ области
        private struct Area
        {
            public float Left, Top, Right, Bottom;
            public float W => Right - Left;
            public float H => Bottom - Top;
            public bool IsValid => W > 0 && H > 0;
        }

        #region Методы равностороннего, прямоугольного, остроугольного, тупоугольного треугольников.        
        /// <summary>
        /// Равносторонний треугольник.
        /// </summary>
        public SKPoint[]? Ravnostoronny(SKCanvas canvas, float left, float top, float right, float bottom)
        {
            Area area = GetArea(left, top, right, bottom);
            if (!area.IsValid) return null;

            float sqrt3 = (float)Math.Sqrt(3.0);
            float s = Math.Min(area.W, area.H * 2f / sqrt3);
            float h = s * sqrt3 / 2f;
            float cx = (area.Left + area.Right) / 2f;

            SKPoint A = new SKPoint(cx, area.Top);
            SKPoint B = new SKPoint(cx + s / 2f, area.Top + h);
            SKPoint C = new SKPoint(cx - s / 2f, area.Top + h);

            DrawFigure(canvas, A, B, C);
            return new[] { A, B, C };
        }
        /// <summary>
        /// Прямоугольный треугольник с прямым углом в вершине B (снизу справа), гипотенуза AC слева — идёт от верхнего угла A к нижнему левому C.
        /// </summary>
        public SKPoint[]? Pryamougolny(SKCanvas canvas, float left, float top, float right, float bottom)
        {
            Area area = GetArea(left, top, right, bottom);
            if (!area.IsValid) return null;

            SKPoint A = new SKPoint(area.Left, area.Top);
            SKPoint B = new SKPoint(area.Right, area.Bottom);
            SKPoint C = new SKPoint(area.Left, area.Bottom);

            DrawFigure(canvas, A, B, C);
            return new[] { A, B, C };
        }
        /// <summary>
        /// Остроугольный треугольник. Разносторонний.
        /// Вершины: A сверху по центру, B справа снизу, C слева снизу, но сдвинуты так, чтобы треугольник выглядел остроугольным.
        /// </summary>
        public SKPoint[]? Ostrougolny(SKCanvas canvas, float left, float top, float right, float bottom)
        {
            Area area = GetArea(left, top, right, bottom);
            if (!area.IsValid) return null;

            SKPoint A = new SKPoint(area.Left + area.W * 0.30f, area.Top);
            SKPoint B = new SKPoint(area.Left + area.W * 0.90f, area.Bottom);
            SKPoint C = new SKPoint(area.Left + area.W * 0.05f, area.Bottom);

            DrawFigure(canvas, A, B, C);
            return new[] { A, B, C };
        }
        /// <summary>
        /// Тупоугольный треугольник. Разносторонний.
        /// Вершина A смещена далеко вправо, угол при ней острый, угол при B (справа снизу) — тупой.
        /// </summary>
        public SKPoint[]? Tupougolny(SKCanvas canvas, float left, float top, float right, float bottom)
        {
            Area area = GetArea(left, top, right, bottom);
            if (!area.IsValid) return null;

            SKPoint A = new SKPoint(area.Right, area.Top);
            SKPoint B = new SKPoint(area.Left + area.W * 0.70f, area.Bottom);
            SKPoint C = new SKPoint(area.Left, area.Bottom);

            DrawFigure(canvas, A, B, C);
            return new[] { A, B, C };
        }
        /// <summary>
        /// Равнобедренный треугольник (AC = BC) с внешним углом при основании (при вершине B).
        /// Рисует треугольник, продолжает сторону AB за точку B и подписывает внешний угол.
        /// </summary>
        public void RavnobedrennyWithExternalAngle(SKCanvas canvas, float left, float top, float right, float bottom, bool drawExternalAngle = true)
        {
            Area area = GetArea(left, top, right, bottom);
            if (!area.IsValid) return;

            // Если нужен внешний угол, сдвигаем треугольник влево, 
            // чтобы освободить ~30% ширины справа под продолжение стороны.
            float cx;
            if (drawExternalAngle) cx = area.Left + area.W * 0.4f;
            else cx = (area.Left + area.Right) / 2f; // Центрируем, если угол не нужен

            // Вершина C (сверху по центру треугольника)
            SKPoint C = new SKPoint(cx, area.Top);
            // Делаем основание чуть уже, чтобы оно не упиралось в края
            float halfBase = area.W * 0.3f;
            SKPoint A = new SKPoint(cx - halfBase, area.Bottom);
            SKPoint B = new SKPoint(cx + halfBase, area.Bottom);

            // Просто треугольник АВС
            DrawFigure(canvas, A, B, C);
            // Если нужен внешний угол, рисуем продолжение
            if (drawExternalAngle)
            {
                float dx = B.X - A.X;
                float dy = B.Y - A.Y;
                float len = (float)Math.Sqrt(dx * dx + dy * dy);
                if (len > 0)
                {
                    // Продлеваем на 40% от длины основания AB
                    float extensionLength = len * 0.4f;
                    dx = (dx / len) * extensionLength;
                    dy = (dy / len) * extensionLength;
                    SKPoint D = new SKPoint(B.X + dx, B.Y + dy);
                    // Рисуем продолжение
                    canvas.DrawLine(B, D, _strokePaint);
                    // Подписываем точку D
                    SKPoint centroid = GetCentroid(A, B, C);
                    DrawLabelNearPoint(canvas, D, "D", centroid.X, centroid.Y);
                }
            }
        }
        #endregion

        /// <summary>Полезная область с учётом отступа под подписи.</summary>
        private Area GetArea(float left, float top, float right, float bottom)
        {
            return new Area
            {
                Left = left + LabelPadding,
                Top = top + LabelPadding,
                Right = right - LabelPadding,
                Bottom = bottom - LabelPadding
            };
        }

        #region Методы высоты, медианы, биссектрисы и средней линии.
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
            if (triangle == null || triangle.Length < 3) return; // Проверка добавлена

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
        /// Рисует среднюю линию треугольника, параллельную указанной стороне.
        /// </summary>
        /// <param name="canvas">Канва для рисования.</param>
        /// <param name="triangle">Массив из 3 вершин (A, B, C).</param>
        /// <param name="parallelSideIndex">
        /// Индекс стороны, которой параллельна средняя линия.
        /// 0 — сторона (triangle[1], triangle[2]);
        /// 1 — сторона (triangle[2], triangle[0]);
        /// 2 — сторона (triangle[0], triangle[1]).
        /// </param>
        /// <param name="labelD">Подпись для первой точки (например, "D").</param>
        /// <param name="labelE">Подпись для второй точки (например, "E").</param>
        public void DrawMidline(SKCanvas canvas, SKPoint[] triangle, int parallelSideIndex, string labelD, string labelE)
        {
            if (triangle == null || triangle.Length < 3) return;
            if (parallelSideIndex < 0 || parallelSideIndex > 2) return;
            // Вершина, из которой исходят стороны, которые мы делим пополам
            int apexIndex = parallelSideIndex;
            // Две вершины, образующие сторону, параллельно которой идет средняя линия
            int leftIndex = (parallelSideIndex + 1) % 3;
            int rightIndex = (parallelSideIndex + 2) % 3;
            SKPoint apex = triangle[apexIndex];
            SKPoint left = triangle[leftIndex];
            SKPoint right = triangle[rightIndex];
            // Находим середины двух сторон, выходящих из вершины apex
            SKPoint midLeft = new SKPoint((apex.X + left.X) / 2f, (apex.Y + left.Y) / 2f);
            SKPoint midRight = new SKPoint((apex.X + right.X) / 2f, (apex.Y + right.Y) / 2f);
            // Рисуем саму среднюю линию
            canvas.DrawLine(midLeft, midRight, _strokePaint);
            // Центроид нужен для того, чтобы подписи D и E отодвигались наружу от треугольника
            SKPoint centroid = GetCentroid(triangle);
            // Подписываем точки
            DrawVertexLabel(canvas, midLeft, labelD, centroid);
            DrawVertexLabel(canvas, midRight, labelE, centroid);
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