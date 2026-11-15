using Core;
using Core.Content;

namespace Generator.Tasks.Block1;

/// <summary>
/// Задачи типа 9: Расширенная теорема синусов.
/// Соответствуют задачам 9.1 из сборника (№239–242).
/// </summary>
public static class Type9
{
    /// <summary>
    /// Задача 9.1: В треугольнике ABC дана сторона AB и противолежащий угол C.
    /// Найти радиус описанной окружности R = AB / (2·sin C).
    /// (№239–242)
    /// </summary>
    [TaskId("1.9.1")]
    public class Task1 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;
            int R = rnd.Next(2, 21);

            // Для каждого угла: AB = R·(2·sinC) — красивое выражение
            // 30/150: AB = R
            // 45/135: AB = R√2
            // 60/120: AB = R√3
            // 90:     AB = 2R
            (int angle, string ab)[] options =
            {
            (30,  R.ToString()),
            (150, R.ToString()),
            (45,  $"{R}√2"),
            (135, $"{R}√2"),
            (60,  $"{R}√3"),
            (120, $"{R}√3"),
            (90,  (2 * R).ToString()),
        };
            var (angleC, abString) = options[rnd.Next(options.Length)];

            td.InputData = new[] { abString, angleC.ToString() };
            td.Answer = new[] { R.ToString() };
        }
    }
}