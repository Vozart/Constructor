using System;
using System.Collections.Generic;
using System.Text;
using Core.Content;
using Core;


namespace Generator.Tasks.Block3
{
    /// <summary>
    /// Задачи типа 1: Параллелепипед
    /// Соответствует задачам 1.1-1.12
    /// </summary>
    internal class Type1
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
        /// Задача 3.1.2: 1.2. Диагональ куба равна d. 
        /// Найти объём куба. (9–12)
        /// </summary>
        [TaskId("3.1.2")]
        public class Task2 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;

                // Перебираем целое ребро a; тогда N = 3a^2, а V = a^3 — целые
                int[] variants = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
                int a = variants[rnd.Next(variants.Length)];
                int n = 3 * a * a;      // подкоренное число диагонали: d = √n = a√3
                int v = a * a * a;      // объём куба
                td.InputData = new[] { $"√{n}" };
                td.Answer = new[] { v.ToString() };
            }
        }
        /// <summary>
        /// Задача: 1.3. В прям/уг парал-де даны длины рёбер. 
        /// Найти площадь сечения, проходящего через три вершины 
        /// (диагональное сечение). (13–18)
        /// </summary>
        [TaskId("3.1.3")]
        public class Task3 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;

                // Пифагоровы тройки (x, y, m): x^2 + y^2 = m^2
                // (катеты основания, диагональ основания)
                (int x, int y, int m)[] pythagorean =
                {
                    (3, 4, 5),
                    (6, 8, 10),
                    (5, 12, 13),
                    (9, 12, 15),
                    (8, 15, 17),
                    (12, 16, 20),
                    (7, 24, 25),
                    (20, 21, 29),
                    (15, 20, 25),
                    (9, 40, 41),
                    (12, 35, 37),
                    (24, 32, 40),
                    (27, 36, 45),   // как в задаче 17
                    (15, 8, 17),    // как в задаче 18
                };

                var (x, y, m) = pythagorean[rnd.Next(pythagorean.Length)];

                // Третье ребро (высота) — любое целое
                int[] heights = { 4, 8, 10, 12, 21, 23, 32, 5, 6, 7, 9, 11, 15, 20 };
                int h = heights[rnd.Next(heights.Length)];

                // Случайно перемешаем x и y (это AB и AD — неважно, какой больше)
                if (rnd.Next(2) == 0) (x, y) = (y, x);

                int area = h * m;   // площадь сечения — целая

                // Формулировка как в задаче: сечение через A, A1, C (или аналог)
                td.InputData = new[] { $"AB={x}, AD={y}, AA1={h}" };
                td.Answer = new[] { area.ToString() };
            }
        }

        [TaskId("3.1.4")]
        public class Task4 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;

                td.InputData = new[] { "X" };
                td.Answer = new[] { "X" };
            }
        }
        [TaskId("3.1.5")]
        public class Task5 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;

                td.InputData = new[] { "X" };
                td.Answer = new[] { "X" };
            }
        }
        [TaskId("3.1.6")]
        public class Task6 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;

                td.InputData = new[] { "X" };
                td.Answer = new[] { "X" };
            }
        }
        [TaskId("3.1.7")]
        public class Task7 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;

                td.InputData = new[] { "X" };
                td.Answer = new[] { "X" };
            }
        }
        [TaskId("3.1.8")]
        public class Task8 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;

                td.InputData = new[] { "X" };
                td.Answer = new[] { "X" };
            }
        }
        [TaskId("3.1.9")]
        public class Task9 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;

                td.InputData = new[] { "X" };
                td.Answer = new[] { "X" };
            }
        }
        [TaskId("3.1.10")]
        public class Task10 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;

                td.InputData = new[] { "X" };
                td.Answer = new[] { "X" };
            }
        }
        [TaskId("3.1.11")]
        public class Task11 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;

                td.InputData = new[] { "X" };
                td.Answer = new[] { "X" };
            }
        }
        [TaskId("3.1.12")]
        public class Task12 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;

                td.InputData = new[] { "X" };
                td.Answer = new[] { "X" };
            }
        }
    }

}
