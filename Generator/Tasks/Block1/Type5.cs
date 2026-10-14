using Core;
using Core.Content;

namespace Generator.Tasks.Block1;

/// <summary>
/// Задачи типа 5: Тригонометрия и теорема Пифагора.
/// Соответствуют задачам 5.1–5.10 из сборника.
/// </summary>
public static class Type5
{
    /// <summary>
    /// Задача 5.1: В равнобедренном треугольнике ABC (AC = BC) даны все стороны.
    /// Найти косинус угла A при основании.
    /// </summary>
    /// <remarks>
    /// cos(A) = AB / (2 * AC).
    /// Генерируем AC и cos(A) в виде простой дроби, затем вычисляем AB.
    /// </remarks>
    [TaskId("1.5.1")]
    public class Task1 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;
            // cos(A) = (AB/2) / AC. Пусть AB/2 = k * p, AC = k * q, где p/q — простая дробь.
            // Возьмем 0.2 <= cos(A) <= 0.8, 100 * cos(A) - целое, делится на 5
            double cosA = rnd.Next(4, 17) / 20.0;
            //double[] cosValues = { 0.25, 0.3, 0.4, 0.5, 0.6, 0.8 };
            //double cosA = cosValues[rnd.Next(cosValues.Length)];

            // AC = side, AB = 2 * cosA * side. Чтобы AB было целым, side должно быть кратно знаменателю cosA.
            // cosA = 0.25 = 1/4 => side кратно 4
            // cosA = 0.3 = 3/10 => side кратно 10
            // cosA = 0.4 = 2/5 => side кратно 5
            // cosA = 0.5 = 1/2 => side кратно 2
            // cosA = 0.6 = 3/5 => side кратно 5
            // cosA = 0.8 = 4/5 => side кратно 5
            int denominator = cosA switch
            {
                0.2 => 5,
                0.25 => 4,
                0.3 => 10,
                0.35 => 20,
                0.4 => 5,
                0.45 => 20,
                0.5 => 2,
                0.55 => 20,
                0.6 => 5,
                0.65 => 20,
                0.7 => 10,
                0.75 => 4,
                0.8 => 5,
                _ => 20
            };

            int multiplier = rnd.Next(2, 10); // 2..9
            int side = denominator * multiplier; // AC = BC
            int baseAB = (int)(2 * cosA * side);

