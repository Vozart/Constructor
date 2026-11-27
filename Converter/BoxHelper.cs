using System;
using SkiaSharp;

namespace Converter
{
    /// <summary>
    /// Прямоугольный параллелепипед ABCDA1B1C1D1.
    /// Ориентация: A — передняя-левая-нижняя, B — передняя-правая-нижняя,
    /// C — задняя-правая-нижняя, D — задняя-левая-нижняя.
    /// A1..D1 — над A..D.
    /// Система координат: X вдоль AB, Y вверх вдоль AA1, Z вглубь вдоль AD.
    /// </summary>
    public class BoxHelper : ImageHelper
    {
        public float Width { get; }   // AB
        public float Depth { get; }   // AD
        public float Height { get; }  // AA1

        public BoxHelper(float width, float depth, float height)
        {
            Width = width;
            Depth = depth;
            Height = height;
        }

        /// <summary>Куб со стороной a.</summary>
        public static BoxHelper Cube(float a) => new BoxHelper(a, a, a);

        /// <summary>Собирает Mesh3D параллелепипеда.</summary>
        public Mesh3D Build()
        {
            float w = Width, d = Depth, h = Height;

            // Индексы: 0=A, 1=B, 2=C, 3=D, 4=A1, 5=B1, 6=C1, 7=D1
            var v = new[]
            {
                new Point3D(0, 0, 0), // A
                new Point3D(w, 0, 0), // B
                new Point3D(w, 0, d), // C
                new Point3D(0, 0, d), // D
                new Point3D(0, h, 0), // A1
                new Point3D(w, h, 0), // B1
                new Point3D(w, h, d), // C1
                new Point3D(0, h, d)  // D1
            };

            // Грани — обход против часовой, если смотреть снаружи.
            // Передняя (z=0, наружу -Z): A, A1, B1, B
            // Задняя   (z=d, наружу +Z): D, C, C1, D1
            // Левая    (x=0, наружу -X): A, D, D1, A1
            // Правая   (x=w, наружу +X): B, B1, C1, C
            // Нижняя   (y=0, наружу -Y): A, B, C, D
            // Верхняя  (y=h, наружу +Y): A1, D1, C1, B1
            var faces = new int[][]
            {
                new[] { 0, 4, 5, 1 }, // передняя
                new[] { 3, 2, 6, 7 }, // задняя
                new[] { 0, 3, 7, 4 }, // левая
                new[] { 1, 5, 6, 2 }, // правая
                new[] { 0, 1, 2, 3 }, // нижняя
                new[] { 4, 7, 6, 5 }  // верхняя
            };

            // Рёбра: сначала нижние, потом верхние, потом вертикали
            var edges = new (int, int)[]
            {
                (0, 1), (1, 2), (2, 3), (3, 0), // низ
                (4, 5), (5, 6), (6, 7), (7, 4), // верх
                (0, 4), (1, 5), (2, 6), (3, 7)  // вертикали
            };

            var labels = new[] { "A", "B", "C", "D", "A1", "B1", "C1", "D1" };

            return new Mesh3D(v, faces, edges, labels);
        }

        /// <summary>
        /// Рисует параллелепипед с подписями вершин.
        /// Возвращает готовый Mesh3D и камеру (для последующих дорисовок).
        /// </summary>
        public Mesh3D DrawBox(SKCanvas canvas, float left, float top, float right, float bottom,
            out Camera3D cam, bool drawLabels = true)
        {
            var mesh = Build();

            cam = new Camera3D();
            mesh.FitCamera(cam, left, top, right, bottom, padding: 16f);
            mesh.HiddenEdges = new HashSet<(int, int)> { (0, 3), (3, 2), (3, 7) };
            // (A,D), (D,C), (D,D1)
            mesh.DrawWireframe(canvas, cam);
            if (drawLabels) mesh.DrawLabels(canvas, cam);

            return mesh;
        }

        /// <summary>
        /// Рисует диагональ параллелепипеда. По умолчанию — пунктиром (внутри фигуры).
        /// Если диагональ лежит на видимой грани — передайте useHidden: false.
        /// </summary>
        public void DrawDiagonal(SKCanvas canvas, Mesh3D mesh, Camera3D cam, int from, int to, bool useHidden = true)
        {
            var paint = useHidden ? _dashPaint : _strokePaint;
            mesh.DrawSegment(canvas, cam, from, to, paint);
        }

        /// <summary>
        /// Рисует две диагонали. По умолчанию — обе пунктиром.
        /// </summary>
        public void DrawDiagonalPair(SKCanvas canvas, Mesh3D mesh, Camera3D cam,
            int a1, int b1, int a2, int b2, bool useHidden = true)
        {
            var paint = useHidden ? _dashPaint : _strokePaint;
            mesh.DrawSegment(canvas, cam, a1, b1, paint);
            mesh.DrawSegment(canvas, cam, a2, b2, paint);
        }
    }
}