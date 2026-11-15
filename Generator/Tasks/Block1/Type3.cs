using System.Runtime.Intrinsics.X86;
using Core;
using Core.Content;

namespace Generator.Tasks.Block1;

/// <summary>
/// Задачи типа 3: Площадь и теорема Пифагора.
/// Соответствуют задачам 3.1–3.6 из сборника.
/// </summary>
public static class Type3
{
    /// <summary>
    /// Задача 3.1: В параллелограмме даны стороны и высота, опущенная на меньшую сторону.
    /// Найти высоту, опущенную на большую сторону.
    /// </summary>
    [TaskId("1.3.1")]
    public class Task1 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;

            int a, h_a, b, h_b;

            // Перегенерируем, пока не найдём корректную пару (a, b, h_a, h_b)
            // с b > a и h_b >= 2.
            while (true)
            {
                a = rnd.Next(10, 21);   // меньшая сторона 10..20
                h_a = rnd.Next(3, 11);  // высота к ней 3..10

                int area = a * h_a;

                // Кандидаты в b: делители area, строго больше a и не больше area/2
                // (чтобы h_b = area/b было >= 2).
                var divisors = new List<int>();
                for (int i = a + 1; i <= area / 2; i++)
                {
                    if (area % i == 0)
                        divisors.Add(i);
                }

                if (divisors.Count == 0)
                    continue; // нет подходящего b — пробуем другие a, h_a

                b = divisors[rnd.Next(divisors.Count)];
                h_b = area / b;

                // Страховка: h_b >= 2 и b > a
                if (b > a && h_b >= 2)
                    break;
            }

            // Порядок полей — как ожидает тест: [a, h_a, b]
            td.InputData = new[] { a.ToString(), h_a.ToString(), b.ToString() };
            td.Answer = new[] { h_b.ToString() };
        }
    }

    /// <summary>
    /// Задача 3.2: В параллелограмме ABCD дана площадь. Точка F — середина стороны CD.
    /// Найти площадь треугольника AFD.
    /// </summary>
    /// <remarks>
    /// Площадь треугольника AFD = S_парал / 4.
    /// Генерируем площадь, кратную 4.
    /// </remarks>
    [TaskId("1.3.2")]
    public class Task2 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;
            // Площадь от 20 до 200, кратная 4
            int area = rnd.Next(5, 51) * 4;

            td.InputData = new[] { area.ToString() };
            td.Answer = new[] { (area / 4).ToString() };
        }
    }

    /// <summary>
    /// Задача 3.3: В параллелограмме ABCD дана площадь. Точка F — середина стороны CD.
    /// Найти площадь трапеции ABCF.
    /// </summary>
    /// <remarks>
    /// Площадь трапеции = S_парал - S_треугольника = S - S/4 = 3S/4.
    /// Генерируем площадь, кратную 4.
    /// </remarks>
    [TaskId("1.3.3")]
    public class Task3 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;
            // Площадь от 20 до 200, кратная 4
            int area = rnd.Next(5, 51) * 4;

            td.InputData = new[] { area.ToString() };
            td.Answer = new[] { (3 * area / 4).ToString() };
        }
    }

    /// <summary>
    /// Задача 3.4: В треугольнике даны две стороны и высота, опущенная на большую сторону.
    /// Найти высоту, опущенную на меньшую сторону.
    /// </summary>
    /// <remarks>
    /// S = (1/2) * a * h_a = (1/2) * b * h_b, откуда h_b = (a * h_a) / b.
    /// a — большая сторона, b — меньшая.
    /// </remarks>
    [TaskId("1.3.4")]
    public class Task4 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;
            // Большая сторона a от 10 до 30
            int a, h_a, b;
            int area;
            do
            {
                a = rnd.Next(10, 31);            // большая сторона
                h_a = rnd.Next(3, a - 5);        // высота к большей
                area = a * h_a;

                var divisors = new List<int>();
                for (int i = h_a + 1; i < a; i++)   // b ∈ (h_a, a) — меньше a и больше h_a
                    if (area % i == 0) divisors.Add(i);

                if (divisors.Count == 0) { b = 0; continue; }  // retry
                b = divisors[rnd.Next(divisors.Count)];
            } while (b == 0);

            td.InputData = new[] { a.ToString(), h_a.ToString(), b.ToString() };
            td.Answer = new[] { (area / b).ToString() };   // целое, т.к. b | area
        }
    }

    /// <summary>
    /// Задача 3.5: В равнобедренном треугольнике угол при вершине равен 30°, 
    /// боковая сторона равна side. Найти площадь.
    /// </summary>
    /// <remarks>
    /// S = (1/2) * side² * sin(30°) = (1/2) * side² * (1/2) = side² / 4.
    /// Генерируем чётную боковую сторону.
    /// </remarks>
    [TaskId("1.3.5")]
    public class Task5 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;
            // Боковая сторона от 6 до 30
            int side = rnd.Next(6, 31);

            td.InputData = new[] { side.ToString() };
            td.Answer = new[] {    (side * side / 4.0).ToString(System.Globalization.CultureInfo.InvariantCulture)
};
        }
    }

    /// <summary>
    /// Задача 3.6: В равностороннем треугольнике высота равна k * √3.
    /// Найти сторону треугольника.
    /// </summary>
    /// <remarks>
    /// h = (a * √3) / 2 => a = (2 * h) / √3 = 2k.
    /// </remarks>
    [TaskId("1.3.6")]
    public class Task6 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;
            // Коэффициент k от 5 до 50
            int k = rnd.Next(5, 51);

            // Входные данные: коэффициент k (высота = k√3)
            // В условии задачи обычно пишут "высота равна 45√3", поэтому передаем k.
            td.InputData = new[] { $"{k.ToString()}√3" };
            td.Answer = new[] { (2 * k).ToString() };
        }
    }
}