            td.InputData = new[] { side.ToString(), baseAB.ToString() };
            // Ответ: cosA в виде десятичной дроби
            td.Answer = new[] { cosA.ToString("0.##") };
        }
    }

    /// <summary>
    /// Задача 5.2: В прямоугольном треугольнике ABC (∠C = 90°) дан катет BC и cos(B).
    /// Найти гипотенузу AB.
    /// </summary>
    /// <remarks>
    /// cos(B) = BC / AB => AB = BC / cos(B).
    /// Генерируем cos(B) из простых дробей и BC кратно числителю.
    /// </remarks>
    [TaskId("1.5.2")]
    public class Task2 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;
            // cos(B) = ?/5, ?/7
            (int num, int den)[] cosValues = { (2, 5), (3, 5), (4, 5), (2, 7), (3, 7), (4, 7), (5, 7), (6, 7) };
            var (num, den) = cosValues[rnd.Next(cosValues.Length)];

            // BC должно быть кратно num, чтобы AB = BC / (num/den) = BC * den / num было целым.
            int multiplier = rnd.Next(2, 10); // 2..9
            int BC = num * multiplier;
            int AB = den * multiplier; // AB = BC * den / num = num * mult * den / num = den * mult

            td.InputData = new[] { BC.ToString(), $"{num}/{den}" };
            td.Answer = new[] { AB.ToString() };
        }
    }

    /// <summary>
    /// Задача 5.3: В прямоугольном треугольнике ABC (∠C = 90°) даны гипотенуза AB и катет AC.
    /// Найти синус угла A.
    /// </summary>
    /// <remarks>
    /// sin(A) = BC / AB, где BC = sqrt(AB² − AC²).
    /// Генерируем AB и BC целыми так, чтобы sin(A) был красивой десятичной дробью.
    /// AC² = AB² − BC², упрощаем до вида m√k.
    /// </remarks>
    [TaskId("1.5.3")]
    public class Task3 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;

            while (true)
            {
                // 1. Выбираем "красивый" синус (десятичную дробь).
                // Это числа вида 0.1, 0.2, ..., 0.9
                // Но не все они дают красивые AC. Переберём.
                // sin = num / 10, где num от 1 до 9.
                int sinNum = rnd.Next(1, 10); // 1..9
                int sinDen = 10;

                // 2. Выбираем множитель для AB, чтобы AB было кратно 10.
                // AB = sinDen * multiplier.
                // multiplier от 1 до 6 (AB от 10 до 60).
                int multiplier = rnd.Next(1, 7);
                int AB = sinDen * multiplier; // AB = 10, 20, 30, 40, 50, 60

                // 3. Считаем BC = AB * sinNum / sinDen = multiplier * sinNum.
                int BC = multiplier * sinNum;

                // 4. Считаем AC² = AB² − BC²
                int AC_squared = AB * AB - BC * BC;

                // Проверяем, что треугольник существует
                if (AC_squared <= 0) continue;

                // 5. Проверяем, что AC_squared НЕ полный квадрат
                // (иначе AC будет целым, и корня не будет)
                int acRoot = (int)Math.Sqrt(AC_squared);
                if (acRoot * acRoot == AC_squared) continue;

                // 6. Упрощаем √AC_squared до вида m√k
                int outside = 1;
                int inside = AC_squared;
                for (int i = 2; i * i <= inside; i++)
                {
                    while (inside % (i * i) == 0)
                    {
                        outside *= i;
                        inside /= (i * i);
                    }
                }

                // 7. Проверяем, что под корнем не слишком большое число
                if (inside > 100) continue;

                // 8. Формируем строку для AC = m√k
                string acString;
                if (outside == 1)
                {
                    acString = $"√{inside}";
                }
                else
                {
                    acString = $"{outside}√{inside}";
                }

                // 9. Формируем ответ — десятичную дробь.
                // sin = BC / AB = (multiplier * sinNum) / (sinDen * multiplier) = sinNum / sinDen.
                // То есть sin всегда = sinNum / 10 = 0.sinNum
                string answer = (sinNum / 10.0).ToString("0.0");

                // 10. Проверка: убедимся, что AC² = outside² * inside
                if (outside * outside * inside != AC_squared) continue;

                td.InputData = new[] { AB.ToString(), acString };
                td.Answer = new[] { answer };
                return;
            }
        }
    }
    /// <summary>
    /// Задача 5.4: В прямоугольном треугольнике ABC (∠C = 90°) даны гипотенуза AB и катет BC.
    /// Найти косинус угла A.
    /// </summary>
    /// <remarks>
    /// cos(A) = AC / AB, где AC = sqrt(AB² − BC²).
    /// Генерируем так, чтобы cos(A) был ТОЧНОЙ десятичной дробью (без округления).
    /// Для этого знаменатель cos после сокращения должен иметь только множители 2 и 5.
    /// Два типа задач: целые BC (пифагоровы тройки) и BC с корнем.
    /// </remarks>
    [TaskId("1.5.4")]
    public class Task4 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;

            // Случайно выбираем тип: 0 — целые, 1 — с корнем
            bool useInteger = rnd.Next(2) == 0;

            if (useInteger)
                GenerateIntegerTask(td, rnd);
            else
                GenerateRootTask(td, rnd);
        }

        /// <summary>
        /// Вариант 1: целые числа (пифагоровы тройки). Как 121, 122.
        /// cos(A) = AC/AB — точная дробь.
        /// </summary>
        private void GenerateIntegerTask(TaskData td, Random rnd)
        {
            // Пифагоровы тройки (a, b, c), где a² + b² = c².
            // AB = c, AC = b, BC = a. cos(A) = b/c.
            (int a, int b, int c)[] triples = {
            (3, 4, 5),    // cos = 4/5 = 0.8 или 3/5 = 0.6
            (6, 8, 10),   // cos = 8/10 = 0.8 или 6/10 = 0.6
            (5, 12, 13),  // cos = 12/13 — НЕ точная! Пропускаем?
            (8, 15, 17),  // cos = 15/17 — НЕ точная!
            (9, 12, 15),  // cos = 12/15 = 0.8 или 9/15 = 0.6
            (12, 16, 20), // cos = 16/20 = 0.8 или 12/20 = 0.6
            (15, 20, 25), // cos = 20/25 = 0.8 или 15/25 = 0.6
            (7, 24, 25),  // cos = 24/25 = 0.96 или 7/25 = 0.28
            (10, 24, 26), // cos = 24/26 = 12/13 — НЕ точная!
            (20, 21, 29), // cos = 21/29 — НЕ точная!
            (18, 24, 30), // cos = 24/30 = 0.8 или 18/30 = 0.6
            (16, 30, 34), // cos = 30/34 = 15/17 — НЕ точная!
            (21, 28, 35), // cos = 28/35 = 0.8 или 21/35 = 0.6
            (24, 32, 40), // cos = 32/40 = 0.8 или 24/40 = 0.6
            (30, 40, 50)  // cos = 40/50 = 0.8 или 30/50 = 0.6
        };

            // Фильтруем только те тройки, где cos даёт ТОЧНУЮ десятичную дробь.
            // То есть после сокращения знаменатель имеет только множители 2 и 5.
            var validTriples = new List<(int a, int b, int c)>();
            foreach (var (a, b, c) in triples)
            {
                // Проверяем оба варианта: cos = b/c и cos = a/c
                if (IsNiceDecimal(b, c) || IsNiceDecimal(a, c))
                    validTriples.Add((a, b, c));
            }

            var triple = validTriples[rnd.Next(validTriples.Count)];
            int aa = triple.a, bb = triple.b, cc = triple.c;

            // Случайно меняем местами катеты
            bool swap = rnd.Next(2) == 0;
            int AB = cc;
            int AC = swap ? aa : bb;
            int BC = swap ? bb : aa;

            // Если cos не точный — меняем местами
            if (!IsNiceDecimal(AC, AB))
            {
                (AC, BC) = (BC, AC);
            }

            string answer = ((double)AC / AB).ToString("0.0#");

            td.InputData = new[] { AB.ToString(), BC.ToString() };
            td.Answer = new[] { answer };
        }

        /// <summary>
        /// Вариант 2: с корнем в BC. Как 123, 124.
        /// cos(A) = AC/AB — точная десятичная дробь.
        /// </summary>
        private void GenerateRootTask(TaskData td, Random rnd)
        {
            while (true)
            {
                // 1. Выбираем "красивый" косинус — точную десятичную дробь.
                // Все эти дроби дают конечную десятичную запись.
                (int num, int den)[] cosValues = {
                (1, 10), (2, 10), (3, 10), (4, 10), (5, 10),
                (6, 10), (7, 10), (8, 10), (9, 10),
                (1, 4), (3, 4), (1, 2),
                (1, 5), (2, 5), (3, 5), (4, 5),
                (1, 8), (3, 8), (5, 8), (7, 8),
                (1, 20), (3, 20), (7, 20), (9, 20),
                (1, 25), (2, 25), (3, 25), (4, 25),
                (1, 50), (3, 50), (7, 50), (9, 50)
            };
                var (cosNum, cosDen) = cosValues[rnd.Next(cosValues.Length)];

                // 2. Выбираем множитель для AB.
                int multiplier = rnd.Next(1, 8);
                int AB = cosDen * multiplier;

                if (AB < 5 || AB > 60) continue;

                // 3. Считаем AC = AB * cosNum / cosDen = multiplier * cosNum.
                int AC = multiplier * cosNum;

                // 4. Считаем BC² = AB² − AC²
                int BC_squared = AB * AB - AC * AC;
                if (BC_squared <= 0) continue;

                // 5. Проверяем, что BC_squared НЕ полный квадрат
                int bcRoot = (int)Math.Sqrt(BC_squared);
                if (bcRoot * bcRoot == BC_squared) continue;

                // 6. Упрощаем √BC_squared до вида m√k
                int outside = 1;
                int inside = BC_squared;
                for (int i = 2; i * i <= inside; i++)
                {
                    while (inside % (i * i) == 0)
                    {
                        outside *= i;
                        inside /= (i * i);
                    }
                }

                if (inside > 100) continue;

                // 7. Формируем строку для BC
                string bcString = outside == 1 ? $"√{inside}" : $"{outside}√{inside}";

                // 8. Ответ — точная десятичная дробь.
                string answer = ((double)cosNum / cosDen).ToString("0.0#");

                td.InputData = new[] { AB.ToString(), bcString };
                td.Answer = new[] { answer };
                return;
            }
        }

        /// <summary>
        /// Проверяет, даёт ли дробь num/den ТОЧНУЮ десятичную запись.
        /// То есть после сокращения знаменатель имеет только множители 2 и 5.
        /// </summary>
        private bool IsNiceDecimal(int num, int den)
        {
            int gcd = GCD(num, den);
            den /= gcd;

            // Убираем все множители 2
            while (den % 2 == 0) den /= 2;
            // Убираем все множители 5
            while (den % 5 == 0) den /= 5;

            // Если осталось 1 — дробь точная
            return den == 1;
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
    /// <summary>
    /// Задача 5.5: В прямоугольном треугольнике ABC (∠C = 90°) дан sin(A).
    /// Найти sin(B).
    /// </summary>
    /// <remarks>
    /// sin(B) = cos(A) = sqrt(1 − sin²(A)).
    /// Три типа задач:
    /// 1. sin(A) — десятичная дробь (0.6, 0.8, 0.28, 0.96) — из пифагоровых троек.
    /// 2. sin(A) — обыкновенная дробь (3/5, 7/25).
    /// 3. sin(A) — дробь с корнем (√3/2, √7/4, √15/4, √24/5).
    /// Ответ — ВСЕГДА точный, без округления и без корней.
    /// </remarks>
    [TaskId("1.5.5")]
    public class Task5 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;

            // Случайно выбираем тип задачи: 0 — десятичная, 1 — обыкновенная дробь, 2 — с корнем
            int type = rnd.Next(3);

            switch (type)
            {
                case 0:
                    GenerateDecimal(td, rnd);
                    break;
                case 1:
                    GenerateFraction(td, rnd);
                    break;
                case 2:
                    GenerateRoot(td, rnd);
                    break;
            }
        }

        /// <summary>
        /// Тип 1: sin(A) — десятичная дробь (0.6, 0.8, 0.28, 0.96).
        /// Используем пифагоровы тройки.
        /// </summary>
        private void GenerateDecimal(TaskData td, Random rnd)
        {
            (int a, int b, int c)[] triples = {
            (3, 4, 5),    // sin = 0.6 и 0.8
            (7, 24, 25),  // sin = 0.28 и 0.96
            (6, 8, 10),   // sin = 0.6 и 0.8
            (9, 12, 15),  // sin = 0.6 и 0.8
            (14, 48, 50), // sin = 0.28 и 0.96
        };

            var (a, b, c) = triples[rnd.Next(triples.Length)];

            bool swap = rnd.Next(2) == 0;
            int sinANum = swap ? b : a;
            int sinBNum = swap ? a : b;

            string sinAString = ((double)sinANum / c).ToString("0.0#");
            string sinBString = ((double)sinBNum / c).ToString("0.0#");

            td.InputData = new[] { sinAString };
            td.Answer = new[] { sinBString };
        }

        /// <summary>
        /// Тип 2: sin(A) — обыкновенная дробь (3/5, 7/25).
        /// </summary>
        private void GenerateFraction(TaskData td, Random rnd)
        {
            // Пары (sinA, sinB) из пифагоровых троек.
            (int numA, int denA, int numB, int denB)[] pairs = {
            (3, 5, 4, 5),   // sin A = 3/5, sin B = 4/5
            (4, 5, 3, 5),   // sin A = 4/5, sin B = 3/5
            (7, 25, 24, 25), // sin A = 7/25, sin B = 24/25
            (24, 25, 7, 25), // sin A = 24/25, sin B = 7/25
        };

            var (numA, denA, numB, denB) = pairs[rnd.Next(pairs.Length)];

            // Проверяем, что ответ — точная десятичная дробь
            if (!IsNiceDecimal(numB, denB)) return;

            string sinAString = $"{numA}/{denA}";
            string sinBString = ((double)numB / denB).ToString("0.0#");

            td.InputData = new[] { sinAString };
            td.Answer = new[] { sinBString };
        }

        /// <summary>
        /// Тип 3: sin(A) — дробь с корнем (√3/2, √7/4, √15/4, √24/5).
        /// Ответ — точная десятичная дробь без корня.
        /// </summary>
        private void GenerateRoot(TaskData td, Random rnd)
        {
            // Пары: (числитель корня, знаменатель, sin(B) как дробь).
            // sin(A) = √num / den, sin(B) = numB / denB.
            // Проверка: 1 − num/den² = (numB/denB)².
            (int num, int den, int numB, int denB)[] pairs = {
            (3, 2, 1, 2),   // sin A = √3/2, sin B = 1/2 = 0.5
            (7, 4, 3, 4),   // sin A = √7/4, sin B = 3/4 = 0.75
            (15, 4, 1, 4),  // sin A = √15/4, sin B = 1/4 = 0.25
            (24, 5, 1, 5),  // sin A = √24/5 = 2√6/5, sin B = 1/5 = 0.2
            (8, 3, 1, 3),   // sin A = √8/3 = 2√2/3, sin B = 1/3 ≈ 0.33 ❌
        };

            // Фильтруем только те, где ответ — точная десятичная дробь
            var validPairs = new List<(int num, int den, int numB, int denB)>();
            foreach (var pair in pairs)
            {
                if (IsNiceDecimal(pair.numB, pair.denB))
                    validPairs.Add(pair);
            }

            var (num, den, numB, denB) = validPairs[rnd.Next(validPairs.Count)];

            // Формируем строку для sin(A).
            // Упрощаем √num: например, √24 = 2√6.
            int outside = 1;
            int inside = num;
            for (int i = 2; i * i <= inside; i++)
            {
                while (inside % (i * i) == 0)
                {
                    outside *= i;
                    inside /= (i * i);
                }
            }

            string sinAString;
            if (outside == 1)
                sinAString = $"√{inside}/{den}";
            else
                sinAString = $"{outside}√{inside}/{den}";

            // Ответ — точная десятичная дробь.
            string sinBString = ((double)numB / denB).ToString("0.0#");

            td.InputData = new[] { sinAString };
            td.Answer = new[] { sinBString };
        }

        private bool IsNiceDecimal(int num, int den)
        {
            int gcd = GCD(num, den);
            den /= gcd;
            while (den % 2 == 0) den /= 2;
            while (den % 5 == 0) den /= 5;
            return den == 1;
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
    /// <summary>
    /// Задача 5.7: В равнобедренном треугольнике ABC (AC = BC) дана высота CH и cos(A).
    /// Найти боковую сторону AC.
    /// </summary>
    /// <remarks>
    /// sin(A) = sqrt(1 − cos²(A)). AC = CH / sin(A).
    /// Генерируем так, чтобы AC был ЦЕЛЫМ числом (без корней и округлений).
    /// Входные данные могут содержать дроби и корни.
    /// </remarks>
    [TaskId("1.5.7")]
    public class Task7 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;

            // Случайно выбираем тип:
            // 0 — десятичная дробь в условии,
            // 1 — обыкновенная дробь в условии,
            // 2 — корень в условии.
            int type = rnd.Next(3);

            switch (type)
            {
                case 0: GenerateDecimal(td, rnd); break;
                case 1: GenerateFraction(td, rnd); break;
                case 2: GenerateRoot(td, rnd); break;
            }
        }

        /// <summary>
        /// Тип 1: cos(A) — десятичная дробь (0.6, 0.8, 0.28, 0.96).
        /// </summary>
        private void GenerateDecimal(TaskData td, Random rnd)
        {
            // Пары (cosA_num, cosA_den, sinA_num, sinA_den).
            // sinA = sinA_num / sinA_den — используется для вычисления AC.
            (int cosNum, int cosDen, int sinNum, int sinDen)[] pairs = {
            (4, 5, 3, 5),     // cos = 0.8, sin = 0.6
            (3, 5, 4, 5),     // cos = 0.6, sin = 0.8
            (24, 25, 7, 25),  // cos = 0.96, sin = 0.28
            (7, 25, 24, 25),  // cos = 0.28, sin = 0.96
        };

            var (cosNum, cosDen, sinNum, sinDen) = pairs[rnd.Next(pairs.Length)];

            // AC должно быть кратно sinDen, чтобы CH = AC · sinA было целым.
            int multiplier = rnd.Next(1, 6); // 1..5
            int AC = sinDen * multiplier;
            int CH = AC * sinNum / sinDen;

            // Формируем строку для cos(A) — десятичная дробь.
            string cosString = ((double)cosNum / cosDen).ToString("0.0#");

            td.InputData = new[] { CH.ToString(), cosString };
            td.Answer = new[] { AC.ToString() };
        }

        /// <summary>
        /// Тип 2: cos(A) — обыкновенная дробь (3/5, 4/5, 7/25, 24/25).
        /// </summary>
        private void GenerateFraction(TaskData td, Random rnd)
        {
            (int cosNum, int cosDen, int sinNum, int sinDen)[] pairs = {
            (4, 5, 3, 5),     // cos = 4/5, sin = 3/5
            (3, 5, 4, 5),     // cos = 3/5, sin = 4/5
            (24, 25, 7, 25),  // cos = 24/25, sin = 7/25
            (7, 25, 24, 25),  // cos = 7/25, sin = 24/25
        };

            var (cosNum, cosDen, sinNum, sinDen) = pairs[rnd.Next(pairs.Length)];

            int multiplier = rnd.Next(1, 6);
            int AC = sinDen * multiplier;
            int CH = AC * sinNum / sinDen;

            // Формируем строку для cos(A) — обыкновенная дробь.
            string cosString = $"{cosNum}/{cosDen}";

            td.InputData = new[] { CH.ToString(), cosString };
            td.Answer = new[] { AC.ToString() };
        }

        /// <summary>
        /// Тип 3: cos(A) — дробь с корнем (1/2, √3/2, 3/4, √7/4, 1/4, √15/4, 1/5, 2√6/5).
        /// Ответ — целое число.
        /// </summary>
        private void GenerateRoot(TaskData td, Random rnd)
        {
            // Пары: (cos в виде строки, sinNum, sinDen, множитель для AC).
            // sin(A) = sinNum / sinDen — рациональное число (не корень!),
            // чтобы AC = CH / sin(A) был целым.
            // А cos(A) может содержать корень (входное данное).
            (string cosString, int sinNum, int sinDen)[] pairs = {
            ("1/2", 1, 2),       // cos = 0.5, sin = 1/2  → AC чётное
            ("√3/2", 1, 2),      // cos = √3/2 ≈ 0.87, sin = 1/2 → AC чётное
            ("3/4", 3, 4),       // cos = 0.75, sin = 3/4 → AC кратно 4
            ("√7/4", 3, 4),      // cos = √7/4 ≈ 0.66, sin = 3/4 → AC кратно 4
            ("1/4", 1, 4),       // cos = 0.25, sin = 1/4 → AC кратно 4
            ("√15/4", 1, 4),     // cos = √15/4 ≈ 0.97, sin = 1/4 → AC кратно 4
            ("1/5", 1, 5),       // cos = 0.2, sin = 1/5 → AC кратно 5
            ("2√6/5", 1, 5),     // cos = 2√6/5 ≈ 0.98, sin = 1/5 → AC кратно 5
        };

            var (cosString, sinNum, sinDen) = pairs[rnd.Next(pairs.Length)];

            // AC должно быть кратно sinDen.
            int multiplier = rnd.Next(1, 6);
            int AC = sinDen * multiplier;
            int CH = AC * sinNum / sinDen;

            td.InputData = new[] { CH.ToString(), cosString };
            td.Answer = new[] { AC.ToString() };
        }
    }
    /// <summary>
    /// Задача 5.8: В равнобедренном треугольнике ABC (AC = BC) дано основание AB и высота AH.
    /// Найти синус угла BAC.
    /// </summary>
    /// <remarks>
    /// sin(BAC) = sin(B) = AH / AB.
    /// Ответ — ВСЕГДА десятичная дробь (без округления) или целое.
    /// Входные данные могут быть целыми, дробями или корнями.
    /// </remarks>
    [TaskId("1.5.8")]
    public class Task8 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;

            // Случайно выбираем тип:
            // 0 — целые входные данные,
            // 1 — корень во входных данных (сокращается, ответ точный).
            int type = rnd.Next(2);

            if (type == 0)
                GenerateIntegerInput(td, rnd);
            else
                GenerateRootInput(td, rnd);
        }

        /// <summary>
        /// Тип 1: входные данные — целые числа.
        /// Ответ — десятичная дробь.
        /// </summary>
        private void GenerateIntegerInput(TaskData td, Random rnd)
        {
            // Пары (sinNum, sinDen) — дроби, дающие ТОЧНУЮ десятичную запись.
            // Знаменатель после сокращения имеет только множители 2 и 5.
            (int num, int den)[] sinValues = {
            (1, 2),    // 0.5
            (1, 4),    // 0.25
            (3, 4),    // 0.75
            (1, 5),    // 0.2
            (2, 5),    // 0.4
            (3, 5),    // 0.6
            (4, 5),    // 0.8
            (1, 10),   // 0.1
            (3, 10),   // 0.3
            (7, 10),   // 0.7
            (9, 10),   // 0.9
            (1, 8),    // 0.125
            (3, 8),    // 0.375
            (5, 8),    // 0.625
            (7, 8),    // 0.875
            (7, 20),   // 0.35
            (9, 20),   // 0.45
            (11, 20),  // 0.55
            (13, 20),  // 0.65
            (17, 20),  // 0.85
            (19, 20),  // 0.95
            (1, 25),   // 0.04
            (2, 25),   // 0.08
            (3, 25),   // 0.12
            (4, 25),   // 0.16
            (6, 25),   // 0.24
            (7, 25),   // 0.28
            (8, 25),   // 0.32
            (9, 25),   // 0.36
            (11, 25),  // 0.44
            (12, 25),  // 0.48
            (13, 25),  // 0.52
            (14, 25),  // 0.56
            (16, 25),  // 0.64
            (17, 25),  // 0.68
            (18, 25),  // 0.72
            (19, 25),  // 0.76
            (21, 25),  // 0.84
            (22, 25),  // 0.88
            (23, 25),  // 0.92
            (24, 25),  // 0.96
        };

            var (sinNum, sinDen) = sinValues[rnd.Next(sinValues.Length)];

            // AB должно быть кратно sinDen, чтобы AH = AB · sin было целым.
            int multiplier = rnd.Next(1, 6); // 1..5
            int AB = sinDen * multiplier;
            int AH = AB * sinNum / sinDen;

            // Проверка: AH целое.
            if (AB * sinNum % sinDen != 0) return;

            // Ответ — десятичная дробь (точная).
            string answer = ((double)sinNum / sinDen).ToString("0.0#");

            // Дополнительная проверка, что ответ точный (не округляется).
            if (!IsNiceDecimal(sinNum, sinDen)) return;

            td.InputData = new[] { AB.ToString(), AH.ToString() };
            td.Answer = new[] { answer };
        }

        /// <summary>
        /// Тип 2: вход содержит корень (AB и AH имеют одинаковый корень),
        /// но ответ — точная десятичная дробь.
        /// </summary>
        private void GenerateRootInput(TaskData td, Random rnd)
        {
            // Если AB = k·√m и AH = k·√m·sin, то sin = AH/AB — корни сокращаются.
            // Например: AB = 5√2, AH = 3√2 → sin = 3/5 = 0.6 ✅
            (int num, int den)[] sinValues = {
            (1, 2),    // 0.5
            (1, 4),    // 0.25
            (3, 4),    // 0.75
            (1, 5),    // 0.2
            (2, 5),    // 0.4
            (3, 5),    // 0.6
            (4, 5),    // 0.8
            (3, 10),   // 0.3
            (7, 10),   // 0.7
            (9, 10),   // 0.9
        };

            var (sinNum, sinDen) = sinValues[rnd.Next(sinValues.Length)];

            // Множитель для корня.
            int multiplier = rnd.Next(1, 4); // 1..3
            int k = sinDen * multiplier;

            // Выбираем m — число под корнем (не полный квадрат).
            int[] mValues = { 2, 3, 5, 6, 7, 10, 11, 13 };
            int m = mValues[rnd.Next(mValues.Length)];

            // AB = k·√m
            string abString = $"{k}√{m}";

            // AH = AB · sin = k·√m · sinNum/sinDen = (k·sinNum/sinDen)·√m = multiplier·sinNum·√m
            int ahOutside = multiplier * sinNum;
            string ahString = ahOutside == 1 ? $"√{m}" : $"{ahOutside}√{m}";

            // Ответ — десятичная дробь.
            string answer = ((double)sinNum / sinDen).ToString("0.0#");

            td.InputData = new[] { abString, ahString };
            td.Answer = new[] { answer };
        }

        /// <summary>
        /// Проверяет, даёт ли дробь num/den ТОЧНУЮ десятичную запись.
        /// </summary>
        private bool IsNiceDecimal(int num, int den)
        {
            int gcd = GCD(num, den);
            den /= gcd;
            while (den % 2 == 0) den /= 2;
            while (den % 5 == 0) den /= 5;
            return den == 1;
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
    /// <summary>
    /// Задача 5.9: В равнобедренном треугольнике ABC (AC = BC) дано основание AB и высота BH.
    /// Найти косинус угла BAC.
    /// </summary>
    /// <remarks>
    /// cos(BAC) = cos(B) = BH / AB.
    /// Ответ — ВСЕГДА десятичная дробь (без округления).
    /// Входные данные могут быть целыми или корнями.
    /// </remarks>
    [TaskId("1.5.9")]
    public class Task9 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;

            // Случайно выбираем тип:
            // 0 — целые входные данные,
            // 1 — корень во входных данных (сокращается, ответ точный).
            int type = rnd.Next(2);

            if (type == 0)
                GenerateIntegerInput(td, rnd);
            else
                GenerateRootInput(td, rnd);
        }

        /// <summary>
        /// Тип 1: входные данные — целые числа.
        /// Ответ — десятичная дробь.
        /// </summary>
        private void GenerateIntegerInput(TaskData td, Random rnd)
        {
            // Пары (cosNum, cosDen) — дроби, дающие ТОЧНУЮ десятичную запись.
            // Знаменатель после сокращения имеет только множители 2 и 5.
            (int num, int den)[] cosValues = {
            (1, 2),    // 0.5
            (1, 4),    // 0.25
            (3, 4),    // 0.75
            (1, 5),    // 0.2
            (2, 5),    // 0.4
            (3, 5),    // 0.6
            (4, 5),    // 0.8
            (1, 10),   // 0.1
            (3, 10),   // 0.3
            (7, 10),   // 0.7
            (9, 10),   // 0.9
            (1, 8),    // 0.125
            (3, 8),    // 0.375
            (5, 8),    // 0.625
            (7, 8),    // 0.875
            (7, 20),   // 0.35
            (9, 20),   // 0.45
            (11, 20),  // 0.55
            (13, 20),  // 0.65
            (17, 20),  // 0.85
            (19, 20),  // 0.95
            (1, 25),   // 0.04
            (2, 25),   // 0.08
            (3, 25),   // 0.12
            (4, 25),   // 0.16
            (6, 25),   // 0.24
            (7, 25),   // 0.28
            (8, 25),   // 0.32
            (9, 25),   // 0.36
            (11, 25),  // 0.44
            (12, 25),  // 0.48
            (13, 25),  // 0.52
            (14, 25),  // 0.56
            (16, 25),  // 0.64
            (17, 25),  // 0.68
            (18, 25),  // 0.72
            (19, 25),  // 0.76
            (21, 25),  // 0.84
            (22, 25),  // 0.88
            (23, 25),  // 0.92
            (24, 25),  // 0.96
        };

            var (cosNum, cosDen) = cosValues[rnd.Next(cosValues.Length)];

            // AB должно быть кратно cosDen, чтобы BH = AB · cos было целым.
            int multiplier = rnd.Next(1, 6); // 1..5
            int AB = cosDen * multiplier;
            int BH = AB * cosNum / cosDen;

            // Проверка: BH целое.
            if (AB * cosNum % cosDen != 0) return;

            // Ответ — десятичная дробь (точная).
            string answer = ((double)cosNum / cosDen).ToString("0.0#");

            // Дополнительная проверка, что ответ точный.
            if (!IsNiceDecimal(cosNum, cosDen)) return;

            td.InputData = new[] { AB.ToString(), BH.ToString() };
            td.Answer = new[] { answer };
        }

        /// <summary>
        /// Тип 2: вход содержит корень (AB и BH имеют одинаковый корень),
        /// но ответ — точная десятичная дробь.
        /// </summary>
        private void GenerateRootInput(TaskData td, Random rnd)
        {
            // Если AB = k·√m и BH = k·√m·cos, то cos = BH/AB — корни сокращаются.
            // Например: AB = 5√2, BH = 3√2 → cos = 3/5 = 0.6 ✅
            (int num, int den)[] cosValues = {
            (1, 2),    // 0.5
            (1, 4),    // 0.25
            (3, 4),    // 0.75
            (1, 5),    // 0.2
            (2, 5),    // 0.4
            (3, 5),    // 0.6
            (4, 5),    // 0.8
            (3, 10),   // 0.3
            (7, 10),   // 0.7
            (9, 10),   // 0.9
        };

            var (cosNum, cosDen) = cosValues[rnd.Next(cosValues.Length)];

            // Множитель для корня.
            int multiplier = rnd.Next(1, 4); // 1..3
            int k = cosDen * multiplier;

            // Выбираем m — число под корнем (не полный квадрат).
            int[] mValues = { 2, 3, 5, 6, 7, 10, 11, 13 };
            int m = mValues[rnd.Next(mValues.Length)];

            // AB = k·√m
            string abString = $"{k}√{m}";

            // BH = AB · cos = k·√m · cosNum/cosDen = (k·cosNum/cosDen)·√m = multiplier·cosNum·√m
            int bhOutside = multiplier * cosNum;
            string bhString = bhOutside == 1 ? $"√{m}" : $"{bhOutside}√{m}";

            // Ответ — десятичная дробь.
            string answer = ((double)cosNum / cosDen).ToString("0.0#");

            td.InputData = new[] { abString, bhString };
            td.Answer = new[] { answer };
        }

        /// <summary>
        /// Проверяет, даёт ли дробь num/den ТОЧНУЮ десятичную запись.
        /// </summary>
        private bool IsNiceDecimal(int num, int den)
        {
            int gcd = GCD(num, den);
            den /= gcd;
            while (den % 2 == 0) den /= 2;
            while (den % 5 == 0) den /= 5;
            return den == 1;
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

    /// <summary>
    /// Задача 5.10: В равнобедренном треугольнике ABC (AC = BC) дано основание AB и высота AH.
    /// Найти синус угла ACB.
    /// </summary>
    /// <remarks>
    /// sin(C) = 2 · sin(A) · cos(A).
    /// sin(A) = AH/AB, cos(A) = sqrt(1 − sin²(A)).
    /// Ответ — ТОЧНАЯ десятичная дробь (без округления и без корней).
    /// Входные данные могут быть целыми, дробями или корнями.
    /// </remarks>
    [TaskId("1.5.10")]
    public class Task10 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;

            // Случайно выбираем тип:
            // 0 — целые входные данные,
            // 1 — дробь во входных данных,
            // 2 — корень во входных данных (сокращается).
            int type = rnd.Next(3);

            switch (type)
            {
                case 0: GenerateIntegerInput(td, rnd); break;
                case 1: GenerateFractionInput(td, rnd); break;
                case 2: GenerateRootInput(td, rnd); break;
            }
        }

        /// <summary>
        /// Тип 1: входные данные — целые числа.
        /// sin(A) = AH/AB, cos(A) = sqrt(1 − sin²(A)).
        /// Ответ: sin(C) = 2·sin(A)·cos(A) = 0.96.
        /// </summary>
        private void GenerateIntegerInput(TaskData td, Random rnd)
        {
            // Пары (sinNum, sinDen, cosNum, cosDen) из пифагоровых троек.
            // sin(A) = sinNum/sinDen, cos(A) = cosNum/cosDen.
            // sin(C) = 2 · sinNum · cosNum / (sinDen · cosDen).
            (int sinNum, int sinDen, int cosNum, int cosDen, int sinCNum, int sinCDen)[] pairs = {
            (3, 5, 4, 5, 24, 25),   // sin A = 0.6, cos A = 0.8, sin C = 0.96
            (4, 5, 3, 5, 24, 25),   // sin A = 0.8, cos A = 0.6, sin C = 0.96
            (6, 10, 8, 10, 96, 100), // sin A = 0.6, cos A = 0.8, sin C = 0.96
            (8, 10, 6, 10, 96, 100), // sin A = 0.8, cos A = 0.6, sin C = 0.96
        };

            var (sinNum, sinDen, cosNum, cosDen, sinCNum, sinCDen) = pairs[rnd.Next(pairs.Length)];

            // Проверяем, что sin(C) — точная десятичная дробь.
            if (!IsNiceDecimal(sinCNum, sinCDen)) return;

            // AB должно быть кратно sinDen, чтобы AH = AB · sin(A) было целым.
            int multiplier = rnd.Next(1, 6); // 1..5
            int AB = sinDen * multiplier;
            int AH = AB * sinNum / sinDen;

            // Проверка: AH целое.
            if (AB * sinNum % sinDen != 0) return;

            // Ответ — десятичная дробь.
            string answer = ((double)sinCNum / sinCDen).ToString("0.0#");

            td.InputData = new[] { AB.ToString(), AH.ToString() };
            td.Answer = new[] { answer };
        }

        /// <summary>
        /// Тип 2: входные данные — обыкновенная дробь (sin A).
        /// </summary>
        private void GenerateFractionInput(TaskData td, Random rnd)
        {
            // Пары (sin A как строка, sinNum, sinDen, cosNum, cosDen, sinCNum, sinCDen).
            (string sinAStr, int sinNum, int sinDen, int cosNum, int cosDen, int sinCNum, int sinCDen)[] pairs = {
            ("3/5", 3, 5, 4, 5, 24, 25),   // sin A = 3/5 → sin C = 0.96
            ("4/5", 4, 5, 3, 5, 24, 25),   // sin A = 4/5 → sin C = 0.96
            ("6/10", 6, 10, 8, 10, 96, 100), // sin A = 6/10 → sin C = 0.96
            ("8/10", 8, 10, 6, 10, 96, 100), // sin A = 8/10 → sin C = 0.96
        };

            var (sinAStr, sinNum, sinDen, cosNum, cosDen, sinCNum, sinCDen) = pairs[rnd.Next(pairs.Length)];

            if (!IsNiceDecimal(sinCNum, sinCDen)) return;

            // AB должно быть кратно sinDen.
            int multiplier = rnd.Next(1, 6);
            int AB = sinDen * multiplier;
            int AH = AB * sinNum / sinDen;

            if (AB * sinNum % sinDen != 0) return;

            string answer = ((double)sinCNum / sinCDen).ToString("0.0#");

            td.InputData = new[] { AB.ToString(), sinAStr };
            td.Answer = new[] { answer };
        }

        /// <summary>
        /// Тип 3: вход содержит корень (AB и AH имеют одинаковый корень),
        /// но ответ — точная десятичная дробь.
        /// </summary>
        private void GenerateRootInput(TaskData td, Random rnd)
        {
            // Если AB = k·√m и AH = k·√m·sin(A), то sin(A) = AH/AB — корни сокращаются.
            // Например: AB = 5√2, AH = 3√2 → sin A = 3/5 → sin C = 0.96 ✅
            (int sinNum, int sinDen, int cosNum, int cosDen, int sinCNum, int sinCDen)[] pairs = {
            (3, 5, 4, 5, 24, 25),   // sin A = 3/5 → sin C = 0.96
            (4, 5, 3, 5, 24, 25),   // sin A = 4/5 → sin C = 0.96
        };

            var (sinNum, sinDen, cosNum, cosDen, sinCNum, sinCDen) = pairs[rnd.Next(pairs.Length)];

            if (!IsNiceDecimal(sinCNum, sinCDen)) return;

            // Множитель для корня.
            int multiplier = rnd.Next(1, 4);
            int k = sinDen * multiplier;

            // Выбираем m — число под корнем (не полный квадрат).
            int[] mValues = { 2, 3, 5, 6, 7, 10, 11, 13 };
            int m = mValues[rnd.Next(mValues.Length)];

            // AB = k·√m
            string abString = $"{k}√{m}";

            // AH = AB · sin(A) = k·√m · sinNum/sinDen = multiplier·sinNum·√m
            int ahOutside = multiplier * sinNum;
            string ahString = ahOutside == 1 ? $"√{m}" : $"{ahOutside}√{m}";

            // Ответ — десятичная дробь.
            string answer = ((double)sinCNum / sinCDen).ToString("0.0#");

            td.InputData = new[] { abString, ahString };
            td.Answer = new[] { answer };
        }

        /// <summary>
        /// Проверяет, даёт ли дробь num/den ТОЧНУЮ десятичную запись.
        /// </summary>
        private bool IsNiceDecimal(int num, int den)
        {
            int gcd = GCD(num, den);
            den /= gcd;
            while (den % 2 == 0) den /= 2;
            while (den % 5 == 0) den /= 5;
            return den == 1;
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
}