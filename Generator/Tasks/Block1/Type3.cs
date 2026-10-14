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
    /// <remarks>
    /// S = a * h_a = b * h_b, откуда h_b = (a * h_a) / b.
    /// Подбираем числа так, чтобы произведение делилось нацело на большую сторону.
    /// </remarks>
    [TaskId("1.3.1")]
    public class Task1 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;
            // Меньшая сторона a от 5 до 30
            int a = rnd.Next(5, 31);
            // Высота к меньшей стороне h_a от 3 до 20
            int h_a = rnd.Next(3, 21);
            // Большая сторона b: подбираем так, чтобы (a * h_a) делилось на b без периодичности.
            // Ищем делители числа (a * h_a), которые больше max(a, h_a).
            int area = a * h_a;
            int b = 0;
            // Перебираем возможные делители от a+1 до area
            var divisors = new List<int>();
            for (int i = Math.Max(a, h_a) + 1; i <= area; i++)
            {
                var x = 10.0 * area / i;
                if (Math.Abs(x - Math.Round(x)) < 1e-9)
                    divisors.Add(i);
            }
            b = divisors[rnd.Next(divisors.Count)];

            td.InputData = new[] { a.ToString(), h_a.ToString(), b.ToString() };
            td.Answer = new[] { ((double)area / b).ToString("##.##") };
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
            int a = rnd.Next(10, 31);
            // Высота к большей стороне h_a от 3 до a-6
            int h_a = rnd.Next(3, a - 5);
            // Меньшая сторона b: подбираем так, чтобы (a * h_a) делилось на b нацело.
            int area = a * h_a;
            var divisors = new List<int>();
            for (int i = h_a + 1; i < a; i++) // b должна быть меньше a и больше h_a.
            {
                var x = 10.0 * area / i;
                if (Math.Abs(x - Math.Round(x)) < 1e-9)
                    divisors.Add(i);
            }
            int b;
            if (divisors.Count > 0)
            {
                b = divisors[rnd.Next(divisors.Count)];
            }
            else
            {
                // если делителей нет, берем b = h_a (как крайний случай с пр/уг тр-ком)
                b = h_a;
            }

            td.InputData = new[] { a.ToString(), h_a.ToString(), b.ToString() };
            td.Answer = new[] { ((double)area / b).ToString("##.##") };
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
            td.Answer = new[] { (side * side / 4.0).ToString("###.##") };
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
            td.InputData = new[] { k.ToString() };
            td.Answer = new[] { (2 * k).ToString() };
        }
    }
}