using Core;
using Core.Content;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Generator.Tasks.Block3
{
    /// <summary>
    /// Задачи типа 1: Параллелепипед
    /// Соответствует задачам 1.1-1.12
    /// </summary>
    public class Type1
    {
        /// <summary>
        /// Задача 3.1.1: В прям/уг парал-де даны три измерения (рёбра типа OX OY OZ). 
        /// Найти диагональ парал-еда
        /// </summary>
        [TaskId("3.1.1")]
        public class Task1 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                // (a, b, c, d) где d = sqrt(a^2 + b^2 + c^2) — целое
                (int a, int b, int c, int d)[] variants = {
                    (1, 2, 2, 3),
                    (2, 3, 6, 7),
                    (1, 4, 8, 9),
                    (4, 4, 7, 9),
                    (2, 6, 9, 11),
                    (6, 6, 7, 11),
                    (3, 4, 12, 13),
                    (2, 10, 11, 15),
                    (5, 10, 10, 15),
                    (1, 12, 12, 17),
                    (6, 8, 24, 26),
                    (2, 4, 4, 6),
                    (3, 6, 6, 9),
                    (4, 8, 8, 12),
                    (6, 12, 12, 18),
                    (8, 8, 14, 18),
                    (12, 12, 6, 18),
                };
                int index = rnd.Next(variants.Length);
                var (a, b, c, d) = variants[index];
                td.InputData = new[] { a.ToString(), b.ToString(), c.ToString() };
                td.Answer = new[] { d.ToString() };
            }
        }

        /// <summary>
        /// Задача 3.1.2: Диагональ куба равна d. Найти объём куба.
        /// </summary>
        [TaskId("3.1.2")]
        public class Task2 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                int a = rnd.Next(1, 11); // ребро куба
                int v = a * a * a;       // объём
                td.InputData = new[] { $"{a}√3" }; // диагональ = a√3
                td.Answer = new[] { v.ToString() };
            }
        }

        /// <summary>
        /// Задача 3.1.3: В прям/уг парал-де даны длины рёбер. 
        /// Найти площадь сечения, проходящего через три вершины (диагональное сечение).
        /// </summary>
        [TaskId("3.1.3")]
        public class Task3 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                // (y, h, m) — пифагорова тройка, m = sqrt(y^2 + h^2)
                (int y, int h, int m)[] pythagorean = {
            (3, 4, 5), (6, 8, 10), (5, 12, 13), (9, 12, 15), (8, 15, 17),
            (12, 16, 20), (7, 24, 25), (20, 21, 29), (15, 20, 25),
            (9, 40, 41), (12, 35, 37), (24, 32, 40), (27, 36, 45), (8, 15, 17),
        };
                var (y, h, m) = pythagorean[rnd.Next(pythagorean.Length)];
                int x = rnd.Next(2, 25); // AB — любое
                int area = x * m;
                td.InputData = new[] { x.ToString(), y.ToString(), h.ToString() };
                td.Answer = new[] { area.ToString() };
            }
        }

        [TaskId("3.1.4")]
        public class Task4 : ITask
        {
            public void GenerateData(TaskData td) => GeneratePolyhedron(td, findArea: true);
        }

        private static void GeneratePolyhedron(TaskData td, bool findArea)
        {
            var variants = PolyhedronTaskVariants.ForTask(findArea ? "3.1.4" : "3.1.8");
            var shape = variants[RandomProvider.Random.Next(variants.Count)];
            td.InputData = shape.ToInputData();
            long answer = findArea ? shape.SurfaceArea : shape.Volume;
            td.Answer = new[] { answer.ToString(CultureInfo.InvariantCulture) };
        }

        /// <summary>
        /// Задача 3.1.5: В кубе найти угол между указанными прямыми.
        /// </summary>
        [TaskId("3.1.5")]
        public class Task5 : ITask
        {
            public void GenerateData(TaskData td)
            {
                (string first, string second, int angle)[] variants =
                [
                    ("BC₁", "A₁B₁", 90),
                    ("CD₁", "AD", 90),
                    ("AC", "BB₁", 90),
                    ("CB₁", "C₁D₁", 90),
                    ("CB₁", "AD", 45),
                    ("AB₁", "CD", 45),
                    ("BD", "A₁D₁", 45),
                    ("BA₁", "D₁C₁", 45),
                    ("CD₁", "BC₁", 60),
                    ("AC", "BC₁", 60),
                ];

                var (first, second, angle) = variants[RandomProvider.Random.Next(variants.Length)];
                td.InputData = [first, second];
                td.Answer = [angle.ToString(CultureInfo.InvariantCulture)];
            }
        }

        /// <summary>
        /// Задача 3.1.6: В прав. 4-уг-ой призме дано соотношение между диагональю и стороной основания.
        /// </summary>
        [TaskId("3.1.6")]
        public class Task6 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                // В условии: BD_1 = {0}. Подставляем красивые строки.
                // Ответ: угол между диагоналями.
                string[] inputs = { "2AD", "2AB", "2BC", "2CD" };
                // При BD1 = 2a (где a - сторона), угол между диагоналями = 60 градусов.
                // (Это классическая задача из ЕГЭ)

                td.InputData = new[] { inputs[rnd.Next(inputs.Length)] };
                td.Answer = new[] { "60" };
            }
        }

        /// <summary>
        /// Задача 3.1.7: Найти синус угла между скрещивающимися прямыми.
        /// </summary>
        [TaskId("3.1.7")]
        public class Task7 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                // (AB, AD, AC) — пифагорова тройка, sin = AB/AC
                (int ab, int ad, int ac)[] variants = {
            (6, 8, 10), (8, 6, 10), (3, 4, 5), (4, 3, 5),
            (12, 16, 20), (16, 12, 20), (9, 12, 15), (12, 9, 15),
        };
                var (ab, ad, ac) = variants[rnd.Next(variants.Length)];
                int h = rnd.Next(5, 30);
                // sin = AB / AC
                double sin = (double)ab / ac;
                string ans = sin.ToString("0.0").Replace(",", "."); // 0.6, 0.8 и т.д.
                td.InputData = new[] { ab.ToString(), ad.ToString(), h.ToString() };
                td.Answer = new[] { ans };
            }
        }

        [TaskId("3.1.8")]
        public class Task8 : ITask
        {
            public void GenerateData(TaskData td) => GeneratePolyhedron(td, findArea: false);
        }

        /// <summary>
        /// Задача 3.1.9: Найти объём многогранника с вершинами в указанных точках.
        /// </summary>
        [TaskId("3.1.9")]
        public class Task9 : ITask
        {
            public void GenerateData(TaskData td)
            {
                // Треугольная призма, четырёхугольная пирамида и тетраэдр
                // занимают соответственно 1/2, 1/3 и 1/6 параллелепипеда.
                (int ab, int bc, int height, string vertices, int divisor)[] variants =
                [
                    (8, 5, 4, "A, B, C, A₁, B₁, C₁", 2),
                    (7, 6, 5, "A, B, C, A₁, B₁, C₁", 2),
                    (6, 5, 4, "A, B, C, D, A₁, B₁", 2),
                    (5, 4, 3, "A, B, C, D, A₁, B₁", 2),
                    (3, 4, 5, "A, D₁, A₁, B, C₁, B₁", 2),
                    (4, 3, 8, "A, D₁, A₁, B, C₁, B₁", 2),
                    (4, 7, 3, "A, B, C, D, B₁", 3),
                    (9, 3, 8, "A, B, C, D, B₁", 3),
                    (3, 6, 5, "A, B, C, D, A₁", 3),
                    (7, 8, 3, "A, B, C, D, A₁", 3),
                    (9, 7, 6, "A, B, C, B₁", 6),
                    (7, 6, 5, "A, B, C, B₁", 6),
                    (6, 5, 4, "A, B, C, B₁", 6),
                    (9, 6, 5, "A, B, C, B₁", 6),
                ];

                var (ab, bc, height, vertices, divisor) = variants[RandomProvider.Random.Next(variants.Length)];
                int volume = ab * bc * height / divisor;
                td.InputData = [ab.ToString(), bc.ToString(), height.ToString(), vertices];
                td.Answer = [volume.ToString(CultureInfo.InvariantCulture)];
            }
        }

        /// <summary>
        /// Задача 3.1.10: Объём треугольной призмы, отсекаемой от куба, равен V. Найти объём куба.
        /// </summary>
        [TaskId("3.1.10")]
        public class Task10 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                // Отсекаемая призма имеет объём V = (1/8) * V_куба.
                // Значит V_куба = 8 * V. 
                // Чтобы объём куба был целым, V может быть любым (например, 1.5 -> 12).

                // Сгенерируем V как x.5 для разнообразия
                int[] variants = { 1, 2, 3, 4, 5, 15, 25, 35 }; // целые
                double v = variants[rnd.Next(variants.Length)];
                if (rnd.Next(2) == 0) v += 0.5; // иногда .5

                int vCube = (int)(v * 8);

                td.InputData = new[] { v.ToString("0.#") }; 
                td.Answer = new[] { vCube.ToString() };
            }
        }

        /// <summary>
        /// Задача 3.1.11: Объём куба равен V. Найти объём треугольной призмы, отсекаемой плоскостью.
        /// </summary>
        [TaskId("3.1.11")]
        public class Task11 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                // V_призмы = V_куба / 8.
                // Сгенерируем объём куба кратный 8.

                int[] vCubes = { 20, 4, 12, 16, 24, 32, 40, 48, 56, 64, 80, 100, 120 };
                int v = vCubes[rnd.Next(vCubes.Length)];

                // Ответ может быть дробным, если V не кратен 8 (но мы берем кратные)
                double ans = v / 8.0;
                string formattedAns = ans % 1 == 0 ? ((int)ans).ToString() : ans.ToString("0.0#", CultureInfo.InvariantCulture);
                td.Answer = new[] { formattedAns };
                td.InputData = new[] { v.ToString() };
                td.Answer = new[] { formattedAns };
            }
        }

        /// <summary>
        /// Задача 3.1.12: Дана правильная 4-уг-ая призма. Найти объём многогранника A, B, C, A1, B1.
        /// </summary>
        [TaskId("3.1.12")]
        public class Task12 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                // Над треугольником ABC высоты при вершинах равны h, h и 0.
                // Его площадь равна s/2, средняя высота равна 2h/3, поэтому V = s*h/3.
                // Подбираем размеры так, чтобы произведение s*h делилось на 3.

                (int s, int h)[] variants = {
                    (6, 7), (3, 10), (5, 9), (8, 6), (4, 6),
                    (12, 5), (7, 9), (9, 6), (10, 3), (2, 15)
                };

                var (s, h) = variants[rnd.Next(variants.Length)];
                int v = s * h / 3;

                td.InputData = new[] { s.ToString(), h.ToString() };
                td.Answer = new[] { v.ToString() };
            }
        }
    }
}