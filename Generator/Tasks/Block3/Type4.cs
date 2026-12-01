using System;
using System.Collections.Generic;
using System.Text;
using Core.Content;
using Core;
using System.Globalization;

namespace Generator.Tasks.Block3
{
    /// <summary>
    /// Задачи типа 4: Конус<br/>
    /// Соответствует задачам 4.1-4.12
    /// </summary>
    public class Type4
    {
        public static (int, int, int)[] Triples = [
            (3, 4, 5),
            (5, 12, 13),
            (6, 8, 10),
            (7, 24, 25),
            (8, 15, 17),
            (9, 12, 15),
            (9, 40, 41),
            (10, 24, 26),
            (12, 16, 20),
            (12, 35, 37),
            (14, 48, 50),
            (15, 20, 25),
            (15, 36, 39),
            (16, 30, 34),
            (18, 24, 30),
            (20, 21, 29),
            (20, 48, 52),
            (21, 28, 35),
            (24, 32, 40),
            (24, 45, 51),
            (25, 60, 65),
            (27, 36, 45)
        ];

        /// <summary>
        /// Задание 3.4.1<br/>
        /// Даны высота (h) и диаметр основания (d) конуса<br/>
        /// Найти длину образующей (l)
        /// </summary>
        /// <remarks>
        /// l^2 = h^2 + (d/2)^2<br/>
        /// Вход: два целых числа h, d<br/>
        /// Выход: целое число l<br/>
        /// </remarks>
        [TaskId("3.4.1")]
        public class Task1 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                int h, r, l;
                (h, r, l) = Triples[rnd.Next(Triples.Length)];
                if (rnd.Next(2) == 1) (h, r) = (r, h);

                int d = 2 * r;

