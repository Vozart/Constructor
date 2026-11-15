using Core;
using Core.Content;

namespace Generator.Tasks.Block1;

/// <summary>
/// Задачи типа 6: Вписанные и центральные углы.
/// Соответствуют задачам 6.1–6.11 из сборника.
/// </summary>
public static class Type6
{
    /// <summary>
    /// Задача 6.1: Центральный угол больше вписанного на X°.
    /// Найти центральный угол.
    /// </summary>
    /// <remarks>
    /// Центральный = 2 * вписанный. Разница = вписанный = X.
    /// Ответ: 2 * X.
    /// </remarks>
    [TaskId("1.6.1")]
    public class Task1 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;
            // X от 10 до 80 (вписанный острый, < 90)
            int X = rnd.Next(10, 80);
            td.InputData = new[] { X.ToString() };
            td.Answer = new[] { (2 * X).ToString() };
        }
    }

    /// <summary>
    /// Задача 6.2: Центральный угол больше острого вписанного на X°.
    /// Найти вписанный угол.
    /// </summary>
    /// <remarks>
    /// Вписанный = X. Ответ: X.
    /// </remarks>
    [TaskId("1.6.2")]
    public class Task2 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;
            // X от 10 до 80 (вписанный острый)
            int X = rnd.Next(10, 80);
            td.InputData = new[] { X.ToString() };
            td.Answer = new[] { X.ToString() };
        }
    }

    /// <summary>
    /// Задача 6.3: AC и BD — диаметры. Дан угол AOD.
    /// Найти вписанный угол ACB.
    /// </summary>
    /// <remarks>
    /// ∠ACB = (180° − ∠AOD) / 2.
    /// </remarks>
    [TaskId("1.6.3")]
    public class Task3 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;
            // ∠AOD от 20 до 160, чётный, чтобы ответ был целым
            int AOD = rnd.Next(10, 80) * 2;
            td.InputData = new[] { AOD.ToString() };
            td.Answer = new[] { (90 - AOD / 2).ToString() };
        }
    }

    /// <summary>
    /// Задача 6.4: AC и BD — диаметры. Дан вписанный угол ACB.
    /// Найти угол AOD.
    /// </summary>
    /// <remarks>
    /// ∠AOD = 180° − 2 * ∠ACB.
    /// </remarks>
    [TaskId("1.6.4")]
    public class Task4 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;
            // ∠ACB от 10 до 80
            int ACB = rnd.Next(10, 80);
            td.InputData = new[] { ACB.ToString() };
            td.Answer = new[] { (180 - 2 * ACB).ToString() };
        }
    }

    /// <summary>
    /// Задача 6.5: Вписанный угол опирается на дугу, равную k/n окружности.
    /// Найти угол.
    /// </summary>
    /// <remarks>
    /// Угол = (k/n) * 180°.
    /// </remarks>
    [TaskId("1.6.5")]
    public class Task5 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;
            // k/n: 1/5, 13/36, 7/18, 5/12, ...
            (int k, int n)[] values = { (1, 4), (1, 5), (2, 5), (1, 6), (1, 9), (2, 9),
                                        (1, 10), (3, 10), (1, 12), (5, 12), (1, 15), (2, 15),
                                        (4, 15), (7, 15), (1, 18), (5, 18), (7, 18), (3, 20),
                                        (7, 20), (9, 20), (7, 30), (11, 30), (13, 30), (5, 36),
                                        (7, 36), (11, 36), (13, 36), (17, 36), (4, 45), (7, 45),
                                        (8, 45), (11, 45), (13, 45), (14, 45), (16, 45), (17, 45),
                                        (19, 45), (22, 45), (7, 60), (11, 60), (13, 60), (17, 60),
                                        (19, 60), (23, 60), (29, 60), (7, 90), (11, 90), (13, 90),
                                        (17, 90), (19, 90), (23, 90), (29, 90), (31, 90), (37, 90),
                                        (41, 90), (43, 90) };
            var (k, n) = values[rnd.Next(values.Length)];
            int angle = k * 180 / n;

            td.InputData = new[] { $"{k}/{n}"};
            td.Answer = new[] { angle.ToString() };
        }
    }

    /// <summary>
    /// Задача 6.6: Даны дуги AC и BC, не содержащие третью точку.
    /// Найти вписанный угол ACB.
    /// </summary>
    /// <remarks>
    /// Дуга AB = 360° − дуга AC − дуга BC.
    /// ∠ACB = дуга AB / 2.
    /// </remarks>
    [TaskId("1.6.6")]
    public class Task6 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;
            // Дуги AC и BC от 50 до 150, чтобы дуга AB была положительной и чётной
            int arcAC = rnd.Next(50, 150);
            int arcBC = rnd.Next(50, 150);
            // Проверим, что дуга AB = 360 - arcAC - arcBC > 0 и чётная
            while ((arcAC + arcBC) % 2 != 0)
            {
                arcBC = rnd.Next(50, 150);
            }
            int arcAB = 360 - arcAC - arcBC;

            td.InputData = new[] { arcAC.ToString(), arcBC.ToString() };
            td.Answer = new[] { (arcAB / 2).ToString() };
        }
    }

    /// <summary>
    /// Задача 6.7: Дан угол ACO, сторона CA — касательная, CO пересекает окружность в B.
    /// Найти дугу AB в угле ACO.
    /// </summary>
    /// <remarks>
    /// Дуга AB = 90° − ∠ACO.
    /// </remarks>
    [TaskId("1.6.7")]
    public class Task7 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;
            // ∠ACO от 10 до 80, чтобы дуга AB была положительной
            int ACO = rnd.Next(10, 80);
            td.InputData = new[] { ACO.ToString() };
            td.Answer = new[] { (90 - ACO).ToString() };
        }
    }

    /// <summary>
    /// Задача 6.8: Угол ACO, сторона CA — касательная, CO пересекает окружность в B.
    /// Дана дуга AB. Найти угол ACO.
    /// </summary>
    /// <remarks>
    /// ∠ACO = 90° − дуга AB.
    /// </remarks>
    [TaskId("1.6.8")]
    public class Task8 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;
            // Дуга AB от 10 до 80
            int arcAB = rnd.Next(10, 80);
            td.InputData = new[] { arcAB.ToString() };
            td.Answer = new[] { (90 - arcAB).ToString() };
        }
    }

    /// <summary>
    /// Задача 6.9: Дан угол ACO, сторона CA — касательная, CO пересекает окружность в B и D.
    /// Найти дугу AD в угле ACO.
    /// </summary>
    /// <remarks>
    /// Дуга AD = 90° + ∠ACO.
    /// </remarks>
    [TaskId("1.6.9")]
    public class Task9 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;
            // ∠ACO от 10 до 80
            int ACO = rnd.Next(10, 80);
            td.InputData = new[] { ACO.ToString() };
            td.Answer = new[] { (90 + ACO).ToString() };
        }
    }

    /// <summary>
    /// Задача 6.10: Через концы A и B дуги проведены касательные AC и BC.
    /// Дана меньшая дуга AB. Найти угол ACB.
    /// </summary>
    /// <remarks>
    /// ∠ACB = 180° − дуга AB.
    /// </remarks>
    [TaskId("1.6.10")]
    public class Task10 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;
            // Дуга AB от 20 до 160
            int arcAB = rnd.Next(20, 160);
            td.InputData = new[] { arcAB.ToString() };
            td.Answer = new[] { (180 - arcAB).ToString() };
        }
    }

    /// <summary>
    /// Задача 6.11: ∠ACB и дуга AB (не содержащая D и E).
    /// C — внешняя точка, CB и CA — секущие (B,D и A,E на окружности).
    /// ∠DAE = дугаAB/2 − ∠ACB. Требуется дугаAB > 2·∠ACB, дугаAB чётная.
    /// (№191–194)
    /// </summary>
    [TaskId("1.6.11")]
    public class Task11 : ITask
    {
        public void GenerateData(TaskData td)
        {
            var rnd = RandomProvider.Random;
            int acb = rnd.Next(20, 70);
            int minArc = 2 * acb + 2;
            int arcAB = rnd.Next(minArc / 2, 90) * 2;  // 90 → arcAB/2 < 90, значит DAE < 90
            td.InputData = new[] { acb.ToString(), arcAB.ToString() };
            td.Answer = new[] { (arcAB / 2 - acb).ToString() };
        }
    }
}