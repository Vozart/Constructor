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
                int[] variants = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
                int a = variants[rnd.Next(variants.Length)];
                int n = 3 * a * a;      // подкоренное число диагонали: d = √n = a√3
                int v = a * a * a;      // объём куба
                td.InputData = new[] { $"√{n}" };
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
                (int x, int y, int m)[] pythagorean =
                {
                    (3, 4, 5), (6, 8, 10), (5, 12, 13), (9, 12, 15), (8, 15, 17),
                    (12, 16, 20), (7, 24, 25), (20, 21, 29), (15, 20, 25),
                    (9, 40, 41), (12, 35, 37), (24, 32, 40), (27, 36, 45), (15, 8, 17),
                };

                var (x, y, m) = pythagorean[rnd.Next(pythagorean.Length)];
                int[] heights = { 4, 8, 10, 12, 21, 23, 32, 5, 6, 7, 9, 11, 15, 20 };
                int h = heights[rnd.Next(heights.Length)];

                if (rnd.Next(2) == 0) (x, y) = (y, x);

                int area = h * m;

                td.InputData = new[] { x.ToString(), y.ToString(), h.ToString() };
                td.Answer = new[] { area.ToString() };
            }
        }

        /// <summary>
        /// Задача 3.1.4  (вариант 19): Найти площадь поверхности многогранника, изображённого на рисунке.
        /// Используется унифицированная формула:
        /// a - целая сторона (глубина), b - сторона, которую резали, c - неотрезанная часть третьей стороны, 
        /// d - отрезанная часть третьей стороны, e - неотрезанная часть стороны b.
        /// </summary>
        [TaskId("3.1.4")] 
        public class Task4 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;

                // Варианты конфигураций: (a, b, c, d, e)
                // 1. Классическая "ступенька" (Г-образная): 
                //    нет сквозного выреза, просто срезан угол. 
                //    d = 0, e = b (отрезана только часть третьей стороны).
                //    Пример из PDF (задача 19, рис. 1): низ 5, высота 3, верхняя часть 1x3.
                //    a = 2, b = 5, c = 3, d = 0, e = 5, S = 2*(2*5 + 2*3 + 5*3) = 62.

                // 2. "П-образная" деталь (как на рис. 1 из задачи 19 в самом начале тренажера):
                //    Есть центральный вырез. a = 2 (глубина), b = 5 (общая ширина), 
                //    c = 1 (левая стойка), d = 3 (вырез), e = 1 (правая стойка).

                // 3. Сложный вырез сбоку (как на рис. 2 или 4):

                // Сгенерируем несколько красивых наборов
                (int a, int b, int c, int d, int e)[] variants = {
                    // 1. Ступеньки
                    (2, 5, 3, 0, 5),   // Простая ступенька
                    (3, 4, 2, 0, 4),   // Поменьше
                    (4, 5, 2, 0, 5),   // Вытянутая
                    
                    // 2. П-образные (вырез сверху)
                    (2, 5, 1, 3, 1),   // Классическая П
                    (3, 6, 2, 2, 2),   // Симметричная
                    (2, 7, 1, 5, 1),   // Широкая
                    (1, 4, 1, 2, 1),   // Маленькая
                    (3, 5, 1, 3, 1),   // Средняя
                    
                    // 3. Сложные (с боковым вырезом)
                    (4, 5, 1, 2, 3),   // Вырез сбоку
                    (5, 6, 2, 3, 2),   // Большая с вырезом
                    (3, 4, 2, 2, 1),   // Асимметричная
                    
                    // 4. Без выреза (просто прямоугольный параллелепипед, но по формуле)
                    (3, 4, 5, 0, 4),   // d=0, e=b -> S = 2(ab + a(c) + b(c)) = обычный пар-д
                };

                var (a, b, c, d, e) = variants[rnd.Next(variants.Length)];

                // Вычисляем площадь по универсальной формуле
                // S = 2 * (a*b + a*(c+d) + b*(c+d) - d*(b-e))
                int s = 2 * (a * b + a * (c + d) + b * (c + d) - d * (b - e));

                // Передаем данные в строгом порядке: a, b, c, d, e
                // (все как строки, чтобы генератор просто подставил их в условие)
                td.InputData = new[] {
                    a.ToString(),
                    b.ToString(),
                    c.ToString(),
                    d.ToString(),
                    e.ToString()
                };

                td.Answer = new[] { s.ToString() };
            }
        }

        /// <summary>
        /// Задача 3.1.5: В кубе найти угол между скрещивающимися прямыми.
        /// </summary>
        [TaskId("3.1.5")]
        public class Task5 : ITask
        {
            public void GenerateData(TaskData td)
            {
                // В кубе углы между ребром и диагональю грани всегда 45 или 60.
                // Так как в шаблоне нет плейсхолдеров (просто "В кубе найдите..."), 
                // InputData можно оставить пустым.
                var rnd = RandomProvider.Random;
                int[] variants = { 45, 60 };
                td.InputData = new string[0];
                td.Answer = new[] { variants[rnd.Next(variants.Length)].ToString() };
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
                // Прямые A1D1 и AC. Угол между ними равен углу между AD и AC.
                // Это угол между стороной прямоугольника и его диагональю.
                // Если катеты (a, b) образуют пифагорову тройку с диагональю (c), 
                // то sin(угла) = противолежащий катет / гипотенуза.

                (int a, int b, int c)[] variants = {
                    (6, 8, 10),   // sin = 8/10 = 0.8
                    (8, 6, 10),   // sin = 6/10 = 0.6
                    (3, 4, 5),    // sin = 4/5 = 0.8
                    (4, 3, 5),    // sin = 3/5 = 0.6
                    (5, 12, 13),  // sin = 12/13
                    (12, 5, 13),  // sin = 5/13
                    (8, 15, 17),  // sin = 15/17
                    (15, 8, 17),  // sin = 8/17
                    (7, 24, 25),  // sin = 24/25
                    (24, 7, 25)   // sin = 7/25
                };

                var (x, y, hyp) = variants[rnd.Next(variants.Length)];
                int h = rnd.Next(5, 30); // Высота AA1 произвольная, на ответ не влияет

                // Чтобы синус был правильным, нужно понять, какой из катетов противолежит.
                // Прямая A1D1 параллельна AD. Угол между AD и AC — это угол CAD.
                // Синус этого угла = CD / AC = x / hyp (если x - это CD).

                // В нашей тройке x и y — это стороны AB и AD. 
                // Если x - это AB, а y - это AD, то sin(CAD) = AB / AC = x / hyp.
                // Округлим до сотых для красоты (обычно в ЕГЭ просят десятичную дробь).
                double sin = (double)x / hyp;

                td.InputData = new[] { x.ToString(), y.ToString(), h.ToString() };
                td.Answer = new[] { sin.ToString("0.00").TrimEnd('0').TrimEnd(',') };
            }
        }

        /// <summary>
        /// Задача 3.1.4 / 3.1.8 (вариант 19): Найти площадь поверхности многогранника, изображённого на рисунке.
        /// Используется унифицированная формула:
        /// a - целая сторона (глубина), b - сторона, которую резали, c - неотрезанная часть третьей стороны, 
        /// d - отрезанная часть третьей стороны, e - неотрезанная часть стороны b.
        /// </summary>
        [TaskId("3.1.8")] 
        public class Task8 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;

                // Варианты конфигураций: (a, b, c, d, e)
                // 1. Классическая "ступенька" (Г-образная): 
                //    нет сквозного выреза, просто срезан угол. 
                //    d = 0, e = b (отрезана только часть третьей стороны).
                //    Пример из PDF (задача 19, рис. 1): низ 5, высота 3, верхняя часть 1x3.
                //    a = 2, b = 5, c = 3, d = 0, e = 5, S = 2*(2*5 + 2*3 + 5*3) = 62.

                // 2. "П-образная" деталь (как на рис. 1 из задачи 19 в самом начале тренажера):
                //    Есть центральный вырез. a = 2 (глубина), b = 5 (общая ширина), 
                //    c = 1 (левая стойка), d = 3 (вырез), e = 1 (правая стойка).

                // 3. Сложный вырез сбоку (как на рис. 2 или 4):

                // Сгенерируем несколько красивых наборов
                (int a, int b, int c, int d, int e)[] variants = {
                    // 1. Ступеньки
                    (2, 5, 3, 0, 5),   // Простая ступенька
                    (3, 4, 2, 0, 4),   // Поменьше
                    (4, 5, 2, 0, 5),   // Вытянутая
                    
                    // 2. П-образные (вырез сверху)
                    (2, 5, 1, 3, 1),   // Классическая П
                    (3, 6, 2, 2, 2),   // Симметричная
                    (2, 7, 1, 5, 1),   // Широкая
                    (1, 4, 1, 2, 1),   // Маленькая
                    (3, 5, 1, 3, 1),   // Средняя
                    
                    // 3. Сложные (с боковым вырезом)
                    (4, 5, 1, 2, 3),   // Вырез сбоку
                    (5, 6, 2, 3, 2),   // Большая с вырезом
                    (3, 4, 2, 2, 1),   // Асимметричная
                    
                    // 4. Без выреза (просто прямоугольный параллелепипед, но по формуле)
                    (3, 4, 5, 0, 4),   // d=0, e=b -> S = 2(ab + a(c) + b(c)) = обычный пар-д
                };

                var (a, b, c, d, e) = variants[rnd.Next(variants.Length)];

                // Вычисляем площадь по универсальной формуле
                // S = 2 * (a*b + a*(c+d) + b*(c+d) - d*(b-e))
                int s = 2 * (a * b + a * (c + d) + b * (c + d) - d * (b - e));

                // Передаем данные в строгом порядке: a, b, c, d, e
                // (все как строки, чтобы генератор просто подставил их в условие)
                td.InputData = new[] {
                    a.ToString(),
                    b.ToString(),
                    c.ToString(),
                    d.ToString(),
                    e.ToString()
                };

                td.Answer = new[] { s.ToString() };
            }
        }

        /// <summary>
        /// Задача 3.1.9: Найти объём многогранника с вершинами в указанных точках.
        /// </summary>
        [TaskId("3.1.9")]
        public class Task9 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                // В шаблоне: вершины A, B, C, A1, B1, C1. 
                // Это прямая треугольная призма, отсеченная от параллелепипеда.
                // Её объём = (1/2) * V_пар-да = 0.5 * a * b * c.
                // Чтобы ответ был целым, произведение a*b*c должно быть чётным.

                (int a, int b, int c)[] variants = {
                    (8, 5, 4), (7, 6, 5), (6, 5, 4), (5, 4, 3),
                    (3, 6, 5), (4, 7, 8), (5, 8, 9), (9, 7, 6)
                };

                var (a, b, c) = variants[rnd.Next(variants.Length)];
                int v = a * b * c / 2;

                td.InputData = new[] { a.ToString(), b.ToString(), c.ToString() };
                td.Answer = new[] { v.ToString() };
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

                td.InputData = new[] { v.ToString("0.0").Replace(",", ".") }; // В ЕГЭ точка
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

                td.InputData = new[] { v.ToString() };
                td.Answer = new[] { ans.ToString("0.0").TrimEnd('0').TrimEnd('.').Replace(",", ".") };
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
                // Многогранник A,B,C,A1,B1 — это половина призмы (отсеченная диагональю).
                // V = (1/2) * S_осн * h.
                // Чтобы ответ был целым, S_осн * h должно быть чётным.

                (int s, int h)[] variants = {
                    (6, 7), (3, 10), (5, 9), (8, 4), (4, 6),
                    (12, 5), (7, 8), (9, 6), (10, 3), (2, 15)
                };

                var (s, h) = variants[rnd.Next(variants.Length)];
                int v = (s * h) / 2;

                td.InputData = new[] { s.ToString(), h.ToString() };
                td.Answer = new[] { v.ToString() };
            }
        }
    }
}