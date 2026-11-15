using System;
using System.Collections.Generic;
using System.Text;
using Core.Content;
using Core;

namespace Generator.Tasks.Block3
{
    public class Type7
    {
        /// <summary>
        /// 3.7.1: Прямоугольный параллелепипед описан около цилиндра, радиус и высота равны r. Найти объём параллелепипеда.
        /// </summary>
        [TaskId("3.7.1")]
        public class Task1 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                (string r, string v)[] variants = {
                    ("2", "32"), ("4", "256"), ("3", "108"), ("5", "500"), ("1.5", "13.5")
                };

                var (r, v) = variants[rnd.Next(variants.Length)];
                td.InputData = new[] { r };
                td.Answer = new[] { v };
            }
        }

        /// <summary>
        /// 3.7.2: Цилиндр вписан в прямоугольный параллелепипед. Радиус и высота равны r. Найти объём параллелепипеда.
        /// </summary>
        [TaskId("3.7.2")]
        public class Task2 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                (string r, string v)[] variants = {
                    ("1.5", "13.5"), ("2.5", "62.5"), ("2", "32"), ("3", "108"), ("4", "256")
                };

                var (r, v) = variants[rnd.Next(variants.Length)];
                td.InputData = new[] { r };
                td.Answer = new[] { v };
            }
        }

        /// <summary>
        /// 3.7.3: Параллелепипед описан около цилиндра. Радиус r, объём параллелепипеда V. Найти высоту цилиндра.
        /// </summary>
        [TaskId("3.7.3")]
        public class Task3 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                (string r, string v, string h)[] variants = {
                    ("3", "36", "1"), ("4", "96", "1.5"), ("12", "115.2", "0.2"), ("8", "102.4", "0.4"), ("2", "48", "3")
                };

                var (r, v, h) = variants[rnd.Next(variants.Length)];
                td.InputData = new[] { r, v };
                td.Answer = new[] { h };
            }
        }

        /// <summary>
        /// 3.7.4: В основании прямой призмы прямоугольный треугольник с катетами a и b, боковое ребро h. Найти объём описанного цилиндра.
        /// </summary>
        [TaskId("3.7.4")]
        public class Task4 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                // Радиус описанной окружности = половина гипотенузы. 
                // Для объёма цилиндра V = π * (c/2)^2 * h.
                // Подбираем пифагоровы тройки для целого c.
                (string a, string b, string h, string v)[] variants = {
                    ("6", "8", "4", "100π"),
                    ("8", "15", "4", "289π"),
                    ("20", "21", "4", "841π"),
                    ("9", "12", "4", "225π"),
                    ("5", "12", "4", "169π")
                };

                var (ka, kb, kh, kv) = variants[rnd.Next(variants.Length)];
                td.InputData = new[] { ka, kb, kh };
                td.Answer = new[] { kv };
            }
        }

        /// <summary>
        /// 3.7.5: Цилиндр и конус имеют общие основание и высоту. Объём цилиндра V. Найти объём конуса.
        /// </summary>
        [TaskId("3.7.5")]
        public class Task5 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                (string vc, string vk)[] variants = {
                    ("162", "54"), ("252", "84"), ("12", "4"), ("18", "6"), ("300", "100")
                };

                var (vc, vk) = variants[rnd.Next(variants.Length)];
                td.InputData = new[] { vc };
                td.Answer = new[] { vk };
            }
        }

        /// <summary>
        /// 3.7.6: Цилиндр и конус имеют общие основание и высоту. Объём конуса V. Найти объём цилиндра.
        /// </summary>
        [TaskId("3.7.6")]
        public class Task6 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                (string vk, string vc)[] variants = {
                    ("45", "135"), ("36", "108"), ("57", "171"), ("48", "144"), ("100", "300")
                };

                var (vk, vc) = variants[rnd.Next(variants.Length)];
                td.InputData = new[] { vk };
                td.Answer = new[] { vc };
            }
        }

        /// <summary>
        /// 3.7.7: Цилиндр и конус имеют общие основание и высоту, h=r. Площадь боковой поверхности конуса S. Найти площадь боковой поверхности цилиндра.
        /// </summary>
        [TaskId("3.7.7")]
        public class Task7 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                // S_кон = π*r*l = π*r*sqrt(2)*r = π*r^2*√2
                // S_цил = 2π*r*h = 2π*r^2
                // Отношение S_цил / S_кон = 2 / √2 = √2.
                // Значит S_цил = S_кон * √2.
                (string sk, string sc)[] variants = {
                    ("3√2", "6"), ("7√2", "14"), ("9√2", "18"), ("6√2", "12"), ("5√2", "10")
                };

                var (sk, sc) = variants[rnd.Next(variants.Length)];
                td.InputData = new[] { sk };
                td.Answer = new[] { sc };
            }
        }

        /// <summary>
        /// 3.7.8: Цилиндр и конус имеют общие основание и высоту, h=r. Площадь боковой поверхности цилиндра S. Найти площадь боковой поверхности конуса.
        /// </summary>
        [TaskId("3.7.8")]
        public class Task8 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                // S_кон = S_цил / √2 = S_цил * √2 / 2.
                // Чтобы ответ был красивым, подбираем S_цил кратное 2.
                (string sc, string sk)[] variants = {
                    ("10√2", "10"), ("14√2", "14"), ("18√2", "18"), ("12√2", "12"), ("8√2", "8")
                };

                var (sc, sk) = variants[rnd.Next(variants.Length)];
                td.InputData = new[] { sc };
                td.Answer = new[] { sk };
            }
        }
    }
}