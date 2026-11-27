using System;
using System.Collections.Generic;
using System.Linq;
using SkiaSharp;

namespace Converter
{
    /// <summary>
    /// Точка в трёхмерном пространстве (правая система координат:
    /// X — вправо, Y — вверх, Z — на наблюдателя/от передней грани).
    /// </summary>
    public struct Point3D
    {
        public float X, Y, Z;

        public Point3D(float x, float y, float z) { X = x; Y = y; Z = z; }

        public static Point3D operator +(Point3D a, Point3D b) => new Point3D(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
        public static Point3D operator -(Point3D a, Point3D b) => new Point3D(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
        public static Point3D operator *(Point3D a, float k) => new Point3D(a.X * k, a.Y * k, a.Z * k);

        public float Dot(Point3D b) => X * b.X + Y * b.Y + Z * b.Z;

        public Point3D Cross(Point3D b) => new Point3D(
            Y * b.Z - Z * b.Y,
            Z * b.X - X * b.Z,
            X * b.Y - Y * b.X
        );

        public float Length => (float)Math.Sqrt(X * X + Y * Y + Z * Z);

        public Point3D Normalized()
        {
            float len = Length;
            return len < 0.0001f ? new Point3D(0, 0, 0) : new Point3D(X / len, Y / len, Z / len);
        }

        public override string ToString() => $"({X:F2}, {Y:F2}, {Z:F2})";
    }

    /// <summary>
    /// проекция для фронтальной косоугольной проекции,
    /// Передняя грань (плоскость XY) — без искажений,
    /// ось Z уходит вправо-вверх под углом AngleDeg с коэффициентом DepthScale.
    ///
    /// Экранные координаты SkiaSharp: X — вправо, Y — вниз.
    /// </summary>
    public class Camera3D
    {
        /// <summary>Угол наклона оси Z на экране (в градусах). 45° — стандарт.</summary>
        public float AngleDeg { get; set; } = 45f;

        /// <summary>Коэффициент сжатия по Z (0.5 — стандарт кабинетной проекции).</summary>
        public float DepthScale { get; set; } = 0.5f;

        /// <summary>Центр сцены на экране (куда проецируется точка 0,0,0).</summary>
        public SKPoint Origin { get; set; } = new SKPoint(0, 0);

        /// <summary>Масштаб (1 = 1 юнит 3D = 1 пиксель экрана).</summary>
        public float Scale { get; set; } = 1f;

        // Кэш тригонометрии
        private float _cosA, _sinA;
        private bool _trigValid;
        private float _lastAngle;

        private void EnsureTrig()
        {
            if (!_trigValid || Math.Abs(_lastAngle - AngleDeg) > 0.0001f)
            {
                float rad = AngleDeg * (float)Math.PI / 180f;
                _cosA = (float)Math.Cos(rad);
                _sinA = (float)Math.Sin(rad);
                _lastAngle = AngleDeg;
                _trigValid = true;
            }
        }

        /// <summary>Проекция 3D-точки на экран.</summary>
        public SKPoint Project(Point3D p)
        {
            EnsureTrig();
            float sx = p.X + p.Z * DepthScale * _cosA;
            float sy = -p.Y - p.Z * DepthScale * _sinA; // минус, т.к. экранный Y вниз
            return new SKPoint(Origin.X + sx * Scale, Origin.Y + sy * Scale);
        }

        /// <summary>
        /// Вектор взгляда (направление от сцены к камере) в 3D.
        /// </summary>
        public Point3D ViewDirection
        {
            get
            {
                EnsureTrig();
                // Камера смотрит с передней стороны (−Z) и немного справа (+X),
                // чтобы соответствовать наклону оси Z вправо-вверх на экране.
                return new Point3D(_sinA, 0, -_cosA).Normalized();
            }
        }

        /// <summary>
        /// Автоматически подбирает Origin и Scale так, чтобы все точки
        /// поместились в прямоугольник (left, top, right, bottom) с отступом padding.
        /// </summary>
        public void FitToArea(IEnumerable<Point3D> points, float left, float top, float right, float bottom, float padding = 8f)
        {
            var pts = points.ToList();
            if (pts.Count == 0) return;

            // Проецируем при Scale=1, Origin=(0,0)
            var saveOrigin = Origin;
            var saveScale = Scale;
            Origin = new SKPoint(0, 0);
            Scale = 1f;

            float minX = float.MaxValue, minY = float.MaxValue;
            float maxX = float.MinValue, maxY = float.MinValue;
            foreach (var p in pts)
            {
                var s = Project(p);
                if (s.X < minX) minX = s.X;
                if (s.X > maxX) maxX = s.X;
                if (s.Y < minY) minY = s.Y;
                if (s.Y > maxY) maxY = s.Y;
            }

            float w = maxX - minX;
            float h = maxY - minY;
            if (w < 0.0001f) w = 1f;
            if (h < 0.0001f) h = 1f;

            float availW = right - left - 2 * padding;
            float availH = bottom - top - 2 * padding;
            if (availW < 1f) availW = 1f;
            if (availH < 1f) availH = 1f;

            float scale = Math.Min(availW / w, availH / h);
            Scale = scale;

            // Центрируем bbox в области
            float bboxCx = (minX + maxX) / 2f;
            float bboxCy = (minY + maxY) / 2f;
            float areaCx = (left + right) / 2f;
            float areaCy = (top + bottom) / 2f;

            Origin = new SKPoint(areaCx - bboxCx * scale, areaCy - bboxCy * scale);
        }
    }

    /// <summary>
    /// Универсальная 3D-фигура: вершины + грани + рёбра + подписи.
    /// Грани задаются индексами вершин с обходом "против часовой, если смотреть снаружи" —
    /// это нужно для корректного определения видимости (по нормали).
    /// </summary>
    public class Mesh3D : ImageHelper
    {
        public Point3D[] Vertices { get; }
        public int[][] Faces { get; }
        public (int A, int B)[] Edges { get; }
        public string[] Labels { get; }
        public HashSet<(int, int)> HiddenEdges { get; set; } = new HashSet<(int, int)>();


        public Mesh3D(Point3D[] vertices, int[][] faces, (int, int)[] edges, string[] labels)
        {
            Vertices = vertices;
            Faces = faces;
            Edges = edges;
            Labels = labels;
        }

        /// <summary>
        /// Рисует каркас: сначала пунктиром невидимые рёбра, потом сплошным видимые.
        /// </summary>
        public void DrawWireframe(SKCanvas canvas, Camera3D cam)
        {
            SKPoint[] proj = new SKPoint[Vertices.Length];
            for (int i = 0; i < Vertices.Length; i++)
                proj[i] = cam.Project(Vertices[i]);

            bool[] edgeVisible = ComputeEdgeVisibility(cam);

            bool IsHidden(int a, int b) =>
                HiddenEdges.Contains((a, b)) || HiddenEdges.Contains((b, a));

            for (int i = 0; i < Edges.Length; i++)
            {
                var (a, b) = Edges[i];
                if (IsHidden(a, b))
                    canvas.DrawLine(proj[a], proj[b], _dashPaint);
                else
                    canvas.DrawLine(proj[a], proj[b], _strokePaint);
            }
        }

        /// <summary>
        /// Рисует заданные рёбра (по индексам в Edges) сплошной линией.
        /// Используется для диагоналей и других дополнительных линий.
        /// </summary>
        public void DrawEdgesByIndex(SKCanvas canvas, Camera3D cam, int[] edgeIndices, SKPaint paint)
        {
            SKPoint[] proj = new SKPoint[Vertices.Length];
            for (int i = 0; i < Vertices.Length; i++)
                proj[i] = cam.Project(Vertices[i]);

            foreach (int idx in edgeIndices)
            {
                var (a, b) = Edges[idx];
                canvas.DrawLine(proj[a], proj[b], paint);
            }
        }

        /// <summary>
        /// Рисует произвольный отрезок между двумя вершинами по их индексам.
        /// </summary>
        public void DrawSegment(SKCanvas canvas, Camera3D cam, int a, int b, SKPaint paint)
        {
            canvas.DrawLine(cam.Project(Vertices[a]), cam.Project(Vertices[b]), paint);
        }

        /// <summary>
        /// Видимость рёбер: ребро видимо, если оно принадлежит хотя бы одной видимой грани.
        /// Грань видима, если её нормаль (по обходу против часовой) смотрит на камеру.
        /// </summary>
        private bool[] ComputeEdgeVisibility(Camera3D cam)
        {
            bool[] faceVisible = new bool[Faces.Length];
            Point3D viewDir = cam.ViewDirection;

            for (int f = 0; f < Faces.Length; f++)
            {
                var face = Faces[f];
                if (face.Length < 3) continue;
                Point3D a = Vertices[face[0]];
                Point3D b = Vertices[face[1]];
                Point3D c = Vertices[face[2]];
                Point3D normal = (b - a).Cross(c - a).Normalized();
                faceVisible[f] = normal.Dot(viewDir) > 0f;
            }

            bool[] edgeVisible = new bool[Edges.Length];
            for (int e = 0; e < Edges.Length; e++)
            {
                var (a, b) = Edges[e];
                for (int f = 0; f < Faces.Length; f++)
                {
                    if (!faceVisible[f]) continue;
                    if (FaceContainsEdge(Faces[f], a, b))
                    {
                        edgeVisible[e] = true;
                        break;
                    }
                }
            }
            return edgeVisible;
        }

        private static bool FaceContainsEdge(int[] face, int a, int b)
        {
            int n = face.Length;
            for (int i = 0; i < n; i++)
            {
                int x = face[i];
                int y = face[(i + 1) % n];
                if ((x == a && y == b) || (x == b && y == a)) return true;
            }
            return false;
        }

        /// <summary>
        /// Подписывает вершины. Строка "B1" разбивается на "B" + индекс "1" (мельче и ниже).
        /// Отодвигает подпись от центра проекции наружу.
        /// </summary>
        public void DrawLabels(SKCanvas canvas, Camera3D cam)
        {
            if (Labels == null) return;

            SKPoint[] proj = new SKPoint[Vertices.Length];
            for (int i = 0; i < Vertices.Length; i++)
                proj[i] = cam.Project(Vertices[i]);

            float cx = 0, cy = 0;
            foreach (var p in proj) { cx += p.X; cy += p.Y; }
            cx /= proj.Length;
            cy /= proj.Length;

            for (int i = 0; i < Labels.Length && i < Vertices.Length; i++)
                DrawLabelWithSubscript(canvas, proj[i], Labels[i], new SKPoint(cx, cy));
        }

        /// <summary>
        /// Рисует подпись с возможным нижним индексом: "B1" → "B" + мелкий "1" ниже.
        /// </summary>
        private void DrawLabelWithSubscript(SKCanvas canvas, SKPoint vertex, string label, SKPoint center)
        {
            if (string.IsNullOrEmpty(label)) return;

            float dx = vertex.X - center.X;
            float dy = vertex.Y - center.Y;
            float len = (float)Math.Sqrt(dx * dx + dy * dy);
            if (len < 0.001f) { dx = 1; dy = 0; len = 1; }
            dx /= len; dy /= len;
            const float offset = 12f;

            string mainPart = label;
            string subPart = "";
            int idx = label.IndexOfAny(new[] { '0', '1', '2', '3', '4', '5', '6', '7', '8', '9' });
            if (idx > 0)
            {
                mainPart = label.Substring(0, idx);
                subPart = label.Substring(idx);
            }

            // Измеряем через SKPaint (как в ImageHelper)
            var oldTf = _textPaint.Typeface;
            var oldSz = _textPaint.TextSize;
            _textPaint.Typeface = _font.Typeface;
            _textPaint.TextSize = _font.Size;
            float mainW = _textPaint.MeasureText(mainPart);
            float subW = subPart.Length > 0 ? _textPaint.MeasureText(subPart) * 0.7f : 0f;
            _textPaint.Typeface = oldTf;
            _textPaint.TextSize = oldSz;

            SKFontMetrics m = _font.Metrics;
            float textHeight = m.Descent - m.Ascent;

            float blockW = mainW + subW;
            float baseX = vertex.X + dx * offset - blockW / 2f;
            float baseY = vertex.Y + dy * offset + textHeight / 4f;

            canvas.DrawText(mainPart, baseX, baseY, _font, _textPaint);

            if (subPart.Length > 0)
            {
                using var smallFont = new SKFont
                {
                    Size = _font.Size * 0.7f,
                    Typeface = _font.Typeface
                };
                canvas.DrawText(subPart, baseX + mainW, baseY + _font.Size * 0.3f, smallFont, _textPaint);
            }
        }

        /// <summary>
        /// Автоматически подбирает масштаб и положение камеры так,
        /// чтобы все вершины поместились в область с отступом.
        /// </summary>
        public void FitCamera(Camera3D cam, float left, float top, float right, float bottom, float padding = 8f)
        {
            cam.FitToArea(Vertices, left, top, right, bottom, padding);
        }
    }
}