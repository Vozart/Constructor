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
        public void DrawCylindrInBox(SKCanvas canvas, float left, float top, float right, float bottom, float about_area_const)
        {
            Area area = GetArea(left, top, right, bottom);
            if (!area.IsValid) return;
            float halfBase = area.W / 2.4f;
            float halfHeight = area.H / 2.4f;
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
            // цилиндр внутри
            float cylRadius = (trFront.X - tlFront.X) / 2;
            float cylHeight = (blFront.Y - tlFront.Y);
            SKPoint cylCenter = new SKPoint(cx + dx / 2, cy - dy / 2);

            canvas.DrawOval(cylCenter.X, cylCenter.Y - cylHeight / 2, cylRadius, cylRadius * about_area_const, _strokePaint);
            canvas.DrawOval(cylCenter.X, cylCenter.Y + cylHeight / 2, cylRadius, cylRadius * about_area_const, _black_dashPaint);
            canvas.DrawLine(cylCenter.X - cylRadius, cylCenter.Y - cylHeight / 2, cylCenter.X - cylRadius, cylCenter.Y + cylHeight / 2, _black_dashPaint);
            canvas.DrawLine(cylCenter.X + cylRadius, cylCenter.Y - cylHeight / 2, cylCenter.X + cylRadius, cylCenter.Y + cylHeight / 2, _strokePaint);
        }
        /// <summary>Конус в цилиндре.</summary>
        public void DrawConusInCylindr(SKCanvas canvas, float left, float top, float right, float bottom, float heightToRadius = 2f)
        {
            Area area = GetArea(left, top, right, bottom);
            if (!area.IsValid) return;
            float radius = Math.Min(area.W, area.H) / 2f;
            float height = radius * heightToRadius;
            SKPoint center = new SKPoint(area.Left + area.W / 2, area.Top + area.H / 2);
            // цилиндр
            canvas.DrawOval(center.X, center.Y - height / 2, radius, radius * ConstOf3DEffect, _strokePaint); // верхнее
            DrawSplitOval(canvas, center.X, center.Y + height / 2, radius, radius * ConstOf3DEffect, _dashPaint); // нижнее (пунктир сзади)
            canvas.DrawLine(center.X - radius, center.Y - height / 2, center.X - radius, center.Y + height / 2, _strokePaint);
            canvas.DrawLine(center.X + radius, center.Y - height / 2, center.X + radius, center.Y + height / 2, _strokePaint);
            // конус
            SKPoint topPoint = new SKPoint(center.X, center.Y - height / 2);
            canvas.DrawLine(topPoint, new SKPoint(center.X - radius, center.Y + height / 2), _black_dashPaint);
            canvas.DrawLine(topPoint, new SKPoint(center.X + radius, center.Y + height / 2), _black_dashPaint);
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
            DrawSplitOval(canvas, center.X, center.Y + height / 2, radius, radius * ConstOf3DEffect, _dashPaint); // нижнее (пунктир сзади)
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
            canvas.DrawCircle(center, sphereRadius, _strokePaint);
            // конус
            float coneRadius = sphereRadius;
            SKPoint coneTop = new SKPoint(center.X, center.Y - sphereRadius);
            SKPoint coneBaseCenter = new SKPoint(center.X, center.Y);
            // основание конуса с пунктиром сзади
            DrawSplitOval(canvas, coneBaseCenter.X, coneBaseCenter.Y, coneRadius, coneRadius * ConstOf3DEffect, _black_dashPaint);
            canvas.DrawLine(coneTop, new SKPoint(coneBaseCenter.X - coneRadius, coneBaseCenter.Y), _black_dashPaint);
            canvas.DrawLine(coneTop, new SKPoint(coneBaseCenter.X + coneRadius, coneBaseCenter.Y), _black_dashPaint);
        }
        #endregion

        #region Вспомогательные методы
        /// <summary>
        /// Рисует эллипс со сплошной передней и пунктирной задней дугой.
        /// </summary>
        private void DrawSplitOval(SKCanvas canvas, float cx, float cy, float rx, float ry, SKPaint backPaint)
        {
            var rect = new SKRect(cx - rx, cy - ry, cx + rx, cy + ry);
            canvas.DrawArc(rect, 180, 180, false, backPaint);
            canvas.DrawArc(rect, 0, 180, false, _strokePaint);
        }

        /// <summary>Рисует шар.</summary>
        public void DrawSphera(SKCanvas canvas, SKPoint center, float radius)
        {
            DrawSplitOval(canvas, center.X, center.Y, radius, radius * ConstOf3DEffect, _black_dashPaint); // экватор
            canvas.DrawCircle(center, radius, _black_dashPaint); // контур внутри цилиндра
        }
        #endregion
    }
}