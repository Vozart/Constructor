using System;
using System.Collections.Generic;
using System.Text;
using Core.Content;
using Core;

namespace Generator.Tasks.Block3
{
    public class Type3
    {
        /// <summary>
        /// 3.3.1: Даны боковое ребро и диагональ основания. Найти высоту.
        /// </summary>
        [TaskId("3.3.1")]
        public class Task1 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                (string d, string h, string l)[] variants = {
                    ("6", "4", "5"), ("8", "3", "5"), ("12", "8", "10"),
                    ("16", "6", "10"), ("10", "12", "13")
                };

                var (d, h, l) = variants[rnd.Next(variants.Length)];

                td.InputData = new[] { l, d };
                td.Answer = new[] { h };
            }
        }
        /// <summary>
        /// 3.3.2: Даны высота и диагональ основания. Найти боковое ребро.
        /// </summary>
        [TaskId("3.3.2")]
        public class Task2 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                (string d, string h, string l)[] variants = {
                    ("6", "4", "5"), ("8", "3", "5"), ("12", "8", "10"),
                    ("16", "6", "10"), ("10", "12", "13")
                };

                var (d, h, l) = variants[rnd.Next(variants.Length)];

                td.InputData = new[] { h, d };
                td.Answer = new[] { l };
            }
        }
        /// <summary>
        /// 3.3.3: Даны высота и боковое ребро. Найти диагональ основания.
        /// </summary>
        [TaskId("3.3.3")]
        public class Task3 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                (string d, string h, string l)[] variants = {
                    ("6", "4", "5"), ("8", "3", "5"), ("12", "8", "10"),
                    ("16", "6", "10"), ("10", "12", "13")
                };

                var (d, h, l) = variants[rnd.Next(variants.Length)];

                td.InputData = new[] { h, l };
                td.Answer = new[] { d };
            }
        }
        /// <summary>
        /// 3.3.4: Даны боковое ребро и сторона основания. Найти высоту.
        /// </summary>
        [TaskId("3.3.4")]
        public class Task4 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                (string a, string h, string l)[] variants = {
                    ("8", "7", "9"),
                    ("4", "1", "3"),
                    ("12", "7", "11")
                };

                var (a, h, l) = variants[rnd.Next(variants.Length)];

                td.InputData = new[] { l, a };
                td.Answer = new[] { h };
            }
        }
        /// <summary>
        /// 3.3.5: Все рёбра равны a. Найти площадь сечения через середины боковых рёбер.
        /// </summary>
        [TaskId("3.3.5")]
        public class Task5 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                (string a, string s)[] variants = {
                ("2", "1"), ("4", "4"), ("6", "9"), ("8", "16"), ("10", "25"), ("12", "36")
            };

                var (a, s) = variants[rnd.Next(variants.Length)];

                td.InputData = new[] { a };
                td.Answer = new[] { s };
            }
        }
        /// <summary>
        /// 3.3.6: Даны высота h и боковое ребро l. Найти объём.
        /// </summary>
        [TaskId("3.3.6")]
        public class Task6 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                (string h, string l, string v)[] variants = {
                    ("3", "5", "32"), ("2", "4", "16"), ("3", "4", "14"),
                    ("4", "5", "24"), ("2", "5", "28"), ("6", "7", "52")
                };

                var (h, l, v) = variants[rnd.Next(variants.Length)];

                td.InputData = new[] { h, l };
                td.Answer = new[] { v };
            }
        }
        /// <summary>
        /// 3.3.7: Даны боковое ребро l и сторона основания a. Найти объём.
        /// </summary>
        [TaskId("3.3.7")]
        public class Task7 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                // Сторона основания = k√2. Передаем строку "k√2"
                (string a, string l, string v)[] variants = {
                    ("3√2", "5", "24"),
                    ("4√2", "5", "32"),
                    ("6√2", "10", "192"),
                    ("8√2", "10", "256"),
                    ("5√2", "13", "200")
                };

                var (a, l, v) = variants[rnd.Next(variants.Length)];

                td.InputData = new[] { l, a };
                td.Answer = new[] { v };
            }
        }
        /// <summary>
        /// 3.3.8: Объём пирамиды V. Точка E - середина SB. Найти объём EABC.
        /// </summary>
        [TaskId("3.3.8")]
        public class Task8 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                (string v, string ans)[] variants = {
                    ("116", "29"), ("152", "38"), ("96", "24"), ("88", "22"),
                    ("200", "50"), ("400", "100"), ("800", "200"),
                    ("120", "30"), ("240", "60"), ("360", "90")
                };

                var (v, ans) = variants[rnd.Next(variants.Length)];

                td.InputData = new[] { v };
                td.Answer = new[] { ans };
            }
        }
        /// <summary>
        /// 3.3.9: Даны сторона основания a и боковое ребро l. Найти площадь поверхности.
        /// </summary>
        [TaskId("3.3.9")]
        public class Task9 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                (string a, string l, string s)[] variants = {
                    ("6", "5", "84"),
                    ("8", "5", "112"),
                    ("12", "10", "336"),
                    ("10", "13", "340")
                };

                var (a, l, s) = variants[rnd.Next(variants.Length)];

                td.InputData = new[] { a, l };
                td.Answer = new[] { s };
            }
        }
        /// <summary>
        /// 3.3.10: В правильной треугольной пирамиде даны l и a. Найти высоту.
        /// </summary>
        [TaskId("3.3.10")]
        public class Task10 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                (string a, string l, string h)[] variants = {
                    ("6", "4", "2"),
                    ("21", "14", "7")
                };

                var (a, l, h) = variants[rnd.Next(variants.Length)];

                td.InputData = new[] { l, a };
                td.Answer = new[] { h };
            }
        }
        /// <summary>
        /// 3.3.11: Объём V. Плоскость через вершину и среднюю линию. Найти объём отсечённой.
        /// </summary>
        [TaskId("3.3.11")]
        public class Task11 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                (string v, string ans)[] variants = {
                    ("78", "19.5"), ("94", "23.5"), ("66", "16.5"),
                    ("82", "20.5"), ("200", "50"), ("400", "100"), ("120", "30")
                };

                var (v, ans) = variants[rnd.Next(variants.Length)];

                td.InputData = new[] { v };
                td.Answer = new[] { ans };
            }
        }
        /// <summary>
        /// 3.3.12: В правильной шестиугольной пирамиде даны l и a. Найти высоту.
        /// </summary>
        [TaskId("3.3.12")]
        public class Task12 : ITask
        {
            public void GenerateData(TaskData td)
            {
                var rnd = RandomProvider.Random;
                (string a, string l, string h)[] variants = {
                    ("3", "5", "4"),
                    ("4", "5", "3"),
                    ("6", "10", "8"),
                    ("8", "10", "6"),
                    ("5", "13", "12")
                };

                var (a, l, h) = variants[rnd.Next(variants.Length)];

                td.InputData = new[] { l, a };
                td.Answer = new[] { h };
            }
        }
    }
}