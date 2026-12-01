using System;
using System.Collections.Generic;
using System.Text;
using Core.Content;
using Core;

namespace Generator.Tasks.Block3
{
    /// <summary>
    /// Задачи типа 6: Шар<br/>
    /// Соответствует задачам 6.1-6.4
    /// </summary>
    internal class Type6
    {
        /// <summary>
        /// Задание 3.6.1<br/>
        /// Дана площадь (s0) сечения, содержащего центр шара<br/>
        /// Найти площадь поверхности (s) шара
        /// </summary>
        /// <remarks>
        /// s = 4πr^2 = 4s0<br/>
        /// Вход: целое число s0<br/>
        /// Выход: целое число s<br/>
        /// </remarks>
        [TaskId("3.6.1")]
        public class Task1 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                int s0 = rnd.Next(10, 41);

                int s = 4 * s0;

                td.InputData = new[] { s0.ToString() };
                td.Answer = new[] { s.ToString() };
            }
        }
        /// <summary>
        /// Задание 3.6.2<br/>
        /// Даны радиусы двух шаров (r1, r2)<br/>
        /// Найти радиус (r) шара, площадь поверхности которого равна сумме площадей поверхностей первых двух
        /// </summary>
        /// <remarks>
        /// 4πr^2 = 4πr1^2 + 4πr2^2 => r^2 = r1^2 + r2^2<br/>
        /// Вход: два целых числа r1, r2<br/>
        /// Выход: целое число r<br/>
        /// </remarks>
        [TaskId("3.6.2")]
        public class Task2 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                // Attention! Надо бы Triples вынести куда-нибудь
                (int r1, int r2, int r) = Type4.Triples[rnd.Next(Type4.Triples.Length)];

                if (rnd.Next(2) == 1) (r1, r2) = (r2, r1);

                td.InputData = new[] { r1.ToString(), r2.ToString() };
                td.Answer = new[] { r.ToString() };
            }
        }
        /// <summary>
        /// Задание 3.6.3<br/>
        /// Дан коэффициент пропорциональности радиусов двух шаров (k0)<br/>
        /// Найти коэффициент пропорциональности площадей поверхностей этих шаров (k)
        /// </summary>
        /// <remarks>
        /// k0 = r / r0 => k = s / s0 = 4πr^2 / 4πr0^2 = k0^2<br/>
        /// Вход: целое число k0<br/>
        /// Выход: целое число k<br/>
        /// </remarks>
        [TaskId("3.6.3")]
        public class Task3 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                int k0 = rnd.Next(2, 12);

                int k = k0 * k0;

                td.InputData = new[] { k0.ToString() };
                td.Answer = new[] { k.ToString() };
            }
        }
        /// <summary>
        /// Задание 3.6.3<br/>
        /// Дан коэффициент пропорциональности радиусов двух шаров (k0)<br/>
        /// Найти коэффициент пропорциональности объемов этих шаров (k)
        /// </summary>
        /// <remarks>
        /// k0 = r / r0 => k = v / v0 = 4/3*πr^3 / 4/3*πr0^3 = k0^3<br/>
        /// Вход: целое число k0<br/>
        /// Выход: целое число k<br/>
        /// </remarks>
        [TaskId("3.6.4")]
        public class Task4 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                int k0 = rnd.Next(2, 12);

                int k = k0 * k0 * k0;

                td.InputData = new[] { k0.ToString() };
                td.Answer = new[] { k.ToString() };
            }
        }

    }
}
