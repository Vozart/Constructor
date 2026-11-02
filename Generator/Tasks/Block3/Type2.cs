using System;
using System.Collections.Generic;
using System.Text;
using Core.Content;
using Core;

namespace Generator.Tasks.Block3
{
    /// <summary>
    /// Задачи типа 2: Призма<br/>
    /// Соответствует задачам 2.1-2.10
    /// </summary>
    internal class Type2
    {
        /// <summary>
        /// Задание 3.2.1<br/>
        /// Даны катеты основания (a, b) и боковая сторона (h) прямой треугольной призмы<br/>
        /// Найти объем (v)
        /// </summary>
        /// <remarks>
        /// v = Sh = abh/2<br/>
        /// Вход: три целых числа a, b, h<br/>
        /// Выход: целое число v<br/>
        /// </remarks>
        [TaskId("3.2.1")]
        public class Task1 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                int a = rnd.Next(2, 11);
                int b = rnd.Next(2, 11);
                int h = rnd.Next(4, 13);

                // Для целого v необходимо, чтобы произведение abh делилось на 2
                if (a * b * h % 2 == 1) h++;
                int v = a * b * h / 2;

                td.InputData = new[] { a.ToString(), b.ToString(), h.ToString() };
                td.Answer = new[] { v.ToString() };
            }
        }
        /// <summary>
        /// Задание 3.2.2<br/>
        /// Даны катеты основания (a, b) и объем (v) прямой треугольной призмы<br/>
        /// Найти боковую сторону (h)
        /// </summary>
        /// <remarks>
        /// v = Sh = abh/2 => h = 2v/ab<br/>
        /// Вход: три целых числа a, b, v<br/>
        /// Выход: целое число h<br/>
        /// </remarks>
        [TaskId("3.2.2")]
        public class Task2 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                int a = rnd.Next(2, 11);
                int b = rnd.Next(2, 11);
                int h = rnd.Next(4, 13);

                // Для целого v необходимо, чтобы произведение abh делилось на 2
                if (a * b * h % 2 == 1) h++;
                int v = a * b * h / 2;

                td.InputData = new[] { a.ToString(), b.ToString(), v.ToString() };
                td.Answer = new[] { h.ToString() };
            }
        }
        /// <summary>
        /// Задание 3.2.3<br/>
        /// Дана длина (a) всех ребер правильной треугольной призмы<br/>
        /// Найти угол (x) между боковой стороной и ??? противоположной боковой грани
        /// </summary>
        /// <remarks>
        /// ???<br/>
        /// Вход: целое число a, ???<br/>
        /// Выход: целое число x<br/>
        /// </remarks>
        [TaskId("3.2.3")]
        public class Task3 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                int a = rnd.Next(1, 11);

                int x = 45; // * (1~2)

                td.InputData = new[] { a.ToString(), "???" };
                td.Answer = new[] { x.ToString() };
            }
        }
        /// <summary>
        /// Задание 3.2.4<br/>
        /// Дана площадь (s1) боковой поверхности треугольной призмы<br/>
        /// Найти площадь (s2) боковой поверхности призмы, отсеченной плоскостью, параллельной боковому ребру и проходящей через среднюю линию основания
        /// </summary>
        /// <remarks>
        /// s2 = s1 / 2<br/>
        /// Вход: целое число s1<br/>
        /// Выход: целое число s2<br/>
        /// </remarks>
        [TaskId("3.2.4")]
        public class Task4 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                int s2 = rnd.Next(20, 50);

                int s1 = 2 * s2;

                td.InputData = new[] { s1.ToString() };
                td.Answer = new[] { s2.ToString() };
            }
        }
        /// <summary>
        /// Задание 3.2.5<br/>
        /// Дана площадь (s1) боковой поверхности призмы, отсеченной плоскостью, параллельной боковому ребру и проходящей через среднюю линию основания<br/>
        /// Найти площадь (s2) боковой поверхности треугольной призмы
        /// </summary>
        /// <remarks>
        /// s2 = 2 * s1<br/>
        /// Вход: целое число s1<br/>
        /// Выход: целое число s2<br/>
        /// </remarks>
        [TaskId("3.2.5")]
        public class Task5 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                int s1 = rnd.Next(20, 50);

                int s2 = 2 * s1;

                td.InputData = new[] { s1.ToString() };
                td.Answer = new[] { s2.ToString() };
            }
        }
        /// <summary>
        /// Задание 3.2.6<br/>
        /// Дан объем (v1) треугольной призмы<br/>
        /// Найти объем (v2) призмы, отсеченной плоскостью, параллельной боковому ребру и проходящей через среднюю линию основания
        /// </summary>
        /// <remarks>
        /// v2 = v1 / 4<br/>
        /// Вход: целое число v1<br/>
        /// Выход: целое число v2<br/>
        /// </remarks>
        [TaskId("3.2.6")]
        public class Task6 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                int v2 = rnd.Next(5, 20);

                int v1 = 4 * v2;

                td.InputData = new[] { v1.ToString() };
                td.Answer = new[] { v2.ToString() };
            }
        }
        /// <summary>
        /// Задание 3.2.7<br/>
        /// Дан объем (v1) призмы, отсеченной плоскостью, параллельной боковому ребру и проходящей через среднюю линию основания<br/>
        /// Найти объем (v2) треугольной призмы
        /// </summary>
        /// <remarks>
        /// v2 = 4 * v1<br/>
        /// Вход: целое число v1<br/>
        /// Выход: целое число v2<br/>
        /// </remarks>
        [TaskId("3.2.7")]
        public class Task7 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                int v1 = rnd.Next(5, 20);

                int v2 = 4 * v1;

                td.InputData = new[] { v1.ToString() };
                td.Answer = new[] { v2.ToString() };
            }
        }
        /// <summary>
        /// Задание 3.2.5<br/>
        /// Даны площадь основания (s) и боковая сторона (h) правильной треугольной призмы<br/>
        /// Найти объем (v) ???
        /// </summary>
        /// <remarks>
        /// v = sh * (1~2)/3<br/>
        /// Вход: два целых числа s, h, ???<br/>
        /// Выход: целое число v<br/>
        /// </remarks>
        [TaskId("3.2.8")]
        public class Task8 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                int s = rnd.Next(2, 10);
                int h = rnd.Next(2, 10) + 2 * s % 3;

                int v = s * h / 3; // * 1~2

                td.InputData = new[] { s.ToString(), h.ToString(), "???" };
                td.Answer = new[] { v.ToString() };
            }
        }
        /// <summary>
        /// Задание 3.2.9<br/>
        /// Дана длина (a) всех ребер правильной шестиугольной призмы<br/>
        /// Найти угол (x) между ???
        /// </summary>
        /// <remarks>
        /// ???<br/>
        /// Вход: целое число a, ???<br/>
        /// Выход: целое число x<br/>
        /// </remarks>
        [TaskId("3.2.9")]
        public class Task9 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                int a = rnd.Next(1, 11);

                int x = 30; // * (3~4)

                td.InputData = new[] { a.ToString(), "???" };
                td.Answer = new[] { x.ToString() };
            }
        }
        /// <summary>
        /// Задание 3.2.10<br/>
        /// Даны площадь основания (s) и боковая сторона (h) правильной шестиугольной призмы<br/>
        /// Найти объем (v) ???
        /// </summary>
        /// <remarks>
        /// ???<br/>
        /// Вход: два целых числа s, h, ???<br/>
        /// Выход: целое число v<br/>
        /// </remarks>
        [TaskId("3.2.10")]
        public class Task10 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                int s = rnd.Next(4, 13); //???
                int h = rnd.Next(2, 16); //???

                int v = s * h; // * (1/18 ~ 2/9 ~ 1/6 ~ 1/3)

                td.InputData = new[] { s.ToString(), h.ToString(), "???" };
                td.Answer = new[] { v.ToString() };
            }
        }

    }
}
