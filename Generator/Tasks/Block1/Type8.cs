using Core;
using Core.Content;

namespace Generator.Tasks.Block1;

/// <summary>
/// Задачи типа 8: Описанная окружность (вписанные четырёхугольники).
/// Соответствуют задачам 8.1–8.6 из сборника.
/// </summary>
public static class Type8
{
    /// <summary>
    /// Задача 8.1: ABCD вписан в окружность. Даны углы ABD и CAD.
    /// Найти угол ABC.
    /// </summary>
    /// <remarks>
    /// ∠ABC = ∠ABD + ∠CAD.
    /// </remarks>
    [TaskId("1.8.1")]
    public class Task1 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;
            int ABD = rnd.Next(20, 80);
            int CAD = rnd.Next(20, 80);

            td.InputData = new[] { ABD.ToString(), CAD.ToString() };
            td.Answer = new[] { (ABD + CAD).ToString() };
        }
    }

    /// <summary>
    /// Задача 8.2: ABCD вписан в окружность. Даны углы ABC и CAD.
    /// Найти угол ABD.
    /// </summary>
    /// <remarks>
    /// ∠ABD = ∠ABC − ∠CAD.
    /// </remarks>
    [TaskId("1.8.2")]
    public class Task2 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;
            // ∠CAD от 20 до 80
            int CAD = rnd.Next(20, 80);
            // ∠ABD от 20 до 80
            int ABD = rnd.Next(20, 80);
            // ∠ABC = ∠ABD + ∠CAD
            int ABC = ABD + CAD;

            td.InputData = new[] { ABC.ToString(), CAD.ToString() };
            td.Answer = new[] { ABD.ToString() };
        }
    }

    /// <summary>
    /// Задача 8.3: ABCD вписан в окружность. Даны углы ABC и ABD.
    /// Найти угол CAD.
    /// </summary>
    /// <remarks>
    /// ∠CAD = ∠ABC − ∠ABD.
    /// </remarks>
    [TaskId("1.8.3")]
    public class Task3 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;
            // ∠ABD от 20 до 80
            int ABD = rnd.Next(20, 80);
            // ∠CAD от 20 до 80
            int CAD = rnd.Next(20, 80);
            // ∠ABC = ∠ABD + ∠CAD
            int ABC = ABD + CAD;

            td.InputData = new[] { ABC.ToString(), ABD.ToString() };
            td.Answer = new[] { CAD.ToString() };
        }
    }

    /// <summary>
    /// Задача 8.4: ABCD вписан в окружность. Дан угол BAD.
    /// Найти угол BCD (и наоборот).
    /// </summary>
    /// <remarks>
    /// ∠BAD + ∠BCD = 180°.
    /// </remarks>
    [TaskId("1.8.4")]
    public class Task4 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;
            // ∠BAD от 30 до 150
            int BAD = rnd.Next(30, 150);
            int BCD = 180 - BAD;

            td.InputData = new[] { BAD.ToString() };
            td.Answer = new[] { BCD.ToString() };
        }
    }

    /// <summary>
    /// Задача 8.5: Два угла вписанного четырёхугольника равны X° и Y°.
    /// Найти меньший из оставшихся углов.
    /// </summary>
    /// <remarks>
    /// Меньший из оставшихся = 180° − max(X, Y).
    /// </remarks>
    [TaskId("1.8.5")]
    public class Task5 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;
            int X = rnd.Next(30, 150);
            int Y = rnd.Next(30, 150);
            while (X + Y == 180 || X == Y)
            {
                Y = rnd.Next(30, 150);
            }
            int smaller = 180 - Math.Max(X, Y);

            td.InputData = new[] { X.ToString(), Y.ToString() };
            td.Answer = new[] { smaller.ToString() };
        }
    }

    /// <summary>
    /// Задача 8.6: Два угла вписанного четырёхугольника равны X° и Y°.
    /// Найти больший из оставшихся углов.
    /// </summary>
    /// <remarks>
    /// Больший из оставшихся = 180° − min(X, Y).
    /// </remarks>
    [TaskId("1.8.6")]
    public class Task6 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;
            int X = rnd.Next(30, 150);
            int Y = rnd.Next(30, 150);
            while (X + Y == 180 || X == Y)
            {
                X = rnd.Next(30, 150);
                Y = rnd.Next(30, 150);
            }
            int larger = 180 - Math.Min(X, Y);

            td.InputData = new[] { X.ToString(), Y.ToString() };
            td.Answer = new[] { larger.ToString() };
        }
    }
}