                td.InputData = new[] { h.ToString(), d.ToString() };
                td.Answer = new[] { l.ToString() };
            }
        }
        /// <summary>
        /// Задание 3.4.2<br/>
        /// Даны высота (h) и длина образующей (l) конуса<br/>
        /// Найти диаметр основания (d)
        /// </summary>
        /// <remarks>
        /// l^2 = h^2 + (d/2)^2<br/>
        /// Вход: два целых числа h, l<br/>
        /// Выход: целое число d<br/>
        /// </remarks>
        [TaskId("3.4.2")]
        public class Task2 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                int h, r, l;
                (h, r, l) = Triples[rnd.Next(Triples.Length)];
                if (rnd.Next(2) == 1) (h, r) = (r, h);

                int d = 2 * r;

                td.InputData = new[] { h.ToString(), l.ToString() };
                td.Answer = new[] { d.ToString() };
            }
        }
        /// <summary>
        /// Задание 3.4.3<br/>
        /// Даны диаметр основания (d) и длина образующей (l) конуса<br/>
        /// Найти высоту (h)
        /// </summary>
        /// <remarks>
        /// l^2 = h^2 + (d/2)^2<br/>
        /// Вход: два целых числа d, l<br/>
        /// Выход: целое число h<br/>
        /// </remarks>
        [TaskId("3.4.3")]
        public class Task3 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                int h, r, l;
                (h, r, l) = Triples[rnd.Next(Triples.Length)];
                if (rnd.Next(2) == 1) (h, r) = (r, h);

                int d = 2 * r;

                td.InputData = new[] { d.ToString(), l.ToString() };
                td.Answer = new[] { h.ToString() };
            }
        }
        /// <summary>
        /// Задание 3.4.4<br/>
        /// Даны диаметр основания (d) и длина образующей (l) конуса<br/>
        /// Найти площадь осевого сечения (s)
        /// </summary>
        /// <remarks>
        /// l^2 = h^2 + (d/2)^2<br/>
        /// s = dh/2 = rh<br/>
        /// Вход: два целых числа d, l<br/>
        /// Выход: целое число s<br/>
        /// </remarks>
        [TaskId("3.4.4")]
        public class Task4 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                int h, r, l;
                (h, r, l) = Triples[rnd.Next(Triples.Length)];
                if (rnd.Next(2) == 1) (h, r) = (r, h);

                int d = 2 * r;
                int s = r * h;

                td.InputData = new[] { d.ToString(), l.ToString() };
                td.Answer = new[] { s.ToString() };
            }
        }
        /// <summary>
        /// Задание 3.4.5<br/>
        /// Даны высота (h) и длина образующей (l) конуса<br/>
        /// Найти площадь осевого сечения (s)
        /// </summary>
        /// <remarks>
        /// l^2 = h^2 + (d/2)^2<br/>
        /// s = dh/2 = rh<br/>
        /// Вход: два целых числа h, l<br/>
        /// Выход: целое число s<br/>
        /// </remarks>
        [TaskId("3.4.5")]
        public class Task5 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                int h, r, l;
                (h, r, l) = Triples[rnd.Next(Triples.Length)];
                if (rnd.Next(2) == 1) (h, r) = (r, h);

                int d = 2 * r;
                int s = r * h;

                td.InputData = new[] { h.ToString(), l.ToString() };
                td.Answer = new[] { s.ToString() };
            }
        }
        /// <summary>
        /// Задание 3.4.6<br/>
        /// Даны высота (h) и площадь основания (s0) конуса<br/>
        /// Найти площадь осевого сечения (s)
        /// </summary>
        /// <remarks>
        /// s0 = πr^2 => r = √(s0/π)<br/>
        /// s = dh/2 = rh<br/>
        /// Вход: целое число h и целое число, домноженное на π, s0<br/>
        /// Выход: целое число s<br/>
        /// </remarks>
        [TaskId("3.4.6")]
        public class Task6 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                int r = rnd.Next(2, 8);
                int h = rnd.Next(3, 11);

                int s = r * h;

                td.InputData = new[] { $"{r * r}π", h.ToString() };
                td.Answer = new[] { s.ToString() };
            }
        }
        /// <summary>
        /// Задание 3.4.7<br/>
        /// Даны площадь основания (s0) и части высоты (h1, h2, считая от вершины) конуса<br/>
        /// Найти площадь сечения (s), параллельного основанию и делящего высоту на h1, h2
        /// </summary>
        /// <remarks>
        /// s / s0 = (r / r0)^2 = (h / h0)^2 = (h1 / (h1 + h2))^2<br/>
        /// Вход: три целых числа s0, h1, h2<br/>
        /// Выход: целое число s<br/>
        /// </remarks>
        [TaskId("3.4.7")]
        public class Task7 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                int k = rnd.Next(2, 10); // k = (h1 + h2) / h1 => s = s0 / k^2
                int h1 = rnd.Next(2, 7);
                int s = rnd.Next(5, 25);

                int h2 = h1 * (k - 1);
                int s0 = s * k * k;

                td.InputData = new[] { s0.ToString(), h1.ToString(), h2.ToString() };
                td.Answer = new[] { s.ToString() };
            }
        }
        /// <summary>
        /// Задание 3.4.8<br/>
        /// Дан множитель (k0) радиуса основания конуса<br/>
        /// Найти множитель (k) объема
        /// </summary>
        /// <remarks>
        /// v = (πhr^2)/3 ~ r^2 => k = v / v0 = (r / r0)^2 = k0^2<br/>
        /// Вход: целое число k0<br/>
        /// Выход: целое число k<br/>
        /// </remarks>
        [TaskId("3.4.8")]
        public class Task8 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                int k0 = rnd.Next(3, 10);

                int k = k0 * k0;

                td.InputData = new[] { k0.ToString() };
                td.Answer = new[] { k.ToString() };
            }
        }
        /// <summary>
        /// Задание 3.4.9<br/>
        /// Дан делитель (k0) высоты конуса<br/>
        /// Найти делитель (k) объема
        /// </summary>
        /// <remarks>
        /// v = (πhr^2)/3 ~ h => k = v / v0 = h / h0 = k0<br/>
        /// Вход: целое число k0<br/>
        /// Выход: целое число k<br/>
        /// </remarks>
        [TaskId("3.4.9")]
        public class Task9 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                int k = rnd.Next(3, 10);

                td.InputData = new[] { k.ToString() };
                td.Answer = new[] { k.ToString() };
            }
        }
        /// <summary>
        /// Задание 3.4.10<br/>
        /// Даны часть высоты (k как отношение высот отсеченного конуса и изначального) конуса и объем отсеченного конуса (v0)<br/>
        /// Найти оставшийся объем конуса (v)
        /// </summary>
        /// <remarks>
        /// k = h / h0 => k^3 = v0 / (v0 + v) => v = v0 (1/k^3 - 1)<br/>
        /// Вход: целое число v0 и простая дробь num/den, где num,den - целые<br/>
        /// Выход: целое число v<br/>
        /// </remarks>
        [TaskId("3.4.10")]
        public class Task10 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                (int num, int den)[] fracs = [(1, 2), (1, 3), (2, 3), (1, 4), (3, 4)]; // Варианты для k = num / den
                (int num, int den) k = fracs[rnd.Next(fracs.Length)]; // Выбор k
                int _v0 = rnd.Next(1, 200 / (k.num * k.num * k.num)); // База

                int v0 = _v0 * k.num * k.num * k.num; // По формуле v0 делится на num^3 для цельности
                int v = _v0 * k.den * k.den * k.den - v0;

                td.InputData = new[] { $"{k.num}/{k.den}", v0.ToString() };
                td.Answer = new[] { v.ToString() };
            }
        }
        /// <summary>
        /// Задание 3.4.11<br/>
        /// Даны объем конуса (v0) и отношение (1:n), в котором плоскость, параллельная основанию конуса, делит высоту<br/>
        /// Найти объем (v) части конуса при основании
        /// </summary>
        /// <remarks>
        /// (v0 - v) / v0 = k^3 = 1/(n + 1)^3 => v = v0 (1 - 1/(n + 1)^3)<br/>
        /// Вход: целое число v0 и отношение 1:n, где n - целое<br/>
        /// Выход: целое число v<br/>
        /// </remarks>
        [TaskId("3.4.11")]
        public class Task11 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                int n = rnd.Next(1, 7);
                int _v0 = rnd.Next(1, 500 / ((n + 1) * (n + 1) * (n + 1))); // Объем отсеченного конуса

                int v0 = _v0 * (n + 1) * (n + 1) * (n + 1);
                int v = v0 - _v0;

                td.InputData = new[] { $"1:{n}", v0.ToString() };
                td.Answer = new[] { v.ToString() };
            }
        }
        /// <summary>
        /// Задание 3.4.12<br/>
        /// Даны площадь полной поверхности конуса (s0) и отношение (a:b), в котором плоскость, параллельная основанию конуса, делит высоту<br/>
        /// Найти площадь полной поверхности отсеченного конуса (s)
        /// </summary>
        /// <remarks>
        /// s = s0 * k^2 = s0 * (a / (a + b))^2<br/>
        /// Вход: целое число s0 и отношение a:b, где a,b - целые<br/>
        /// Выход: целое число s<br/>
        /// </remarks>
        [TaskId("3.4.12")]
        public class Task12 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                (int a, int b)[] proportions = [(1, 2), (2, 1), (1, 3), (3, 1), (1, 4), (2, 3), (3, 2), (4, 1), (1, 5), (5, 1)];
                (int a, int b) = proportions[rnd.Next(proportions.Length)];
                int _s = rnd.Next(5, 15); // База

                int s = _s * a * a;
                int s0 = _s * (a + b) * (a + b);

                td.InputData = new[] { s0.ToString(), $"{a}:{b}" };
                td.Answer = new[] { s.ToString() };
            }
        }
    }
}
