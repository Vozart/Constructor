using Core;
using Core.Content;
using System.Globalization;
namespace Generator.Tasks.Block1;

/// <summary>
/// Задачи типа 5: Тригонометрия и теорема Пифагора.
/// Соответствуют задачам 5.1–5.10 из сборника.
/// </summary>
public static class Type5
{
    /// <summary>
    /// Задача 5.1: В равнобедренном треугольнике ABC (AC = BC) даны все стороны.
    /// Найти косинус угла A при основании. (109–112)
    /// </summary>
    [TaskId("1.5.1")]
    public class Task1 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;

            // Берем готовые пифагоровы тройки для красивого косинуса.
            // (половина основания, высота, боковая сторона)
            (int halfBase, int h, int side)[] triples = {
                (3, 4, 5),
                (6, 8, 10),
                (4, 3, 5),
                (8, 6, 10),
            };

            var (halfBase, h, side) = triples[rnd.Next(triples.Length)];

            // Умножаем на случайный множитель, чтобы числа были разнообразнее
            int mult = rnd.Next(1, 5);
            int a = halfBase * mult;
            int b = side * mult;

            // Вход: AC = BC = b, AB = 2 * a
            td.InputData = new[] { b.ToString(), (2 * a).ToString() };

            // Ответ: cosA = (AB/2) / AC = a / b. 
            // Переводим в десятичную дробь через InvariantCulture (с точкой)
            td.Answer = new[] { ((double)a / b).ToString("0.0##", System.Globalization.CultureInfo.InvariantCulture) };
        }
    }
    /// <summary>
    /// Задача 5.2: В прямоугольном треугольнике ABC (∠C = 90°) дан катет BC и cos(B).
    /// Найти гипотенузу AB. (113–116)
    /// </summary>
    [TaskId("1.5.2")]
    public class Task2 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;

            // Пары (BC, AB) из пифагоровых троек, чтобы cos(B) = BC/AB был красивым.
            // (катет BC, гипотенуза AB)
            (int BC, int AB)[] pairs = {
                (3, 5),   // cosB = 3/5 = 0.6
                (6, 10),  // cosB = 6/10 = 0.6
                (4, 5),   // cosB = 4/5 = 0.8
                (8, 10),  // cosB = 8/10 = 0.8
                (5, 13),  // cosB = 5/13 (не точная дробь, но допустима, если выводить как 5/13)
            };

            var (BC, AB) = pairs[rnd.Next(pairs.Length)];

            // Умножаем на множитель, чтобы BC не всегда был маленьким
            int mult = rnd.Next(2, 6);
            BC *= mult;
            AB *= mult;

            // Сокращаем дробь BC/AB для красивого вывода
            int gcd = GCD(BC, AB);
            int num = BC / gcd;
            int den = AB / gcd;

            // Вход: BC и строка с дробью cosB (например, "3/5")
            td.InputData = new[] { BC.ToString(), $"{num}/{den}" };

            // Ответ: AB
            td.Answer = new[] { AB.ToString() };
        }

        private int GCD(int a, int b)
        {
            while (b != 0) { int t = b; b = a % b; a = t; }
            return a;
        }
    }
    /// <summary>Синус угла по гипотенузе и прилежащему катету.</summary>
    [TaskId("1.5.3")]
    public class Task3 : ITask
    {
        public void GenerateData(TaskData td) => GenerateMissingLegRatio(td);
    }
    /// <summary>Косинус угла по гипотенузе и противолежащему катету.</summary>
    [TaskId("1.5.4")]
    public class Task4 : ITask
    {
        public void GenerateData(TaskData td) => GenerateMissingLegRatio(td);
    }
    private static void GenerateMissingLegRatio(TaskData td)
    {
        (int hypotenuse, string givenLeg, int otherLeg)[] variants =
        [
            (5, "3", 4), (5, "4", 3),
            (10, "6", 8), (10, "8", 6),
            (2, "√3", 1), (4, "2√3", 2), (6, "3√3", 3)
        ];

        var (hypotenuse, givenLeg, otherLeg) = variants[RandomProvider.Random.Next(variants.Length)];
        td.InputData = [hypotenuse.ToString(), givenLeg];
        td.Answer = [((decimal)otherLeg / hypotenuse).ToString(CultureInfo.InvariantCulture)];
    }

    /// <summary>Синус второго острого угла по синусу первого.</summary>
    [TaskId("1.5.5")]
    public class Task5 : ITask
    {
        public void GenerateData(TaskData td)
        {
            (string given, string answer)[] variants =
            [
                ("0.6", "0.8"), ("0.8", "0.6"), ("3/5", "0.8"), ("4/5", "0.6"),
                ("√3/2", "0.5"), ("√7/4", "0.75")
            ];

            var (given, answer) = variants[RandomProvider.Random.Next(variants.Length)];
            td.InputData = [given];
            td.Answer = [answer];
        }
    }
    /// <summary>
    /// Задача 5.6: В прямоугольном треугольнике ABC (∠C = 90°) дан катет AC и tg(A).
    /// Найти гипотенузу AB.
    /// </summary>
    /// <remarks>
    /// tg(A) = BC / AC => BC = AC · tg(A).
    /// AB = sqrt(AC² + BC²).
    /// Генерируем так, чтобы AB был ЦЕЛЫМ числом (без корней и округлений).
    /// Входные данные могут содержать дроби и корни.
    /// </remarks>
    [TaskId("1.5.6")]
    public class Task6 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;

            // Генерируем "от ответа": задаём AC и AB целыми,
            // потом вычисляем BC и tg(A).
            // Используем пифагоровы тройки, чтобы AB был целым.
            (int a, int b, int c)[] triples = {
            (3, 4, 5),     // AC=4, AB=5, BC=3, tg=3/4
            (4, 3, 5),     // AC=3, AB=5, BC=4, tg=4/3
            (6, 8, 10),    // AC=8, AB=10, BC=6, tg=3/4
            (8, 6, 10),    // AC=6, AB=10, BC=8, tg=4/3
            (5, 12, 13),   // AC=12, AB=13, BC=5, tg=5/12
            (12, 5, 13),   // AC=5, AB=13, BC=12, tg=12/5
            (8, 15, 17),   // AC=15, AB=17, BC=8, tg=8/15
            (15, 8, 17),   // AC=8, AB=17, BC=15, tg=15/8
            (7, 24, 25),   // AC=24, AB=25, BC=7, tg=7/24
            (24, 7, 25),   // AC=7, AB=25, BC=24, tg=24/7
        };

            // Случайно выбираем тип задачи:
            // 1. Обычная (tg — дробь).
            // 2. С корнем (AC и AB выбираем так, чтобы BC был корнем).
            int type = rnd.Next(2);

            if (type == 0)
                GenerateFractionTask(td, rnd, triples);
            else
                GenerateRootTask(td, rnd);
        }

        /// <summary>
        /// Тип 1: tg(A) — обыкновенная дробь (как задачи 131, 132).
        /// </summary>
        private void GenerateFractionTask(TaskData td, Random rnd, (int a, int b, int c)[] triples)
        {
            var (a, b, c) = triples[rnd.Next(triples.Length)];

            // AB = c, AC = b, BC = a. tg(A) = a/b.
            int AB = c;
            int AC = b;
            int BC = a;

            // Сокращаем дробь tg = BC / AC
            int gcd = GCD(BC, AC);
            int tgNum = BC / gcd;
            int tgDen = AC / gcd;

            string tgString = $"{tgNum}/{tgDen}";

            td.InputData = new[] { AC.ToString(), tgString };
            td.Answer = new[] { AB.ToString() };
        }

        /// <summary>
        /// Тип 2: tg(A) — дробь с корнем (как задачи 133, 134).
        /// Задаём AC и AB так, чтобы BC был красивым корнем.
        /// </summary>
        private void GenerateRootTask(TaskData td, Random rnd)
        {
            // Пары (AC, AB, BC) — где BC = m√k, а tg(A) = BC/AC — красивый корень.
            // Проверка: AB² = AC² + BC².
            // AC, AB — целые; BC — корень.
            (int AC, int AB, int outside, int inside)[] pairs = {
            (7, 14, 7, 3),    // BC = 7√3, tg = √3
            (6, 9, 3, 5),     // BC = 3√5, tg = √5/2
            (5, 15, 10, 2),   // BC = 10√2, tg = 2√2
            (10, 20, 10, 3),  // BC = 10√3, tg = √3
            (4, 8, 4, 3),     // BC = 4√3, tg = √3
            (3, 6, 3, 3),     // BC = 3√3, tg = √3
            (8, 16, 8, 3),    // BC = 8√3, tg = √3
            (9, 18, 9, 3),    // BC = 9√3, tg = √3
            (5, 10, 5, 3),    // BC = 5√3, tg = √3
            (2, 4, 2, 3),     // BC = 2√3, tg = √3
        };

            var (AC, AB, outside, inside) = pairs[rnd.Next(pairs.Length)];

            // Формируем tg(A) = BC / AC = (outside · √inside) / AC.
            // Сокращаем outside и AC на НОД.
            int gcd = GCD(outside, AC);
            int tgOutside = outside / gcd;
            int tgDen = AC / gcd;

            string tgString;
            if (tgOutside == 1)
            {
                if (tgDen == 1) tgString = $"√{inside}";
                else tgString = $"√{inside}/{tgDen}";
            }
            else
            {
                if (tgDen == 1) tgString = $"{tgOutside}√{inside}";
                else tgString = $"{tgOutside}√{inside}/{tgDen}";
            }

            // Проверка: AC² + (outside² · inside) = AB²
            if (AC * AC + outside * outside * inside != AB * AB) return;

            td.InputData = new[] { AC.ToString(), tgString };
            td.Answer = new[] { AB.ToString() };
        }

        private int GCD(int a, int b)
        {
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return a;
        }
    }
    /// <summary>Боковая сторона равнобедренного треугольника по высоте и косинусу угла при основании.</summary>
    [TaskId("1.5.7")]
    public class Task7 : ITask
    {
        public void GenerateData(TaskData td)
        {
            (string cosine, int height, int side)[] variants =
            [
                ("0.6", 4, 5), ("0.8", 3, 5), ("3/5", 4, 5), ("4/5", 3, 5), ("√3/2", 1, 2)
            ];

            var rnd = RandomProvider.Random;
            var (cosine, height, side) = variants[rnd.Next(variants.Length)];
            int scale = rnd.Next(1, 4);
            td.InputData = [(height * scale).ToString(), cosine];
            td.Answer = [(side * scale).ToString()];
        }
    }
    /// <summary>Синус угла BAC по основанию AB и высоте AH.</summary>
    [TaskId("1.5.8")]
    public class Task8 : ITask
    {
        public void GenerateData(TaskData td) => GenerateSimpleRatio(td);
    }
    /// <summary>Косинус угла BAC по основанию AB и отрезку BH.</summary>
    [TaskId("1.5.9")]
    public class Task9 : ITask
    {
        public void GenerateData(TaskData td) => GenerateSimpleRatio(td);
    }

    /// <summary>Синус угла ABC по основанию AB и высоте BH.</summary>
    [TaskId("1.5.10")]
    public class Task10 : ITask
    {
        public void GenerateData(TaskData td) => GenerateSimpleRatio(td);
    }

    private static void GenerateSimpleRatio(TaskData td)
    {
        (int numerator, int denominator)[] ratios =
        [
            (1, 2), (1, 4), (3, 4), (1, 5), (2, 5), (3, 5), (4, 5), (3, 10), (7, 10)
        ];
        string[] commonRoots = ["", "√2", "√3"];
        var rnd = RandomProvider.Random;
        var (numerator, denominator) = ratios[rnd.Next(ratios.Length)];
        int scale = rnd.Next(1, 3);
        string root = commonRoots[rnd.Next(commonRoots.Length)];

        string Length(int coefficient) => coefficient == 1 && root.Length > 0 ? root : $"{coefficient}{root}";
        td.InputData = [Length(denominator * scale), Length(numerator * scale)];
        td.Answer = [((decimal)numerator / denominator).ToString(CultureInfo.InvariantCulture)];
    }

}