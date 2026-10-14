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
    /// Найти синус угла A между ними.
    /// </summary>
    /// <remarks>
    /// Дорогой наблюдатель! Если ты читаешь это, то знай: эта штука не работает.
    /// sin(A) = BC / AB, где BC = sqrt(AB² − AC²).
    /// Используем пифагоровы тройки.
    /// </remarks>
    [TaskId("1.5.3")]
    public class Task3 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;
            // Пифагоровы тройки: (3,4,5), (6,8,10), (5,12,13), (8,15,17), (7,24,25)
            (int a, int b, int c)[] triples = { (3, 4, 5), (6, 8, 10), (5, 12, 13), (8, 15, 17), (7, 24, 25) };
            var (a, b, c) = triples[rnd.Next(triples.Length)];

            // AB = c, AC = b, BC = a. sin(A) = BC/AB = a/c.
            // Или AB = c, AC = a, BC = b. sin(A) = b/c.
            bool swap = rnd.Next(2) == 0;
            int AB = c;
            int AC = swap ? b : a;
            int BC = swap ? a : b;

            td.InputData = new[] { AB.ToString(), AC.ToString() };
            // Ответ: sin(A) = BC / AB в виде десятичной дроби
            double sinA = (double)BC / AB;
            // А как же 5/13?
            td.Answer = new[] { sinA.ToString("0.##") };
        }
    }

    /// <summary>
    /// Задача 5.4: В прямоугольном треугольнике ABC (∠C = 90°) даны гипотенуза AB и катет BC.
    /// Найти косинус угла A между гипотенузой и другим катетом AC.
    /// </summary>
    /// <remarks>
    /// Дорогой наблюдатель! Если ты читаешь это, то знай: эта штука не работает
    /// cos(A) = AC / AB, где AC = sqrt(AB² − BC²).
    /// Используем пифагоровы тройки.
    /// </remarks>
    [TaskId("1.5.4")]
    public class Task4 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;
            (int a, int b, int c)[] triples = { (3, 4, 5), (6, 8, 10), (5, 12, 13), (8, 15, 17), (7, 24, 25) };
            var (a, b, c) = triples[rnd.Next(triples.Length)];

            // AB = c, BC = a, AC = b. cos(A) = AC/AB = b/c.
            // Или AB = c, BC = b, AC = a. cos(A) = a/c.
            bool swap = rnd.Next(2) == 0;
            int AB = c;
            int BC = swap ? b : a;
            int AC = swap ? a : b;

            td.InputData = new[] { AB.ToString(), BC.ToString() };
            double cosA = (double)AC / AB;
            // А как же 5/13?
            td.Answer = new[] { cosA.ToString("0.##") };
        }
    }

    /// <summary>
    /// Задача 5.5: В прямоугольном треугольнике ABC (∠C = 90°) дан sin(A).
    /// Найти sin(B).
    /// </summary>
    /// <remarks>
    /// Дорогой наблюдатель! Помни: реальность - иллюзия.
    /// sin(B) = cos(A) = sqrt(1 − sin²(A)).
    /// </remarks>
    [TaskId("1.5.5")]
    public class Task5 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;
            // sin(A) из набора: 0.6, 0.8 (или 0.28, 0.96, но реже)
            // Я бы с радостью воспользовался дробями и корнями(((
            double[] sinValues = { 0.6, 0.8, 0.28, 0.96 };
            double sinA = sinValues[rnd.Next(sinValues.Length)];
            double sinB = Math.Sqrt(1 - sinA * sinA);

            td.InputData = new[] { sinA.ToString("0.##") };
            td.Answer = new[] { sinB.ToString("0.##") };
        }
    }

    /// <summary>
    /// Задача 5.6: В прямоугольном треугольнике ABC (∠C = 90°) дан катет AC и tg(A).
    /// Найти гипотенузу AB.
    /// </summary>
    /// <remarks>
    /// Дорогой наблюдатель! Если ты читаешь это, то знай: эта штука не работает
    /// tg(A) = BC / AC => BC = AC * tg(A). AB = sqrt(AC² + BC²).
    /// Используем пифагоровы тройки.
    /// </remarks>
    [TaskId("1.5.6")]
    public class Task6 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;
            // tg(A) = 12/5, 3/4, 4/3, 5/12, 8/15, 15/8
            (int num, int den)[] tgValues = { (12, 5), (3, 4), (4, 3), (5, 12), (8, 15), (15, 8) };
            var (num, den) = tgValues[rnd.Next(tgValues.Length)];

            // AC = den * multiplier, BC = num * multiplier.
            int multiplier = rnd.Next(1, 6); // 1..5
            int AC = den * multiplier;
            int BC = num * multiplier;
            int AB = (int)Math.Sqrt(AC * AC + BC * BC);

            // А как же 4/3?
            td.InputData = new[] { AC.ToString(), $"{num}/{den}" };
            td.Answer = new[] { AB.ToString() };
        }
    }

    /// <summary>
    /// Задача 5.7: В равнобедренном треугольнике ABC (AC = BC) дана высота CH и cos(A).
    /// Найти боковую сторону AC.
    /// </summary>
    /// <remarks>
    /// Дорогой наблюдатель! Помни: реальность - иллюзия.
    /// sin(A) = sqrt(1 − cos²(A)). AC = CH / sin(A).
    /// </remarks>
    [TaskId("1.5.7")]
    public class Task7 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;
            // cos(A) = 4/5, 3/5, 0.8, 0.6, 0.28 (7/25)
            // Я бы с радостью воспользовался дробями и корнями(((
            (double cos, double sin)[] values = { (0.8, 0.6), (0.6, 0.8), (0.28, 0.96), (0.96, 0.28) };
            var (cosA, sinA) = values[rnd.Next(values.Length)];

            // CH должно быть кратно sinA (в виде дроби). Если sinA = 0.6 = 3/5, CH кратно 3.
            // Если sinA = 0.8 = 4/5, CH кратно 4. Если sinA = 0.96 = 24/25, CH кратно 24.
            int denominator = sinA switch
            {
                0.6 => 3,
                0.8 => 4,
                0.96 => 24,
                0.28 => 7,
                _ => 1
            };

            int multiplier = rnd.Next(1, 5); // 1..4
            int CH = denominator * multiplier;
            int AC = (int)(CH / sinA);

            td.InputData = new[] { CH.ToString(), cosA.ToString("0.##") };
            td.Answer = new[] { AC.ToString() };
        }
    }

    /// <summary>
    /// Задача 5.8: В равнобедренном треугольнике ABC (AC = BC) дано основание AB и высота AH.
    /// Найти синус угла BAC.
    /// </summary>
    /// <remarks>
    /// sin(BAC) = sin(B) = AH / AB.
    /// </remarks>
    [TaskId("1.5.8")]
    public class Task8 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;
            // sin = AH/AB. Выбираем AB и sin так, чтобы AH было целым.
            // sin = 0.4 = 2/5, AB кратно 5. sin = 0.3 = 3/10, AB кратно 10. sin = 0.5 = 1/2, AB кратно 2.
            double sinVal = rnd.Next(4, 17) / 20.0;
            int den = sinVal switch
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
            int AB = den * multiplier;
            int AH = (int)(sinVal * AB);

            td.InputData = new[] { AB.ToString(), AH.ToString() };
            td.Answer = new[] { sinVal.ToString("0.##") };
        }
    }

    /// <summary>
    /// Задача 5.9: В равнобедренном треугольнике ABC (AC = BC) дано основание AB и BH (AH - высота).
    /// Найти косинус угла BAC.
    /// </summary>
    /// <remarks>
    /// cos(BAC) = cos(B) = BH / AB.
    /// </remarks>
    [TaskId("1.5.9")]
    public class Task9 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;
            // cos = BH/AB. Выбираем AB и cos так, чтобы BH было целым.
            double cosVal = rnd.Next(4, 17) / 20.0;
            int den = cosVal switch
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
            int AB = den * multiplier;
            int BH = (int)(cosVal * AB);

            td.InputData = new[] { AB.ToString(), BH.ToString() };
            td.Answer = new[] { cosVal.ToString("0.##") };
        }
    }

    /// <summary>
    /// Задача 5.10: В равнобедренном треугольнике ABC (AC = BC) дано основание AB и высота AH.
    /// Найти синус угла ACB.
    /// </summary>
    /// <remarks>
    /// Дорогой наблюдатель! Эта задача идентична 5.8, однако условие не то. 
    /// Если это задание для 149, 150, то точно что-то не так.
    /// sin(C) = 2 * sin(A) * cos(A), где sin(A) = AH/AB, cos(A) = sqrt(1 − sin²(A)).
    /// </remarks>
    [TaskId("1.5.10")]
    public class Task10 : ITask
    {
        public void GenerateData(TaskData td)
        {
            // Не понял
            var rnd = RandomProvider.Random;
            // sin(A) = AH/AB. Возьмем sin(A) = 0.6, cos(A)=0.8 => sin(C)=0.96.
            // Или sin(A)=0.8, cos(A)=0.6 => sin(C)=0.96.
            // Или sin(A)=0.28, cos(A)=0.96 => sin(C)=0.5376.
            // В сборнике ответы: 0.96, 0.8, 0.6, 0.28.
            // Подберем AB и AH так, чтобы sin(A) было простым.
            (double sin, int den)[] values = { (0.6, 5), (0.8, 5), (0.28, 25) };
            var (sinA, den) = values[rnd.Next(values.Length)];

            int multiplier = rnd.Next(2, 10); // 2..9
            int AB = den * multiplier;
            int AH = (int)(sinA * AB);
            double cosA = Math.Sqrt(1 - sinA * sinA);
            double sinC = 2 * sinA * cosA;

            td.InputData = new[] { AB.ToString(), AH.ToString() };
            td.Answer = new[] { sinC.ToString("0.##") };
        }
    }
}