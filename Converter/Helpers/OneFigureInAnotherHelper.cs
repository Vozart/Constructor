using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Converter
{
    public class OneFigureInAnotherHelper : ImageHelper
    {
        private const float ConstOf3DEffect = 0.1f;

        #region Комбинации фигур
        /// <summary>Цилиндр в параллелепипеде.</summary>
        public void DrawCylindrInBox(SKCanvas canvas, float left, float top, float right, float bottom, float about_area_const, bool heightEqualsRadius = false)
        {
            Area area = GetArea(left, top, right, bottom);
            if (!area.IsValid) return;
            float halfBase = area.W / 2.4f;
            float halfHeight = heightEqualsRadius ? halfBase / 2 : area.H / 2.4f;
            float dx = halfBase * 0.4f;
            float dy = halfHeight * 0.4f;
            float cx = area.Left + area.W / 2 - dx / 2;
            float cy = area.Top + area.H / 2 + dy / 2;
            // передняя грань
            SKPoint tlFront = new SKPoint(cx - halfBase, cy - halfHeight);
            SKPoint trFront = new SKPoint(cx + halfBase, cy - halfHeight);
            SKPoint brFront = new SKPoint(cx + halfBase, cy + halfHeight);
            SKPoint blFront = new SKPoint(cx - halfBase, cy + halfHeight);
            // задняя грань
            SKPoint tlBack = new SKPoint(tlFront.X + dx, tlFront.Y - dy);
            SKPoint trBack = new SKPoint(trFront.X + dx, trFront.Y - dy);
            SKPoint brBack = new SKPoint(brFront.X + dx, brFront.Y - dy);
            SKPoint blBack = new SKPoint(blFront.X + dx, blFront.Y - dy);
            // невидимые ребра
            canvas.DrawLine(tlBack, blBack, _dashPaint);
            canvas.DrawLine(tlBack, trBack, _strokePaint);
            canvas.DrawLine(blFront, blBack, _dashPaint);
            canvas.DrawLine(brBack, blBack, _dashPaint);
            // видимые ребра
            canvas.DrawLine(trBack, brBack, _strokePaint);
            canvas.DrawLine(trFront, trBack, _strokePaint);
            canvas.DrawLine(tlFront, tlBack, _strokePaint);
            canvas.DrawLine(brFront, brBack, _strokePaint);
            // передняя грань
            canvas.DrawLine(tlFront, trFront, _strokePaint);
            canvas.DrawLine(trFront, brFront, _strokePaint);
            canvas.DrawLine(brFront, blFront, _strokePaint);
            canvas.DrawLine(blFront, tlFront, _strokePaint);
            // цилиндр внутри (основания сплошные, как было)
            float cylRadius = (trFront.X - tlFront.X) / 2;
            float cylHeight = (blFront.Y - tlFront.Y);
            SKPoint cylCenter = new SKPoint(cx + dx / 2, cy - dy / 2);

            if (heightEqualsRadius)
            {
                canvas.DrawOval(cylCenter.X, cylCenter.Y - cylHeight / 2, cylRadius, cylRadius * about_area_const * 0.6f, _strokePaint);
                canvas.DrawOval(cylCenter.X, cylCenter.Y + cylHeight / 2, cylRadius, cylRadius * about_area_const * 0.6f, _dashPaint);
            }
            else
            {
                canvas.DrawOval(cylCenter.X, cylCenter.Y - cylHeight / 2, cylRadius, cylRadius * about_area_const, _strokePaint);
                canvas.DrawOval(cylCenter.X, cylCenter.Y + cylHeight / 2, cylRadius, cylRadius * about_area_const, _dashPaint);
            }
            canvas.DrawLine(cylCenter.X - cylRadius, cylCenter.Y - cylHeight / 2, cylCenter.X - cylRadius, cylCenter.Y + cylHeight / 2, _dashPaint);
            canvas.DrawLine(cylCenter.X + cylRadius, cylCenter.Y - cylHeight / 2, cylCenter.X + cylRadius, cylCenter.Y + cylHeight / 2, _strokePaint);
        }
        /// <summary>Конус в цилиндре.</summary>
        public void DrawCylindrInConus(SKCanvas canvas, float left, float top, float right, float bottom, float heightToRadius = 2f)
        {
            Area area = GetArea(left, top, right, bottom);
            if (!area.IsValid) return;
            float radius = Math.Min(area.W, area.H) / 2f;
            float height = radius * heightToRadius;
            SKPoint center = new SKPoint(area.Left + area.W / 2, area.Top + area.H / 2);
            // цилиндр
            canvas.DrawOval(center.X, center.Y - height / 2, radius, radius * ConstOf3DEffect, _strokePaint); // верхнее
            DrawCylindrOval(canvas, center.X, center.Y + height / 2, radius, radius * ConstOf3DEffect, isTop: false); // нижнее (пунктир сзади)
            canvas.DrawLine(center.X - radius, center.Y - height / 2, center.X - radius, center.Y + height / 2, _strokePaint);
            canvas.DrawLine(center.X + radius, center.Y - height / 2, center.X + radius, center.Y + height / 2, _strokePaint);
            // конус
            DrawCylindrOval(canvas, center.X, center.Y + height / 2, radius, radius * ConstOf3DEffect, isTop: false); // основание конуса
            SKPoint topPoint = new SKPoint(center.X, center.Y - height / 2);
            canvas.DrawLine(topPoint, new SKPoint(center.X - radius, center.Y + height / 2), _strokePaint);
            canvas.DrawLine(topPoint, new SKPoint(center.X + radius, center.Y + height / 2), _strokePaint);
        }
        /// <summary>Шар в цилиндре.</summary>
        public void DrawCylindrInSphera(SKCanvas canvas, float left, float top, float right, float bottom)
        {
            Area area = GetArea(left, top, right, bottom);
            if (!area.IsValid) return;
            float radius = Math.Min(area.W, area.H) / 2f;
            float height = radius * 2;
            SKPoint center = new SKPoint(area.Left + area.W / 2, area.Top + area.H / 2);
            // цилиндр
            canvas.DrawOval(center.X, center.Y - height / 2, radius, radius * ConstOf3DEffect, _strokePaint); // верхнее
            DrawCylindrOval(canvas, center.X, center.Y + height / 2, radius, radius * ConstOf3DEffect, isTop: false); // нижнее (пунктир сзади)
            canvas.DrawLine(center.X - radius, center.Y - height / 2, center.X - radius, center.Y + height / 2, _strokePaint);
            canvas.DrawLine(center.X + radius, center.Y - height / 2, center.X + radius, center.Y + height / 2, _strokePaint);
            // шар
            DrawSphera(canvas, center, radius);
        }
        /// <summary>Конус в сфере.</summary>
        public void DrawSpheraInConus(SKCanvas canvas, float left, float top, float right, float bottom)
        {
            Area area = GetArea(left, top, right, bottom);
            if (!area.IsValid) return;
            float sphereRadius = Math.Min(area.W, area.H) / 2f;
            SKPoint center = new SKPoint(area.Left + area.W / 2, area.Top + area.H / 2);
            // сфера
            canvas.DrawOval(center.X, center.Y, sphereRadius, sphereRadius * ConstOf3DEffect, _dashPaint);
            canvas.DrawCircle(center, sphereRadius, _strokePaint);
            // конус
            float coneRadius = sphereRadius;
            SKPoint coneTop = new SKPoint(center.X, center.Y - sphereRadius);
            SKPoint coneBaseCenter = new SKPoint(center.X, center.Y);
            // основание конуса с пунктиром сзади
            DrawCylindrOval(canvas, coneBaseCenter.X, coneBaseCenter.Y, coneRadius, coneRadius * ConstOf3DEffect, isTop: false);
            canvas.DrawLine(coneTop, new SKPoint(coneBaseCenter.X - coneRadius, coneBaseCenter.Y), _dashPaint);
            canvas.DrawLine(coneTop, new SKPoint(coneBaseCenter.X + coneRadius, coneBaseCenter.Y), _dashPaint);
        }
        #endregion

        #region Вспомогательные методы
        /// <summary>
        /// Рисует нижнее основание с пунктирной задней дугой.
        /// </summary>
        private void DrawCylindrOval(SKCanvas canvas, float cx, float cy, float rx, float ry, bool isTop)
        {
            var rect = new SKRect(cx - rx, cy - ry, cx + rx, cy + ry);
            if (isTop) canvas.DrawOval(rect, _strokePaint);
            else
            {
                using (var backPath = new SKPath())
                {
                    backPath.AddArc(rect, 180, 180);
                    canvas.DrawPath(backPath, _dashPaint);
                }
                using (var frontPath = new SKPath())
                {
                    frontPath.AddArc(rect, 0, 180);
                    canvas.DrawPath(frontPath, _strokePaint);
                }
            }
        }
        /// <summary>Рисует шар.</summary>
        public void DrawSphera(SKCanvas canvas, SKPoint center, float radius)
        {
            canvas.DrawOval(center.X, center.Y, radius, radius * ConstOf3DEffect, _dashPaint); // экватор
            canvas.DrawCircle(center, radius, _strokePaint); // контур
        }
        #endregion
    }
}