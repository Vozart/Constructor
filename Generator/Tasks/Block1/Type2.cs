using Core;
using Core.Content;

namespace Generator.Tasks.Block1;

/// <summary>
/// Задачи типа 2: Углы в четырёхугольниках (и связанные с ними углы в треугольниках).
/// Соответствуют задачам 2.1–2.5 из сборника.
/// </summary>
public static class Type2
{
    /// <summary>
    /// Задача 2.1: В треугольнике ABC дан угол A. 
    /// Найти угол DOE между высотами BD и CE, выходящими из вершин B и C.
    /// </summary>
    /// <remarks>
    /// Высоты BD и CE пересекаются в точке O. 
    /// В четырехугольнике AEOD углы E и D прямые (90°). 
    /// Сумма углов четырехугольника 360°, значит ∠DOE = 180° − ∠A.
    /// </remarks>
    [TaskId("1.2.1")]
    public class Task1 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;
            // Угол A от 10 до 80, чтобы треугольник был остроугольным (высоты падают на стороны)
            int angleA = rnd.Next(10, 80);

            td.InputData = new[] { angleA.ToString() };
            td.Answer = new[] { (180 - angleA).ToString() };
        }
    }

    /// <summary>
    /// Задача 2.2: В треугольнике ABC дан угол C. 
    /// Найти угол AOB между биссектрисами AD и BE, выходящими из вершин A и B.
    /// </summary>
    /// <remarks>
    /// ∠AOB = 90° + ∠C / 2. 
    /// Генерируем чётный угол C, чтобы ответ был целым числом.
    /// </remarks>
    [TaskId("1.2.2")]
    public class Task2 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;
            // Генерируем чётный угол C от 20 до 160
            int angleC = rnd.Next(10, 80) * 2;

            td.InputData = new[] { angleC.ToString() };
            td.Answer = new[] { (90 + angleC / 2).ToString() };
        }
    }

    /// <summary>
    /// Задача 2.3: В параллелограмме один угол больше другого на X градусов. 
    /// Найти меньший угол.
    /// </summary>
    /// <remarks>
    /// Сумма соседних углов параллелограмма 180°. 
    /// Меньший угол = (180° − разница) / 2. 
    /// Разница должна быть чётной для целого ответа.
    /// </remarks>
    [TaskId("1.2.3")]
    public class Task3 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;
            // Разница от 2 до 80, чётная
            int diff = rnd.Next(1, 40) * 2;

            td.InputData = new[] { diff.ToString() };
            td.Answer = new[] { ((180 - diff) / 2).ToString() };
        }
    }

    /// <summary>
    /// Задача 2.4: В параллелограмме один угол больше другого на X градусов. 
    /// Найти больший угол.
    /// </summary>
    /// <remarks>
    /// Больший угол = 180° − Меньший угол = (180° + разница) / 2.
    /// </remarks>
    [TaskId("1.2.4")]
    public class Task4 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;
            // Разница от 2 до 80, чётная
            int diff = rnd.Next(1, 40) * 2;

            td.InputData = new[] { diff.ToString() };
            td.Answer = new[] { ((180 + diff) / 2).ToString() };
        }
    }

    /// <summary>
    /// Задача 2.5: В ромбе ABCD дан угол A. 
    /// Найти угол BDC между диагональю BD и стороной CD.
    /// </summary>
    /// <remarks>
    /// Диагональ BD является биссектрисой угла B. 
    /// ∠B = 180° − ∠A. 
    /// ∠BDC = ∠B / 2 = (180° − ∠A) / 2. 
    /// Угол A должен быть чётным для целого ответа.
    /// </remarks>
    [TaskId("1.2.5")]
    public class Task5 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;
            // Угол A от 20 до 160, чётный
            int angleA = rnd.Next(10, 80) * 2;

            td.InputData = new[] { angleA.ToString() };
            td.Answer = new[] { ((180 - angleA) / 2).ToString() };
        }
    }
}