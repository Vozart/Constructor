using Core;

namespace Generator.Tasks.Block1;

/// <summary>
/// Задачи типа 7: Вписанная окружность.
/// Соответствуют задачам 7.1–7.5 из сборника.
/// </summary>
public static class Type7
{
    /// <summary>
    /// Задача 7.1: В четырёхугольник ABCD вписана окружность.
    /// Даны три стороны. Найти четвёртую.
    /// </summary>
    /// <remarks>
    /// AB + CD = BC + AD.
    /// Если даны AB, BC, AD, то CD = BC + AD − AB.
    /// Генерируем три стороны так, чтобы четвёртая была положительной.
    /// </remarks>
    public class Task1 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;
            // Выбираем случайный вариант: какую сторону ищем
            int variant = rnd.Next(3); // 0: CD, 1: AD, 2: BC

            int AB, BC, CD, AD;

            if (variant == 0)
            {
                // Ищем CD. Даны AB, BC, AD.
                AB = rnd.Next(5, 20);
                BC = rnd.Next(5, 20);
                AD = rnd.Next(5, 20);
                // CD = BC + AD - AB, должно быть > 0
                CD = BC + AD - AB;
                while (CD <= 0)
                {
                    AB = rnd.Next(5, 20);
                    BC = rnd.Next(5, 20);
                    AD = rnd.Next(5, 20);
                    CD = BC + AD - AB;
                }
                td.InputData = new[] { AB.ToString(), BC.ToString(), AD.ToString() };
                td.Answer = new[] { CD.ToString() };
            }
            else if (variant == 1)
            {
                // Ищем AD. Даны AB, BC, CD.
                AB = rnd.Next(5, 20);
                BC = rnd.Next(5, 20);
                CD = rnd.Next(5, 20);
                AD = AB + CD - BC;
                while (AD <= 0)
                {
                    AB = rnd.Next(5, 20);
                    BC = rnd.Next(5, 20);
                    CD = rnd.Next(5, 20);
                    AD = AB + CD - BC;
                }
                td.InputData = new[] { AB.ToString(), BC.ToString(), CD.ToString() };
                td.Answer = new[] { AD.ToString() };
            }
            else
            {
                // Ищем BC. Даны AB, CD, AD.
                AB = rnd.Next(5, 20);
                CD = rnd.Next(5, 20);
                AD = rnd.Next(5, 20);
                BC = AB + CD - AD;
                while (BC <= 0)
                {
                    AB = rnd.Next(5, 20);
                    CD = rnd.Next(5, 20);
                    AD = rnd.Next(5, 20);
                    BC = AB + CD - AD;
                }
                td.InputData = new[] { AB.ToString(), CD.ToString(), AD.ToString() };
                td.Answer = new[] { BC.ToString() };
            }
        }
    }

    /// <summary>
    /// Задача 7.2: В четырёхугольник ABCD вписана окружность.
    /// Даны AB и CD. Найти периметр.
    /// </summary>
    /// <remarks>
    /// P = 2 * (AB + CD).
    /// </remarks>
    public class Task2 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;
            int AB = rnd.Next(5, 30);
            int CD = rnd.Next(5, 30);
            td.InputData = new[] { AB.ToString(), CD.ToString() };
            td.Answer = new[] { (2 * (AB + CD)).ToString() };
        }
    }

    /// <summary>
    /// Задача 7.3: В четырёхугольник ABCD вписана окружность.
    /// Дан периметр и AB. Найти CD.
    /// </summary>
    /// <remarks>
    /// P = 2 * (AB + CD) => CD = P/2 − AB.
    /// P должно быть чётным и больше 2*AB.
    /// </remarks>
    public class Task3 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;
            int AB = rnd.Next(5, 20);
            // P = 2 * (AB + CD). Пусть CD от 5 до 20, тогда P от 2*(AB+5) до 2*(AB+20).
            int CD = rnd.Next(5, 21);
            int P = 2 * (AB + CD);
            td.InputData = new[] { P.ToString(), AB.ToString() };
            td.Answer = new[] { CD.ToString() };
        }
    }

    /// <summary>
    /// Задача 7.4: Прямоугольная трапеция описана около окружности.
    /// Дан периметр и большая боковая сторона. Найти радиус окружности.
    /// </summary>
    /// <remarks>
    /// В прямоугольной трапеции меньшая боковая сторона = высота = 2r.
    /// P = 2 * (c + d), где c — большая боковая, d — меньшая (высота).
    /// d = P/2 − c. r = d/2 = (P/2 − c)/2 = P/4 − c/2.
    /// Генерируем так, чтобы d было чётным (тогда r целое).
    /// </remarks>
    public class Task4 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;
            // Большая боковая c от 5 до 20
            int c = rnd.Next(5, 21);
            // Меньшая боковая d (высота) от 2 до 20, чётная
            int d = rnd.Next(1, 11) * 2;
            // P = 2 * (c + d)
            int P = 2 * (c + d);
            // r = d / 2
            int r = d / 2;

            td.InputData = new[] { P.ToString(), c.ToString() };
            td.Answer = new[] { r.ToString() };
        }
    }

    /// <summary>
    /// Задача 7.5: Трапеция описана около окружности.
    /// Даны боковые стороны. Найти среднюю линию.
    /// </summary>
    /// <remarks>
    /// В описанной трапеции сумма оснований = сумме боковых сторон.
    /// m = (a + b) / 2 = (c + d) / 2.
    /// Сумма боковых сторон должна быть чётной.
    /// </remarks>
    public class Task5 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;
            int c = rnd.Next(5, 25);
            int d = rnd.Next(5, 25);
            // Сумма c + d должна быть чётной
            if ((c + d) % 2 != 0)
                d++; // корректируем

            int m = (c + d) / 2;
            td.InputData = new[] { c.ToString(), d.ToString() };
            td.Answer = new[] { m.ToString() };
        }
    }
}