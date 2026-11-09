using System;
using System.Collections.Generic;
using System.Text;
using Core.Content;
using Core;

namespace Generator.Tasks.Block3
{
    internal class Type5
    {
        /// <summary>
        /// 3.5.1: Дана площадь боковой поверхности и высота. Найти диаметр.
        /// </summary>
        [TaskId("3.5.1")]
        public class Task1 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                // S_бок = Pi * d * h => d = S / (Pi * h)
                // Подбираем так, чтобы d было целым, а S = d * h * Pi
                (string s, string h, string d)[] variants = {
                    ("20Pi", "4", "5"),
                    ("40Pi", "10", "4"),
                    ("30Pi", "5", "6"),
                    ("35Pi", "7", "5"),
                    ("60Pi", "6", "10"),
                    ("50Pi", "10", "5")
                };

                var (s, h, d) = variants[rnd.Next(variants.Length)];

                td.InputData = new[] { s, h };
                td.Answer = new[] { d };
            }
        }

        /// <summary>
        /// 3.5.2: Дана площадь боковой поверхности и диаметр. Найти высоту.
        /// </summary>
        [TaskId("3.5.2")]
        public class Task2 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                // S_бок = Pi * d * h => h = S / (Pi * d)
                (string s, string d, string h)[] variants = {
                    ("12Pi", "6", "2"),
                    ("24Pi", "8", "3"),
                    ("21Pi", "3", "7"),
                    ("16Pi", "4", "4"),
                    ("30Pi", "5", "6"),
                    ("36Pi", "9", "4")
                };

                var (s, d, h) = variants[rnd.Next(variants.Length)];

                td.InputData = new[] { s, d };
                td.Answer = new[] { h };
            }
        }

        /// <summary>
        /// 3.5.3: Дан объём воды, начальный уровень, уровень поднялся на dh. Найти объём детали.
        /// </summary>
        [TaskId("3.5.3")]
        public class Task3 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                // V = S_осн * H_нач => S_осн = V / H_нач
                // V_детали = S_осн * dh = V * dh / H_нач
                // Подбираем красивые варианты
                (string v, string h0, string dh, string vdet)[] variants = {
                    ("2800", "16", "13", "2275"),
                    ("1200", "12", "10", "1000"),
                    ("1000", "8", "3", "375"),
                    ("2000", "20", "4", "400"),
                    ("1500", "10", "2", "300"),
                    ("2400", "12", "5", "1000")
                };

                var (v, h0, dh, vdet) = variants[rnd.Next(variants.Length)];

                td.InputData = new[] { v, h0, dh };
                td.Answer = new[] { vdet };
            }
        }

        /// <summary>
        /// 3.5.4: Дан объём воды, уровень увеличился в k раз. Найти объём детали.
        /// </summary>
        [TaskId("3.5.4")]
        public class Task4 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                // V_детали = V * (k - 1)
                (string v, string k, string vdet)[] variants = {
                    ("500", "1.2", "100"),
                    ("700", "1.4", "280"),
                    ("400", "1.5", "200"),
                    ("800", "1.25", "200"),
                    ("1200", "1.5", "600"),
                    ("1000", "1.3", "300")
                };

                var (v, k, vdet) = variants[rnd.Next(variants.Length)];

                td.InputData = new[] { v, k };
                td.Answer = new[] { vdet };
            }
        }

        /// <summary>
        /// 3.5.5: Уровень h0, перелили в сосуд с диаметром в k раз больше. Найти новый уровень.
        /// </summary>
        [TaskId("3.5.5")]
        public class Task5 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                // V = const, S_осн ~ d^2. Новый уровень h = h0 / k^2
                // Подбираем так, чтобы h было целым или красивой дробью
                (string h0, string k, string h)[] variants = {
                    ("112", "4", "7"),
                    ("147", "7", "3"),
                    ("405", "9", "5"),
                    ("150", "5", "6"),
                    ("180", "6", "5"),
                    ("200", "10", "2")
                };

                var (h0, k, h) = variants[rnd.Next(variants.Length)];

                td.InputData = new[] { h0, k };
                td.Answer = new[] { h };
            }
        }

        /// <summary>
        /// 3.5.6: Уровень h0, перелили в сосуд с диаметром в k раз меньше. Найти новый уровень.
        /// </summary>
        [TaskId("3.5.6")]
        public class Task6 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                // h = h0 * k^2
                (string h0, string k, string h)[] variants = {
                    ("2", "6", "72"),
                    ("5", "3", "45"),
                    ("6", "5", "150"),
                    ("3", "4", "48"),
                    ("4", "2", "16"),
                    ("1", "10", "100")
                };

                var (h0, k, h) = variants[rnd.Next(variants.Length)];

                td.InputData = new[] { h0, k };
                td.Answer = new[] { h };
            }
        }

        /// <summary>
        /// 3.5.7: Дано два цилиндра. V1 известен, у второго высота в k раз меньше, радиус в m раз больше.
        /// </summary>
        [TaskId("3.5.7")]
        public class Task7 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                // V = Pi r^2 h => V2/V1 = (m^2) / k
                (string v1, string k, string m, string v2)[] variants = {
                    ("15", "3", "2", "20"),
                    ("20", "4", "3", "45"),
                    ("18", "3", "3", "54"),
                    ("16", "2", "2", "32"),
                    ("24", "6", "3", "36"),
                    ("30", "5", "2", "24")
                };

                var (v1, k, m, v2) = variants[rnd.Next(variants.Length)];

                td.InputData = new[] { v1, k, m };
                td.Answer = new[] { v2 };
            }
        }

        /// <summary>
        /// 3.5.8: Две кружки. Первая выше в n раз, вторая шире в m раз. Найти отношение объёмов V2/V1.
        /// </summary>
        [TaskId("3.5.8")]
        public class Task8 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                // V = Pi r^2 h. Пусть h1 = n * h2, r2 = m * r1.
                // V2/V1 = (r2/r1)^2 * (h2/h1) = m^2 / n.
                // В шаблоне 3.5.8 сказано: "Первая кружка вдвое выше второй (n=2), зато вторая в {0} раза шире".
                // Значит передаем m, ответ = m^2 / 2.
                (string m, string ratio)[] variants = {
                    ("3", "4.5"),
                    ("4", "8"),
                    ("1.5", "1.125"),
                    ("2", "2"),
                    ("5", "12.5"),
                    ("6", "18")
                };

                var (m, ratio) = variants[rnd.Next(variants.Length)];

                td.InputData = new[] { m };
                td.Answer = new[] { ratio };
            }
        }
    }
}