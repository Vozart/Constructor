using Core;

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
    public class Task1 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;
            // Меньшая сторона a от 5 до 15
            int a = rnd.Next(5, 16);
            // Высота к меньшей стороне h_a от 3 до 10
            int h_a = rnd.Next(3, 11);
            // Большая сторона b: подбираем так, чтобы (a * h_a) делилось на b нацело.
            // Ищем делители числа (a * h_a), которые больше a.
            int area = a * h_a;
            int b = 0;
            // Перебираем возможные делители от a+1 до area
            var divisors = new List<int>();
            for (int i = a + 1; i <= area; i++)
            {
                if (area % i == 0)
                    divisors.Add(i);
            }
            // Если делителей нет (например, a=1, h_a=1), то b = area (хотя это не совсем "большая" сторона)
            // Но в наших диапазонах делители обычно есть.
            if (divisors.Count > 0)
            {
                b = divisors[rnd.Next(divisors.Count)];
            }
            else
            {
                // fallback: просто увеличим a, чтобы получить делитель
                b = area / 2;
                if (b <= a) b = area;
            }

            td.InputData = new[] { a.ToString(), h_a.ToString(), b.ToString() };
            td.Answer = new[] { (area / b).ToString() };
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
    public class Task4 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;
            // Большая сторона a от 10 до 30
            int a = rnd.Next(10, 31);
            // Высота к большей стороне h_a от 3 до 15
            int h_a = rnd.Next(3, 16);
            // Меньшая сторона b: подбираем так, чтобы (a * h_a) делилось на b нацело.
            int area = a * h_a;
            var divisors = new List<int>();
            for (int i = 2; i < a; i++) // b должна быть меньше a
            {
                if (area % i == 0)
                    divisors.Add(i);
            }
            int b;
            if (divisors.Count > 0)
            {
                b = divisors[rnd.Next(divisors.Count)];
            }
            else
            {
                // fallback: если делителей нет, берем b = a/2 (если делится) или 1
                b = a / 2;
                if (b == 0) b = 1;
                // Корректируем area, чтобы делилось
                area = b * (area / b); // на всякий случай
            }

            td.InputData = new[] { a.ToString(), h_a.ToString(), b.ToString() };
            td.Answer = new[] { (area / b).ToString() };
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
    public class Task5 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;
            // Боковая сторона от 6 до 30, чётная
            int side = rnd.Next(3, 16) * 2;

            td.InputData = new[] { side.ToString() };
            td.Answer = new[] { (side * side / 4).ToString() };
        }
    }

    /// <summary>
    /// Задача 3.6: В равностороннем треугольнике высота равна k * √3.
    /// Найти сторону треугольника.
    /// </summary>
    /// <remarks>
    /// h = (a * √3) / 2 => a = (2 * h) / √3 = 2k.
    /// </remarks>
    public class Task6 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;
            // Коэффициент k от 5 до 50
            int k = rnd.Next(5, 51);

            // Входные данные: коэффициент k (подразумевается, что высота = k√3)
            // В условии задачи обычно пишут "высота равна 45√3", поэтому передаем k.
            // Но для единообразия можно передавать строку "k√3" или просто k.
            // В сборнике ответ — целое число, поэтому передаем k, а в GUI уже подставят "√3".
            td.InputData = new[] { k.ToString() };
            td.Answer = new[] { (2 * k).ToString() };
        }
    }
}