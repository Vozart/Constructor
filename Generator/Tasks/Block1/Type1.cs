using Core;
using Core.Content;

namespace Generator.Tasks.Block1;
/// <summary>
/// Задачи типа 1: Углы в треугольниках (и связанные с ними углы в четырёхугольниках).
/// Соответствуют задачам 1.1–1.12 из сборника.
/// </summary>
public static class Type1
{
    /// <summary>
    /// Задача 1.1.1: в р/б треугольнике ABC (AC = BC) дан угол A при основании.
    /// Найти угол C при вершине. (№1–4 сборника)
    /// </summary>
    /// <remarks>∠C = 180° − 2·∠A. Вход: [10°, 80°].</remarks>
    [TaskId("1.1.1")]
    public class Task1 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;
            int inputAngle = rnd.Next(10, 81);
            td.InputData = new[] { inputAngle.ToString() };
            td.Answer = new[] { (180 - 2 * inputAngle).ToString() };
        }
    }

    /// <summary>
    /// Задача 1.1.2: в р/б треугольнике дан угол C при вершине.
    /// Найти угол A при основании. (№5–8)
    /// </summary>
    /// <remarks>∠A = (180° − ∠C)/2. ∠C — чётный, чтобы ответ был целым.</remarks>
    [TaskId("1.1.2")]
    public class Task2 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;
            int inputAngle = rnd.Next(5, 81) * 2;   // 10..160, чётный
            td.InputData = new[] { inputAngle.ToString() };
            td.Answer = new[] { ((180 - inputAngle) / 2).ToString() };
        }
    }

    /// <summary>
    /// Задача 1.1.3: в р/б треугольнике дан внешний угол при основании.
    /// Найти угол C при вершине. (№9–12)
    /// </summary>
    /// <remarks>Внешний угол при B = 180° − ∠B. Ответ: ∠C = 2·внеш − 180°. Вход: [100°, 160°].</remarks>
    [TaskId("1.1.3")]
    public class Task3 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;
            int inputAngle = rnd.Next(100, 161);
            td.InputData = new[] { inputAngle.ToString() };
            td.Answer = new[] { (2 * inputAngle - 180).ToString() };
        }
    }

    /// <summary>
    /// Задача 1.1.4: в р/б треугольнике дан угол C при вершине.
    /// Найти внешний угол при основании. (№13–16)
    /// </summary>
    /// <remarks>Внешний = 90° + ∠C/2. ∠C — чётный.</remarks>
    [TaskId("1.1.4")]
    public class Task4 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;
            int inputAngle = rnd.Next(10, 81) * 2;
            td.InputData = new[] { inputAngle.ToString() };
            td.Answer = new[] { (90 + inputAngle / 2).ToString() };
        }
    }

    /// <summary>
    /// Задача 1.1.5: в пр/уг треугольнике ABC (∠C = 90°) CD — медиана.
    /// Дан угол B. Найти угол ACD. (№17–20)
    /// </summary>
    /// <remarks>∠ACD = 90° − ∠B. Вход: [5°, 84°].</remarks>
    [TaskId("1.1.5")]
    public class Task5 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;
            int inputAngle = rnd.Next(5, 85);
            td.InputData = new[] { inputAngle.ToString() };
            td.Answer = new[] { (90 - inputAngle).ToString() };
        }
    }

    /// <summary>
    /// Задача 1.1.6: в пр/уг треугольнике дан острый угол B.
    /// Найти угол между биссектрисой CD и медианой CM из прямого угла C. (№21–24)
    /// </summary>
    /// <remarks>Вход: [5°, 40°], чтобы ответ был положительным.</remarks>
    [TaskId("1.1.6")]
    public class Task6 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;
            int inputAngle = rnd.Next(5, 41);
            td.InputData = new[] { inputAngle.ToString() };
            td.Answer = new[] { (45 - inputAngle).ToString() };
        }
    }

    /// <summary>
    /// Задача 1.1.7: в пр/уг треугольнике дан угол между биссектрисой и медианой
    /// из прямого угла. Найти меньший острый угол. (№25–28)
    /// </summary>
    /// <remarks>Меньший угол = 45° − x при x ∈ (0°, 45°).</remarks>
    [TaskId("1.1.7")]
    public class Task7 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;
            int inputAngle = rnd.Next(5, 41);
            td.InputData = new[] { inputAngle.ToString() };
            td.Answer = new[] { (45 - inputAngle).ToString() };
        }
    }

    /// <summary>
    /// Задача 1.1.8: в пр/уг треугольнике дан острый угол B.
    /// Найти угол между высотой CH и биссектрисой CD из прямого угла C. (№29–32)
    /// </summary>
    /// <remarks>|45° − ∠B|. </remarks>
    [TaskId("1.1.8")]
    public class Task8 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;
            int inputAngle = rnd.Next(5, 41);
            td.InputData = new[] { inputAngle.ToString() };
            td.Answer = new[] { (45 - inputAngle).ToString() };
        }
    }

    /// <summary>
    /// Задача 1.1.9: в пр/уг треугольнике дан угол между высотой и биссектрисой
    /// из прямого угла. Найти меньший острый угол. (№33–36)
    /// </summary>
    /// <remarks>Меньший угол = 45° − x при x ∈ (0°, 45°). Совпадает с 1.1.7.</remarks>
    [TaskId("1.1.9")]
    public class Task9 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;
            int inputAngle = rnd.Next(5, 40);
            td.InputData = new[] { inputAngle.ToString() };
            td.Answer = new[] { (45 - inputAngle).ToString() };
        }
    }

    /// <summary>
    /// Задача 1.1.10: в пр/уг треугольнике дан один острый угол.
    /// Найти угол между высотой и медианой из прямого угла. (№37–44)
    /// </summary>
    /// <remarks>|90° − 2α|. Вход: [5°, 39°] — ответ положительный.</remarks>
    [TaskId("1.1.10")]
    public class Task10 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;
            int inputAngle = rnd.Next(5, 40);
            td.InputData = new[] { inputAngle.ToString() };
            td.Answer = new[] { (90 - 2 * inputAngle).ToString() };
        }
    }

    /// <summary>
    /// Задача 1.1.11: в треугольнике ABC даны ∠C и ∠BAD (AD — биссектриса).
    /// Найти ∠ADB. (№45–48)
    /// </summary>
    /// <remarks>∠ADB = ∠BAD + ∠C (внешний угол тр-ка ADC).</remarks>
    [TaskId("1.1.11")]
    public class Task11 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;
            int bad = rnd.Next(10, 60);              // ∠BAD
            int maxC = 160 - 2 * bad;                // чтобы ∠B = 180 − 2·BAD − C был > 0
            int c = rnd.Next(20, maxC);              // ∠C
            td.InputData = new[] { c.ToString(), bad.ToString() };
            td.Answer = new[] { (bad + c).ToString() };
        }
    }

    /// <summary>
    /// Задача 1.1.12: в треугольнике ABC даны ∠C и ∠CAD (AD — биссектриса).
    /// Найти ∠B. (№49–52)
    /// </summary>
    /// <remarks>∠B = 180° − 2·∠CAD − ∠C.</remarks>
    [TaskId("1.1.12")]
    public class Task12 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;
            int cad = rnd.Next(10, 60);
            int maxC = 160 - 2 * cad;
            int c = rnd.Next(20, maxC);
            td.InputData = new[] { c.ToString(), cad.ToString() };
            td.Answer = new[] { (180 - 2 * cad - c).ToString() };
        }
    }
}