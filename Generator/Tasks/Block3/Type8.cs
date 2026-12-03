using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Core.Content;
using Core;
using System.Runtime.Intrinsics.X86;

namespace Generator.Tasks.Block3
{
    /// <summary>
    /// Задачи типа 8: Вписанная и описанная сфера<br/>
    /// Соответствует задачам 8.1-8.11
    /// </summary>
    public class Type8
    {
        /// <summary>
        /// Задание 3.8.1<br/>
        /// Дано ребро куба (a)<br/>
        /// Найти объем (v) вписанного шара, делённый на π
        /// </summary>
        /// <remarks>
        /// v = d^3 / 6; d = a<br/>
        /// Вход: целое число a<br/>
        /// Выход: вещественное число v (не более 1 знака после точки)<br/>
        /// </remarks>
        [TaskId("3.8.1")]
        public class Task1 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                int a = rnd.Next(1, 7) * 3;

                decimal v = a * a * a / 6m;

                td.InputData = new[] { a.ToString() };
                td.Answer = new[] { v.ToString(CultureInfo.InvariantCulture) };
            }
        }
        /// <summary>
        /// Задание 3.8.2<br/>
        /// Дан радиус сферы (r)<br/>
        /// Найти объем (v) описанного куба
        /// </summary>
        /// <remarks>
        /// v = a^3; a = 2 * r<br/>
        /// Вход: целое число r<br/>
        /// Выход: целое число v<br/>
        /// </remarks>
        [TaskId("3.8.2")]
        public class Task2 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                int r = rnd.Next(2, 7);

                int v = 8 * r * r * r;

                td.InputData = new[] { r.ToString() };
                td.Answer = new[] { v.ToString() };
            }
        }
        /// <summary>
        /// Задание 3.8.3<br/>
        /// Дан радиус сферы (r)<br/>
        /// Найти объем (v) описанного прямоугольного параллелепипеда
        /// </summary>
        /// <remarks>
        /// v = a^3; a = 2 * r<br/>
        /// Вход: целое число r<br/>
        /// Выход: целое число v<br/>
        /// </remarks>
        [TaskId("3.8.3")]
        public class Task3 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                int r = rnd.Next(7, 20);

                int v = 8 * r * r * r;

                td.InputData = new[] { r.ToString() };
                td.Answer = new[] { v.ToString() };
            }
        }
        /// <summary>
        /// Задание 3.8.4<br/>
        /// Дана площадь поверхности шара (s0)<br/>
        /// Найти площадь полной поверхности описанного цилиндра (s)
        /// </summary>
        /// <remarks>
        /// s0 = 4πr^2; s = 2πr^2 + 4πr^2 => s = 3/2 s0<br/>
        /// Вход: целое число s0<br/>
        /// Выход: целое число s<br/>
        /// </remarks>
        [TaskId("3.8.4")]
        public class Task4 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                int s0 = rnd.Next(10, 30) * 2;

                int s = s0 * 3 / 2;

                td.InputData = new[] { s0.ToString() };
                td.Answer = new[] { s.ToString() };
            }
        }
        /// <summary>
        /// Задание 3.8.5<br/>
        /// Дана площадь полной поверхности цилиндра (s0)<br/>
        /// Найти площадь поверхности вписанного шара (s)
        /// </summary>
        /// <remarks>
        /// s0 = 3/2 s<br/>
        /// Вход: целое число s0<br/>
        /// Выход: целое число s<br/>
        /// </remarks>
        [TaskId("3.8.5")]
        public class Task5 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                int s = rnd.Next(10, 30) * 2;

                int s0 = s * 3 / 2;

                td.InputData = new[] { s0.ToString() };
                td.Answer = new[] { s.ToString() };
            }
        }
        /// <summary>
        /// Задание 3.8.6<br/>
        /// Дан объём шара (v0)<br/>
        /// Найти объём описанного цилиндра (v)
        /// </summary>
        /// <remarks>
        /// v0 = 4/3 πr^3; v = 2πr^3 => v = 3/2 v0<br/>
        /// Вход: целое число v0<br/>
        /// Выход: целое число v<br/>
        /// </remarks>
        [TaskId("3.8.6")]
        public class Task6 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                int v0 = rnd.Next(9, 34) * 2;

                int v = v0 * 3 / 2;

                td.InputData = new[] { v0.ToString() };
                td.Answer = new[] { v.ToString() };
            }
        }
        /// <summary>
        /// Задание 3.8.7<br/>
        /// Дан объём цилиндра (v0)<br/>
        /// Найти объём вписанного шара (v)
        /// </summary>
        /// <remarks>
        /// v0 = 3/2 v<br/>
        /// Вход: целое число v0<br/>
        /// Выход: целое число v<br/>
        /// </remarks>
        [TaskId("3.8.7")]
        public class Task7 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                int v = rnd.Next(9, 34) * 2;

                int v0 = v * 3 / 2;

                td.InputData = new[] { v0.ToString() };
                td.Answer = new[] { v.ToString() };
            }
        }
        /// <summary>
        /// Задание 3.8.8<br/>
        /// Дан радиус сферы (r)<br/>
        /// Найти образующую (l) прямого конуса, вписанного в сферу с центром на основании
        /// </summary>
        /// <remarks>
        /// l = r√2<br/>
        /// Вход: число r, равное целому числу, домноженному на √2<br/>
        /// Выход: целое число l<br/>
        /// </remarks>
        [TaskId("3.8.8")]
        public class Task8 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                int r0 = rnd.Next(10, 35);

                int l = r0 * 2;

                td.InputData = new[] { $"{r0}√2" };
                td.Answer = new[] { l.ToString() };
            }
        }
        /// <summary>
        /// Задание 3.8.9<br/>
        /// Дана образующая прямого конуса (l)<br/>
        /// Найти радиус (r) описанной сферы с центром на основании конуса
        /// </summary>
        /// <remarks>
        /// l = r√2<br/>
        /// Вход: число l, равное целому числу, домноженному на √2<br/>
        /// Выход: целое число r<br/>
        /// </remarks>
        [TaskId("3.8.9")]
        public class Task9 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                int r = rnd.Next(25, 95);

                td.InputData = new[] { $"{r}√2" };
                td.Answer = new[] { r.ToString() };
            }
        }
        /// <summary>
        /// Задание 3.8.10<br/>
        /// Дан объём конуса (v0)<br/>
        /// Найти объём (v) описанного шара с тем же радиусом
        /// </summary>
        /// <remarks>
        /// v = 4v0<br/>
        /// Вход: целое число v0<br/>
        /// Выход: целое число v<br/>
        /// </remarks>
        [TaskId("3.8.10")]
        public class Task10 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                int v0 = rnd.Next(10, 51);

                int v = 4 * v0;

                td.InputData = new[] { v0.ToString() };
                td.Answer = new[] { v.ToString() };
            }
        }
        /// <summary>
        /// Задание 3.8.11<br/>
        /// Дан объём шара (v0)<br/>
        /// Найти объём (v) вписанного конуса с тем же радиусом
        /// </summary>
        /// <remarks>
        /// v0 = 4v<br/>
        /// Вход: целое число v0<br/>
        /// Выход: целое число v<br/>
        /// </remarks>
        [TaskId("3.8.11")]
        public class Task11 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                int v = rnd.Next(10, 51);

                int v0 = 4 * v;

                td.InputData = new[] { v0.ToString() };
                td.Answer = new[] { v.ToString() };
            }
        }

    }
}
