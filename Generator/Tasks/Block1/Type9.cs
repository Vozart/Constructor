using Core;

namespace Generator.Tasks.Block1;

/// <summary>
/// Задачи типа 9: Расширенная теорема синусов.
/// Соответствуют задачам 9.1 из сборника (№239–242).
/// </summary>
public static class Type9
{
    /// <summary>
    /// Задача 9.1: В треугольнике ABC дана сторона AB и противолежащий угол C.
    /// Найти радиус описанной окружности.
    /// </summary>
    /// <remarks>
    /// По расширенной теореме синусов: AB / sin(C) = 2R => R = AB / (2 * sin(C)).
    /// В задачах угол C тупой: 120° или 135°.
    /// Если C = 120°, то AB = R√3, ответ R.
    /// Если C = 135°, то AB = R√2, ответ R.
    /// </remarks>
    public class Task1 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;
            // Выбираем угол C: 120° или 135°
            int[] angles = { 120, 135 };
            int angleC = angles[rnd.Next(angles.Length)];

            // Выбираем радиус R от 2 до 20
            int R = rnd.Next(2, 21);

            // Вычисляем AB = 2 * R * sin(C)
            // Если C = 120°, sin = √3/2, AB = R√3
            // Если C = 135°, sin = √2/2, AB = R√2
            // Вход: коэффициент при корне и угол.
            // Например, если AB = 3√2, то InputData = ["3", "135"].

            td.InputData = new[] { R.ToString(), angleC.ToString() };
            td.Answer = new[] { R.ToString() };
        }
    }
}