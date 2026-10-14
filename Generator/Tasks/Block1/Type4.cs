using Core;
using Core.Content;

namespace Generator.Tasks.Block1;

/// <summary>
/// Задачи типа 4: Подобные треугольники.
/// Соответствуют задачам 4.1–4.4 из сборника.
/// </summary>
public static class Type4
{
    /// <summary>
    /// Задача 4.1: Дана площадь треугольника ABC. DE — средняя линия, параллельная AB.
    /// Найти площадь треугольника CDE.
    /// </summary>
    /// <remarks>
    /// Треугольник CDE подобен CAB с коэффициентом 1/2, поэтому S_CDE = S_ABC / 4.
    /// Генерируем площадь, кратную 4.
    /// </remarks>
    [TaskId("1.4.1")]
    public class Task1 : ITask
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
    /// Задача 4.2: Дана площадь треугольника ABC. DE — средняя линия, параллельная AB.
    /// Найти площадь трапеции ABDE.
    /// </summary>
    /// <remarks>
    /// S_ABDE = S_ABC - S_CDE = S - S/4 = 3S/4.
    /// Генерируем площадь, кратную 4.
    /// </remarks>
    [TaskId("1.4.2")]
    public class Task2 : ITask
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
    /// Задача 4.3: Дана площадь треугольника CDE. DE — средняя линия, параллельная AB.
    /// Найти площадь треугольника ABC.
    /// </summary>
    /// <remarks>
    /// S_ABC = 4 * S_CDE.
    /// </remarks>
    [TaskId("1.4.3")]
    public class Task3 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;
            // Площадь CDE от 5 до 50
            int areaCde = rnd.Next(5, 51);

            td.InputData = new[] { areaCde.ToString() };
            td.Answer = new[] { (4 * areaCde).ToString() };
        }
    }

    /// <summary>
    /// Задача 4.4: Даны основания трапеции. Найдите больший из отрезков, 
    /// на которые делит среднюю линию одна из её диагоналей.
    /// </summary>
    /// <remarks>
    /// Диагональ делит среднюю линию на отрезки, равные половинам оснований.
    /// Больший отрезок = max(a, b) / 2.
    /// Генерируем основания так, чтобы большее было чётным.
    /// </remarks>
    [TaskId("1.4.4")]
    public class Task4 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;
            // Генерируем два разных основания
            int a = rnd.Next(2, 20);
            int b = rnd.Next(2, 20);
            // Убедимся, что они разные
            while (a == b)
            {
                b = rnd.Next(2, 20);
            }
            // Определяем большее и меньшее
            int larger = Math.Max(a, b);
            int smaller = Math.Min(a, b);
            // Делаем большее основание чётным, чтобы ответ был целым
            if (larger % 2 != 0)
            {
                larger++; // увеличиваем на 1, чтобы стало чётным
            }
            // Перемешиваем порядок для входа
            int base1 = rnd.Next(2) == 0 ? smaller : larger;
            int base2 = (base1 == smaller) ? larger : smaller;

            td.InputData = new[] { base1.ToString(), base2.ToString() };
            td.Answer = new[] { (larger / 2).ToString() };
        }
    }
}