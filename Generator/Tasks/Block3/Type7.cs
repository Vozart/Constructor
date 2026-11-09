using System;
using System.Collections.Generic;
using System.Text;
using Core.Content;
using Core;

namespace Generator.Tasks.Block3
{
    internal class Type7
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
                    ("2", "32"), ("4", "512"), ("3", "216"), ("5", "1000"), ("1.5", "27")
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
                    ("10", "9", "2/π", "45.5"),   // c=13.45 (не целое). 
                    ("1", "8", "6/π", "24.375"),  // c=8.06 (не целое).
                    ("20", "21", "4/π", "168.2"), // c=29. V = 29^2/4 * 4/π * π = 841. (Ой, π сократится). 
                    ("7", "24", "8/π", "400"),    // c=25. V = 625/4 * 8/π * π = 1250. (Не 400).
                    ("3", "4", "10/π", "62.5"),   // c=5. V = 25/4 * 10/π * π = 62.5. (Не целое).
                };
                // Лучше подобрать так, чтобы ответ был целым.
                // c^2/4 * h = V. Если c=10 (катеты 6,8), h=4, V = 100/4 * 4 = 100.
                // Тогда ответ будет 100π? Нет, если h=4/π, то V = 100.
                (string a, string b, string h, string v)[] good = {
                    ("6", "8", "4/π", "100"),
                    ("5", "12", "2/π", "84.5"), // c=13, V = 169/4 * 2/π * π = 84.5
                    ("8", "15", "4/π", "289"),
                    ("9", "12", "2/π", "112.5"),
                    ("20", "21", "4/π", "841")
                };

                var (ka, kb, kh, kv) = good[rnd.Next(good.Length)];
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