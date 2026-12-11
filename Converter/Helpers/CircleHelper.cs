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
        /// Коэффициент scale позволяет уменьшить её, чтобы оставить место для внешних точек (касательных, секущих).
        /// </summary>
        public void DrawCircle(SKCanvas canvas, float left, float top, float right, float bottom, out SKPoint center, out float radius, float scale = 1.0f)
        {
            Area area = GetArea(left, top, right, bottom);
            if (!area.IsValid) { center = new SKPoint(); radius = 0; return; }
            
            // Если нужно оставить место для внешних элементов, уменьшаетсЯ радиус
            radius = (Math.Min(area.W, area.H) / 2f) * scale; 
            
            center = new SKPoint((area.Left + area.Right) / 2f, (area.Top + area.Bottom) / 2f);
            canvas.DrawCircle(center, radius, _strokePaint);
            canvas.DrawCircle(center, 2.5f, _vertexPaint);
            DrawVertexLabel(canvas, center, "O", new SKPoint(center.X + 1, center.Y - 1));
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
        /// Рисует касательную к окружности в заданной точке (по углу).
        /// Возвращает координаты конца касательной, чтобы их можно было соединить с другой точкой.
        /// </summary>
        public SKPoint DrawTouch(SKCanvas canvas, SKPoint center, float radius, float ugol_in_deg, float length = 100f)
        {
            SKPoint pt = GetPointOnCircle(center, radius, ugol_in_deg);  
            // Вектор радиуса
            float ugol_in_rad = ugol_in_deg * (float)Math.PI / 180f;
            float rx = (float)Math.Cos(ugol_in_rad);
            float ry = -(float)Math.Sin(ugol_in_rad); // минус из-за оси Y
            // касательная д.б. перпендикулярна радиусу
            float tx = -ry;
            float ty = rx;
            // Конец касательной
            SKPoint endPt = new SKPoint(pt.X + tx * length, pt.Y + ty * length);         
            canvas.DrawLine(pt, endPt, _strokePaint);
            return endPt;
        }
        /// <summary>
        /// Рисует секущую из внешней точки C через центр O. Ставит точку B на пересечении с окружностью.
        /// </summary>
        public void DrawSlash(SKCanvas canvas, SKPoint center, float radius, float ugol_to_C, string labelC, string labelB)
        {
            // точка C будет находиться снаружи на расстоянии 1.5 * radius от центра
            float distC = radius * 1.5f;
            SKPoint ptC = GetPointOnCircle(center, distC, ugol_to_C); 
            // Рисуем отрезок от C до O (или чуть дальше)
            canvas.DrawLine(ptC, center, _strokePaint);      
            // Точка пересечения (B) находится ровно на луче
            SKPoint ptB = GetPointOnCircle(center, radius, ugol_to_C);
            // Подписываем C снаружи, а B на окружности
            DrawVertexLabel(canvas, ptC, labelC, center);
            DrawVertexLabel(canvas, ptB, labelB, center);
        }
        /// <summary>
        /// Рисует касательную из точки A и секущую из точки C через центр O. Обе линии выходят из внешней точки C.
        /// </summary>
        public void DrawTouchAndSlashFromPointC(SKCanvas canvas, SKPoint center, float radius, float angleA, float lengthC, string labelA, string labelB, string labelC)
        {
            // 1. Точка касания A
            SKPoint ptA = DrawPointOnCircle(canvas, center, radius, angleA, labelA);
            // 2. Вектор касательной (перпендикулярен радиусу)
            float rad = angleA * (float)Math.PI / 180f;
            float tx = -(float)Math.Sin(rad);
            float ty = (float)Math.Cos(rad);
            // 3. Точка C на касательной (на расстоянии lengthC от A)
            SKPoint ptC = new SKPoint(ptA.X + tx * lengthC, ptA.Y + ty * lengthC);
            canvas.DrawLine(ptA, ptC, _strokePaint); // рисуем касательную CA
            DrawVertexLabel(canvas, ptC, labelC, center); // подписываем C
            // 4. Секущая от C через O
            canvas.DrawLine(ptC, center, _strokePaint);
            // 5. Вычисляется точка B: пересечение секущей с окружностью
            // Вектор от C к O
            float dx = center.X - ptC.X;
            float dy = center.Y - ptC.Y;
            float lenCO = (float)Math.Sqrt(dx * dx + dy * dy);    
            // Расстояние от C до B = lenCO - radius
            float distCB = lenCO - radius;
            SKPoint ptB = new SKPoint(ptC.X + (dx / lenCO) * distCB, ptC.Y + (dy / lenCO) * distCB);
            // Ставим маркер и подписываем B
            canvas.DrawCircle(ptB, 2.5f, _vertexPaint);
            SKPoint fakeCentroid = new SKPoint(ptB.X + 20f, ptB.Y);
            DrawVertexLabel(canvas, ptB, labelB, fakeCentroid);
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
