using Core;
using Core.Content;
using Generator;
using Generator.Tasks.Block3;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Numerics;
using System.Text.RegularExpressions;

namespace TestProjectForTests3
{
    /// <summary>
    /// Общие проверки, которые подходят для любой задачи.
    /// </summary>
    internal static class TaskAssert
    {
        /// <summary>
        /// Проверяет, что ответ является допустимым числом:
        /// - целое (например, "123", "-5")
        /// - конечная десятичная дробь (например, "12.5", "0.75")
        /// - простая дробь "x/y" (например, "3/4")
        /// - число с π (например, "100π", "84.5π")
        /// - число с корнем (например, "6√2", "3√3")
        /// Без округлений (не более 6 знаков после запятой, если это не π/√).
        /// </summary>
        public static void AssertValidAnswer(string answer)
        {
            Assert.IsFalse(string.IsNullOrWhiteSpace(answer), "Ответ не должен быть пустым.");

            // 1. Целое число
            if (Regex.IsMatch(answer, @"^-?\d+$")) return;

            // 2. Конечная десятичная дробь (до 6 знаков)
            if (Regex.IsMatch(answer, @"^-?\d+\.\d{1,6}$")) return;

            // 3. Простая дробь x/y (числитель и знаменатель целые)
            if (Regex.IsMatch(answer, @"^-?\d+/\d+$")) return;

            // 4. Число с π: [число]π, где число может быть целым или десятичным
            if (Regex.IsMatch(answer, @"^-?\d+(\.\d{1,6})?π$")) return;

            // 5. Число с корнем: [число]√[число], например "6√2" или "3√3"
            if (Regex.IsMatch(answer, @"^-?\d+(\.\d{1,6})?√\d+$")) return;

            Assert.Fail($"Недопустимый формат ответа: '{answer}'. Ожидается целое, конечная дробь, x/y, число с π или √.");
        }

        /// <summary>
        /// Проверяет, что в InputData передано ровно expectedCount элементов.
        /// </summary>
        public static void AssertInputCount(TaskData td, int expectedCount, string taskName)
        {
            Assert.AreEqual(expectedCount, td.InputData.Length,
                $"{taskName}: ожидалось {expectedCount} входных параметров, получено {td.InputData.Length}.");
        }

        public static IEnumerable<(double[] Input, double Answer)> GeneratePositiveNumericSamples(
            string taskId, int inputCount)
        {
            for (int i = 0; i < 32; i++)
            {
                var task = TaskRegistry.Generate(taskId);
                AssertInputCount(task, inputCount, taskId);
                Assert.AreEqual(1, task.Answer.Length, $"{taskId}: ожидался один ответ.");
                AssertValidAnswer(task.Answer[0]);

                double[] input = task.InputData.Select(Parser.ParseSqrt).ToArray();
                double answer = Parser.ParseSqrt(task.Answer[0]);
                Assert.IsTrue(input.All(value => double.IsFinite(value) && value > 0),
                    $"{taskId}: ожидались положительные конечные входные значения.");
                Assert.IsTrue(double.IsFinite(answer) && answer > 0,
                    $"{taskId}: ожидался положительный конечный ответ.");
                yield return (input, answer);
            }
        }

        /// <summary>
        /// Проверяет, что InputData не содержит плейсхолдеров "???" или "null".
        /// </summary>
        public static void AssertNoPlaceholders(TaskData td, string taskName)
        {
            foreach (var s in td.InputData)
            {
                Assert.IsFalse(s.Contains("???"), $"{taskName}: найден плейсхолдер '???' в InputData.");
                Assert.IsNotNull(s, $"{taskName}: null в InputData.");
                Assert.IsFalse(string.IsNullOrWhiteSpace(s), $"{taskName}: пустая строка в InputData.");
            }
        }
    }

    [TestClass]
    public sealed class TestBlock1Type1
    {
        // Тесты для Type1 (Параллелепипед)

        [TestMethod]
        public void Task1_ValidData_And_Answer()
        {
            var td = new TaskData();
            new Type1.Task1().GenerateData(td);
            TaskAssert.AssertInputCount(td, 3, "3.1.1");
            TaskAssert.AssertNoPlaceholders(td, "3.1.1");
            TaskAssert.AssertValidAnswer(td.Answer[0]);

            // Проверка: d = sqrt(a^2+b^2+c^2)
            int a = int.Parse(td.InputData[0]);
            int b = int.Parse(td.InputData[1]);
            int c = int.Parse(td.InputData[2]);
            int expected = (int)Math.Sqrt(a * a + b * b + c * c);
            Assert.AreEqual(expected.ToString(), td.Answer[0],
                $"3.1.1: для {a},{b},{c} ожидалась диагональ {expected}.");
        }

        [TestMethod]
        public void Task2_ValidData_And_Answer()
        {
            var td = new TaskData();
            new Type1.Task2().GenerateData(td);
            TaskAssert.AssertInputCount(td, 1, "3.1.2");
            TaskAssert.AssertNoPlaceholders(td, "3.1.2");
            TaskAssert.AssertValidAnswer(td.Answer[0]);

            // Формат входа: "{a}√3". Извлекаем a.
            var m = Regex.Match(td.InputData[0], @"^(\d+)√3$");
            Assert.IsTrue(m.Success, "3.1.2: ожидался формат '{a}√3'.");
            int a = int.Parse(m.Groups[1].Value);
            int expectedV = a * a * a;
            Assert.AreEqual(expectedV.ToString(), td.Answer[0],
                $"3.1.2: для диагонали {a}√3 ожидался объём {expectedV}.");
        }

        [TestMethod]
        public void Task3_ValidData_And_Answer()
        {
            var td = new TaskData();
            new Type1.Task3().GenerateData(td);
            TaskAssert.AssertInputCount(td, 3, "3.1.3");
            TaskAssert.AssertNoPlaceholders(td, "3.1.3");
            TaskAssert.AssertValidAnswer(td.Answer[0]);
            // Проверка: S = AB * sqrt(BC^2 + CC1^2)
            // AB = InputData[0], BC = InputData[1], CC1 = InputData[2]
            int ab = int.Parse(td.InputData[0]);
            int bc = int.Parse(td.InputData[1]);
            int cc1 = int.Parse(td.InputData[2]);
            double bc1 = Math.Sqrt(bc * bc + cc1 * cc1);
            double s = ab * bc1;
            Assert.IsTrue(Math.Abs(s - double.Parse(td.Answer[0])) < 1e-9,
                $"3.1.3: для AB={ab}, BC={bc}, CC1={cc1} ожидалась S={s}.");
        }

        [TestMethod]
        public void Task4_ValidData_And_Answer()
        {
            var td = new TaskData();
            new Type1.Task4().GenerateData(td);
            var shape = OrthogonalPrism.FromInputData(td.InputData);
            CollectionAssert.AreEqual(td.InputData, shape.ToInputData());
            Assert.IsTrue(shape.Sections.Count is 2 or 3);
            if (shape.Sections.Count == 3)
            {
                Assert.AreEqual(shape.Sections[0].Height, shape.Sections[2].Height);
                Assert.AreNotEqual(shape.Sections[0].Height, shape.Sections[1].Height);
            }
            Assert.AreEqual(shape.SurfaceArea.ToString(CultureInfo.InvariantCulture), td.Answer[0]);
        }

        [TestMethod]
        public void Task5_ValidData_And_Answer()
        {
            var td = new TaskData();
            new Type1.Task5().GenerateData(td);
            TaskAssert.AssertInputCount(td, 2, "3.1.5");
            TaskAssert.AssertValidAnswer(td.Answer[0]);
            string condition = TaskInfo.GetInfo("3.1.5", td.InputData).Single();
            StringAssert.Contains(condition, $"между прямыми {td.InputData[0]} и {td.InputData[1]}");
            StringAssert.Contains(TaskInfo.GetInfo("3.1.5", []).Single(), "между прямыми BC₁ и A₁B");

            Vector3 first = Direction(td.InputData[0]);
            Vector3 second = Direction(td.InputData[1]);
            double cosine = Math.Abs(Vector3.Dot(first, second)) / (first.Length() * second.Length());
            int angle = (int)Math.Round(Math.Acos(cosine) * 180 / Math.PI);
            Assert.AreEqual(angle, int.Parse(td.Answer[0], CultureInfo.InvariantCulture));

            static Vector3 Direction(string line)
            {
                var names = Regex.Matches(line, "[A-D]₁?");
                Assert.AreEqual(2, names.Count);
                return Vertex(names[1].Value) - Vertex(names[0].Value);
            }

            static Vector3 Vertex(string name) => new(
                name[0] is 'B' or 'C' ? 1 : 0,
                name[0] is 'C' or 'D' ? 1 : 0,
                name.Length == 2 ? 1 : 0);
        }

        [TestMethod]
        public void Task6_ValidData_And_Answer()
        {
            var td = new TaskData();
            new Type1.Task6().GenerateData(td);
            TaskAssert.AssertInputCount(td, 1, "3.1.6");
            TaskAssert.AssertValidAnswer(td.Answer[0]);
            Assert.AreEqual("60", td.Answer[0], "3.1.6: угол между диагоналями призмы всегда 60°.");
        }

        [TestMethod]
        public void Task7_ValidData_And_Answer()
        {
            var td = new TaskData();
            new Type1.Task7().GenerateData(td);
            TaskAssert.AssertInputCount(td, 3, "3.1.7");
            TaskAssert.AssertNoPlaceholders(td, "3.1.7");
            TaskAssert.AssertValidAnswer(td.Answer[0]);
            // sin = AB / AC
            int ab = int.Parse(td.InputData[0]);
            int ad = int.Parse(td.InputData[1]);
            double ac = Math.Sqrt(ab * ab + ad * ad);
            double expectedSin = ab / ac;
            Assert.IsTrue(Math.Abs(expectedSin - double.Parse(td.Answer[0], CultureInfo.InvariantCulture)) < 1e-9);
        }

        [TestMethod]
        public void Task8_ValidData_And_Answer()
        {
            var td = new TaskData();
            new Type1.Task8().GenerateData(td);
            var shape = OrthogonalPrism.FromInputData(td.InputData);
            CollectionAssert.AreEqual(td.InputData, shape.ToInputData());
            Assert.IsTrue(shape.Sections.Count is 2 or 3);
            Assert.AreEqual(shape.Volume.ToString(CultureInfo.InvariantCulture), td.Answer[0]);
        }

        [TestMethod]
        public void PolyhedronTaskVariants_HaveThreeShapesAndDistinctOrientations()
        {
            var figures = PolyhedronTaskVariants.ForTask("3.1.8");
            CollectionAssert.AreEqual(
                figures.Select(figure => string.Join(",", figure.ToInputData())).ToArray(),
                PolyhedronTaskVariants.ForTask("3.1.4").Select(figure => string.Join(",", figure.ToInputData())).ToArray());
            Assert.AreEqual(figures.Count, figures.Select(figure => string.Join(",", figure.ToInputData())).Distinct().Count());
            Assert.IsTrue(figures.Any(figure => figure.Sections.Count == 3 && figure.Sections[1].Height > figure.Sections[0].Height));
            Assert.IsTrue(figures.Any(figure => figure.Sections.Count == 3 && figure.Sections[1].Height < figure.Sections[0].Height));
            var steps = figures.Where(figure => figure.Sections.Count == 2).ToArray();
            Assert.IsTrue(steps.Any(step => step.Width > step.Sections.Max(section => section.Height)));
            Assert.IsTrue(steps.Any(step => step.Width < step.Sections.Max(section => section.Height)));
        }

        [TestMethod]
        public void OrthogonalPrism_KnownDimensions()
        {
            var box = new OrthogonalPrism(3, (4, 5));
            Assert.AreEqual(94L, box.SurfaceArea);
            Assert.AreEqual(60L, box.Volume);

            var step = new OrthogonalPrism(2, (2, 3), (3, 5));
            Assert.AreEqual(82L, step.SurfaceArea);
            Assert.AreEqual(42L, step.Volume);

            var notch = new OrthogonalPrism(2, (1, 4), (3, 2), (1, 4));
            Assert.AreEqual(72L, notch.SurfaceArea);
            Assert.AreEqual(28L, notch.Volume);

            var tee = new OrthogonalPrism(2, (2, 2), (2, 5), (1, 2));
            Assert.AreEqual(72L, tee.SurfaceArea);
            Assert.AreEqual(32L, tee.Volume);

            var legacy = OrthogonalPrism.FromInputData(["2", "5", "1", "3", "1"]);
            Assert.AreEqual(52L, legacy.SurfaceArea);
            Assert.AreEqual(16L, legacy.Volume);
        }

        [TestMethod]
        public void Task9_ValidData_And_Answer()
        {
            var td = new TaskData();
            new Type1.Task9().GenerateData(td);
            TaskAssert.AssertInputCount(td, 4, "3.1.9");
            TaskAssert.AssertNoPlaceholders(td, "3.1.9");
            TaskAssert.AssertValidAnswer(td.Answer[0]);
            StringAssert.Contains(TaskInfo.GetInfo("3.1.9", td.InputData).Single(), td.InputData[3]);
            StringAssert.Contains(TaskInfo.GetInfo("3.1.9", ["8", "5", "4"]).Single(), "A, B, C, A₁, B₁, C₁");

            int boxVolume = int.Parse(td.InputData[0]) * int.Parse(td.InputData[1]) * int.Parse(td.InputData[2]);
            int divisor = td.InputData[3].Split(',').Length switch
            {
                6 => 2,
                5 => 3,
                4 => 6,
                _ => throw new InvalidOperationException("Некорректный список вершин.")
            };
            Assert.AreEqual(boxVolume, divisor * int.Parse(td.Answer[0], CultureInfo.InvariantCulture));
        }

        [TestMethod]
        public void Task10_ValidData_And_Answer()
        {
            var td = new TaskData();
            new Type1.Task10().GenerateData(td);
            TaskAssert.AssertInputCount(td, 1, "3.1.10");
            TaskAssert.AssertValidAnswer(td.Answer[0]);
            double v = double.Parse(td.InputData[0].Replace(',', '.'), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture);
            int expected = (int)(v * 8);
            Assert.AreEqual(expected.ToString(), td.Answer[0],
                $"3.1.10: для V={v} ожидался объём куба {expected}.");
        }

        [TestMethod]
        public void Task11_ValidData_And_Answer()
        {
            var td = new TaskData();
            new Type1.Task11().GenerateData(td);
            TaskAssert.AssertInputCount(td, 1, "3.1.11");
            TaskAssert.AssertValidAnswer(td.Answer[0]);
            int v = int.Parse(td.InputData[0]);
            double expected = v / 8.0;
            Assert.AreEqual(expected.ToString("0.#").Replace(",", "."), td.Answer[0],
                $"3.1.11: для V={v} ожидался объём {expected}.");
        }

        [TestMethod]
        public void Task12_ValidData_And_Answer()
        {
            var td = new TaskData();
            new Type1.Task12().GenerateData(td);
            TaskAssert.AssertInputCount(td, 2, "3.1.12");
            TaskAssert.AssertNoPlaceholders(td, "3.1.12");
            TaskAssert.AssertValidAnswer(td.Answer[0]);
            int s = int.Parse(td.InputData[0]);
            int h = int.Parse(td.InputData[1]);
            int volume = int.Parse(td.Answer[0], CultureInfo.InvariantCulture);
            Assert.AreEqual(s * h, 3 * volume,
                $"3.1.12: при S={s}, h={h} объём {volume} должен составлять треть объёма призмы.");
        }
    }

    [TestClass]
    public sealed class TestBlock1Type2
    {
        // Тесты для Type2 (Призма)

        [TestMethod]
        public void Task1_ValidData_And_Answer()
        {
            var td = new TaskData();
            new Type2.Task1().GenerateData(td);
            TaskAssert.AssertInputCount(td, 3, "3.2.1");
            TaskAssert.AssertValidAnswer(td.Answer[0]);
            int a = int.Parse(td.InputData[0]);
            int b = int.Parse(td.InputData[1]);
            int h = int.Parse(td.InputData[2]);
            int expected = a * b * h / 2;
            Assert.AreEqual(expected.ToString(), td.Answer[0]);
        }

        [TestMethod]
        public void Task2_ValidData_And_Answer()
        {
            var td = new TaskData();
            new Type2.Task2().GenerateData(td);
            TaskAssert.AssertInputCount(td, 3, "3.2.2");
            TaskAssert.AssertValidAnswer(td.Answer[0]);
            int a = int.Parse(td.InputData[0]);
            int b = int.Parse(td.InputData[1]);
            int v = int.Parse(td.InputData[2]);
            int expected = 2 * v / (a * b);
            Assert.AreEqual(expected.ToString(), td.Answer[0]);
        }

        [TestMethod]
        public void Task3_ValidData_And_Answer()
        {
            var td = new TaskData();
            new Type2.Task3().GenerateData(td);
            TaskAssert.AssertInputCount(td, 1, "3.2.3");
            Assert.AreEqual("45", td.Answer[0]);
        }

        [TestMethod]
        public void Task4_ValidData_And_Answer()
        {
            var td = new TaskData();
            new Type2.Task4().GenerateData(td);
            TaskAssert.AssertInputCount(td, 1, "3.2.4");
            TaskAssert.AssertValidAnswer(td.Answer[0]);
            int s1 = int.Parse(td.InputData[0]);
            Assert.AreEqual((s1 / 2).ToString(), td.Answer[0]);
        }

        [TestMethod]
        public void Task5_ValidData_And_Answer()
        {
            var td = new TaskData();
            new Type2.Task5().GenerateData(td);
            TaskAssert.AssertInputCount(td, 1, "3.2.5");
            TaskAssert.AssertValidAnswer(td.Answer[0]);
            int s1 = int.Parse(td.InputData[0]);
            Assert.AreEqual((2 * s1).ToString(), td.Answer[0]);
        }

        [TestMethod]
        public void Task6_ValidData_And_Answer()
        {
            var td = new TaskData();
            new Type2.Task6().GenerateData(td);
            TaskAssert.AssertInputCount(td, 1, "3.2.6");
            TaskAssert.AssertValidAnswer(td.Answer[0]);
            int v1 = int.Parse(td.InputData[0]);
            Assert.AreEqual((v1 / 4).ToString(), td.Answer[0]);
        }

        [TestMethod]
        public void Task7_ValidData_And_Answer()
        {
            var td = new TaskData();
            new Type2.Task7().GenerateData(td);
            TaskAssert.AssertInputCount(td, 1, "3.2.7");
            TaskAssert.AssertValidAnswer(td.Answer[0]);
            int v1 = int.Parse(td.InputData[0]);
            Assert.AreEqual((4 * v1).ToString(), td.Answer[0]);
        }

        [TestMethod]
        public void Task8_ValidData_And_Answer()
        {
            var td = new TaskData();
            new Type2.Task8().GenerateData(td);
            TaskAssert.AssertInputCount(td, 2, "3.2.8");
            TaskAssert.AssertNoPlaceholders(td, "3.2.8");
            TaskAssert.AssertValidAnswer(td.Answer[0]);
            int s = int.Parse(td.InputData[0]);
            int h = int.Parse(td.InputData[1]);
            int expected = s * h / 3;
            Assert.AreEqual(expected.ToString(), td.Answer[0]);
        }

        [TestMethod]
        public void Task9_ValidData_And_Answer()
        {
            var td = new TaskData();
            new Type2.Task9().GenerateData(td);
            TaskAssert.AssertInputCount(td, 1, "3.2.9");
            Assert.AreEqual("60", td.Answer[0]);
        }

        [TestMethod]
        public void Task10_ValidData_And_Answer()
        {
            var td = new TaskData();
            new Type2.Task10().GenerateData(td);
            TaskAssert.AssertInputCount(td, 2, "3.2.10");
            TaskAssert.AssertNoPlaceholders(td, "3.2.10");
            TaskAssert.AssertValidAnswer(td.Answer[0]);
            int s = int.Parse(td.InputData[0]);
            int h = int.Parse(td.InputData[1]);
            int expected = s * h / 6;
            Assert.AreEqual(expected.ToString(), td.Answer[0]);
        }
    }

    [TestClass]
    public sealed class TestBlock1Type3
    {
        // Тесты для Type3 (Пирамида)

        [TestMethod]
        public void Task1_ValidData_And_Answer()
        {
            var td = new TaskData();
            new Type3.Task1().GenerateData(td);
            TaskAssert.AssertInputCount(td, 2, "3.3.1");
            TaskAssert.AssertValidAnswer(td.Answer[0]);
            int l = int.Parse(td.InputData[0]);
            int d = int.Parse(td.InputData[1]);
            int expected = (int)Math.Sqrt(l * l - (d / 2) * (d / 2));
            Assert.AreEqual(expected.ToString(), td.Answer[0]);
        }

        [TestMethod]
        public void Task2_ValidData_And_Answer()
        {
            var td = new TaskData();
            new Type3.Task2().GenerateData(td);
            TaskAssert.AssertInputCount(td, 2, "3.3.2");
            TaskAssert.AssertValidAnswer(td.Answer[0]);
            int h = int.Parse(td.InputData[0]);
            int d = int.Parse(td.InputData[1]);
            int expected = (int)Math.Sqrt(h * h + (d / 2) * (d / 2));
            Assert.AreEqual(expected.ToString(), td.Answer[0]);
        }

        [TestMethod]
        public void Task3_ValidData_And_Answer()
        {
            var td = new TaskData();
            new Type3.Task3().GenerateData(td);
            TaskAssert.AssertInputCount(td, 2, "3.3.3");
            TaskAssert.AssertValidAnswer(td.Answer[0]);
            int h = int.Parse(td.InputData[0]);
            int l = int.Parse(td.InputData[1]);
            int expected = 2 * (int)Math.Sqrt(l * l - h * h);
            Assert.AreEqual(expected.ToString(), td.Answer[0]);
        }

        [TestMethod]
        public void Task4_ValidData_And_Answer()
        {
            var td = new TaskData();
            new Type3.Task4().GenerateData(td);
            TaskAssert.AssertInputCount(td, 2, "3.3.4");
            TaskAssert.AssertValidAnswer(td.Answer[0]);
        }

        [TestMethod]
        public void Task5_ValidData_And_Answer()
        {
            var td = new TaskData();
            new Type3.Task5().GenerateData(td);
            TaskAssert.AssertInputCount(td, 1, "3.3.5");
            TaskAssert.AssertValidAnswer(td.Answer[0]);
            int a = int.Parse(td.InputData[0]);
            int expected = a * a / 4;
            Assert.AreEqual(expected.ToString(), td.Answer[0],
                "3.3.5: S = a^2/4 для сечения через середины боковых рёбер.");
        }

        [TestMethod]
        public void Task6_ValidData_And_Answer()
        {
            var td = new TaskData();
            new Type3.Task6().GenerateData(td);
            TaskAssert.AssertInputCount(td, 2, "3.3.6");
            TaskAssert.AssertValidAnswer(td.Answer[0]);
            int h = int.Parse(td.InputData[0]);
            int l = int.Parse(td.InputData[1]);
            int expected = 2 * h * (l * l - h * h) / 3;
            Assert.AreEqual(expected.ToString(), td.Answer[0]);
        }

        [TestMethod]
        public void Task7_ValidData_And_Answer()
        {
            var td = new TaskData();
            new Type3.Task7().GenerateData(td);
            TaskAssert.AssertInputCount(td, 2, "3.3.7");
            TaskAssert.AssertValidAnswer(td.Answer[0]);
            // l = {0}, a = "{k}√2". Парсим k.
            int l = int.Parse(td.InputData[0]);
            var m = Regex.Match(td.InputData[1], @"^(\d+)√2$");
            Assert.IsTrue(m.Success);
            int k = int.Parse(m.Groups[1].Value);
            int expected = (int)(2 * k * k * Math.Sqrt(l * l - k * k) / 3);
            Assert.AreEqual(expected.ToString(), td.Answer[0]);
        }

        [TestMethod]
        public void Task8_ValidData_And_Answer()
        {
            var td = new TaskData();
            new Type3.Task8().GenerateData(td);
            TaskAssert.AssertInputCount(td, 1, "3.3.8");
            TaskAssert.AssertValidAnswer(td.Answer[0]);
            int v = int.Parse(td.InputData[0]);
            Assert.AreEqual((v / 4).ToString(), td.Answer[0]);
        }

        [TestMethod]
        public void Task9_ValidData_And_Answer()
        {
            var td = new TaskData();
            new Type3.Task9().GenerateData(td);
            TaskAssert.AssertInputCount(td, 2, "3.3.9");
            TaskAssert.AssertValidAnswer(td.Answer[0]);
        }

        [TestMethod]
        public void Task10_ValidData_And_Answer()
        {
            var td = new TaskData();
            new Type3.Task10().GenerateData(td);
            TaskAssert.AssertInputCount(td, 2, "3.3.10");
            TaskAssert.AssertValidAnswer(td.Answer[0]);
        }

        [TestMethod]
        public void Task11_ValidData_And_Answer()
        {
            var td = new TaskData();
            new Type3.Task11().GenerateData(td);
            TaskAssert.AssertInputCount(td, 1, "3.3.11");
            TaskAssert.AssertValidAnswer(td.Answer[0]);

            // Читаем входное значение
            double v = double.Parse(td.InputData[0], CultureInfo.InvariantCulture);

            // Считаем ожидаемый результат
            double expected = v / 4;

            // Парсим фактический ответ как число (а не строку!)
            double actual = double.Parse(td.Answer[0], CultureInfo.InvariantCulture);

            // Сравниваем именно числа, с небольшой погрешностью для double
            Assert.AreEqual(expected, actual, 1e-9,
                $"3.3.11: для V={v} ожидался объём {expected}, получен {actual}.");
        }

        [TestMethod]
        public void Task12_ValidData_And_Answer()
        {
            var td = new TaskData();
            new Type3.Task12().GenerateData(td);
            TaskAssert.AssertInputCount(td, 2, "3.3.12");
            TaskAssert.AssertValidAnswer(td.Answer[0]);
        }
    }

    [TestClass]
    public sealed class TestBlock1Type4
    {
        // Тесты для Type4 (Конус)

        [TestMethod]
        public void Task1_ValidData_And_Answer()
        {
            var td = new TaskData();
            new Type4.Task1().GenerateData(td);
            TaskAssert.AssertInputCount(td, 2, "3.4.1");
            TaskAssert.AssertValidAnswer(td.Answer[0]);
            int h = int.Parse(td.InputData[0]);
            int d = int.Parse(td.InputData[1]);
            int r = d / 2;
            int expected = (int)Math.Sqrt(h * h + r * r);
            Assert.AreEqual(expected.ToString(), td.Answer[0]);
        }

        [TestMethod]
        public void Task2_ValidData_And_Answer()
        {
            var td = new TaskData();
            new Type4.Task2().GenerateData(td);
            TaskAssert.AssertInputCount(td, 2, "3.4.2");
            TaskAssert.AssertValidAnswer(td.Answer[0]);
            int h = int.Parse(td.InputData[0]);
            int l = int.Parse(td.InputData[1]);
            int r = (int)Math.Sqrt(l * l - h * h);
            Assert.AreEqual((2 * r).ToString(), td.Answer[0]);
        }

        [TestMethod]
        public void Task3_ValidData_And_Answer()
        {
            var td = new TaskData();
            new Type4.Task3().GenerateData(td);
            TaskAssert.AssertInputCount(td, 2, "3.4.3");
            TaskAssert.AssertValidAnswer(td.Answer[0]);
            int d = int.Parse(td.InputData[0]);
            int l = int.Parse(td.InputData[1]);
            int r = d / 2;
            int expected = (int)Math.Sqrt(l * l - r * r);
            Assert.AreEqual(expected.ToString(), td.Answer[0]);
        }

        [TestMethod]
        public void Task4_ValidData_And_Answer()
        {
            var td = new TaskData();
            new Type4.Task4().GenerateData(td);
            TaskAssert.AssertInputCount(td, 2, "3.4.4");
            TaskAssert.AssertValidAnswer(td.Answer[0]);
            int d = int.Parse(td.InputData[0]);
            int l = int.Parse(td.InputData[1]);
            int r = d / 2;
            int h = (int)Math.Sqrt(l * l - r * r);
            Assert.AreEqual((r * h).ToString(), td.Answer[0]);
        }

        [TestMethod]
        public void Task5_ValidData_And_Answer()
        {
            var td = new TaskData();
            new Type4.Task5().GenerateData(td);
            TaskAssert.AssertInputCount(td, 2, "3.4.5");
            TaskAssert.AssertValidAnswer(td.Answer[0]);
            int h = int.Parse(td.InputData[0]);
            int l = int.Parse(td.InputData[1]);
            int r = (int)Math.Sqrt(l * l - h * h);
            Assert.AreEqual((r * h).ToString(), td.Answer[0]);
        }

        [TestMethod]
        public void Task6_ValidData_And_Answer()
        {
            var td = new TaskData();
            new Type4.Task6().GenerateData(td);
            // ВАЖНО: после исправления порядок {0} = S_осн, {1} = h
            TaskAssert.AssertInputCount(td, 2, "3.4.6");
            TaskAssert.AssertNoPlaceholders(td, "3.4.6");
            TaskAssert.AssertValidAnswer(td.Answer[0]);
            // InputData[0] = "r^2 π", InputData[1] = h
            var m = Regex.Match(td.InputData[0], @"^(\d+)π$");
            Assert.IsTrue(m.Success, "3.4.6: ожидался формат '{r^2}π'.");
            int r2 = int.Parse(m.Groups[1].Value);
            int r = (int)Math.Sqrt(r2);
            int h = int.Parse(td.InputData[1]);
            Assert.AreEqual((r * h).ToString(), td.Answer[0]);
        }

        [TestMethod]
        public void Task7_ValidData_And_Answer()
        {
            var td = new TaskData();
            new Type4.Task7().GenerateData(td);
            TaskAssert.AssertInputCount(td, 3, "3.4.7");
            TaskAssert.AssertValidAnswer(td.Answer[0]);
            int s0 = int.Parse(td.InputData[0]);
            int h1 = int.Parse(td.InputData[1]);
            int h2 = int.Parse(td.InputData[2]);
            int expected = s0 * h1 * h1 / ((h1 + h2) * (h1 + h2));
            Assert.AreEqual(expected.ToString(), td.Answer[0]);
        }

        [TestMethod]
        public void Task8_ValidData_And_Answer()
        {
            var td = new TaskData();
            new Type4.Task8().GenerateData(td);
            TaskAssert.AssertInputCount(td, 1, "3.4.8");
            int k0 = int.Parse(td.InputData[0]);
            Assert.AreEqual((k0 * k0).ToString(), td.Answer[0]);
        }

        [TestMethod]
        public void Task9_ValidData_And_Answer()
        {
            var td = new TaskData();
            new Type4.Task9().GenerateData(td);
            TaskAssert.AssertInputCount(td, 1, "3.4.9");
            int k = int.Parse(td.InputData[0]);
            Assert.AreEqual(k.ToString(), td.Answer[0]);
        }

        [TestMethod]
        public void Task10_ValidData_And_Answer()
        {
            var td = new TaskData();
            new Type4.Task10().GenerateData(td);
            // ВАЖНО: после исправления порядок {0} = доля, {1} = V_жидк
            TaskAssert.AssertInputCount(td, 2, "3.4.10");
            TaskAssert.AssertValidAnswer(td.Answer[0]);
            var m = Regex.Match(td.InputData[0], @"^(\d+)/(\d+)$");
            Assert.IsTrue(m.Success, "3.4.10: ожидалась дробь num/den.");
            int num = int.Parse(m.Groups[1].Value);
            int den = int.Parse(m.Groups[2].Value);
            int v0 = int.Parse(td.InputData[1]);
            int expected = v0 * den * den * den / (num * num * num) - v0;
            Assert.AreEqual(expected.ToString(), td.Answer[0]);
        }

        [TestMethod]
        public void Task11_ValidData_And_Answer()
        {
            var td = new TaskData();
            new Type4.Task11().GenerateData(td);
            TaskAssert.AssertInputCount(td, 2, "3.4.11");
            TaskAssert.AssertValidAnswer(td.Answer[0]);
            var m = Regex.Match(td.InputData[0], @"^1:(\d+)$");
            Assert.IsTrue(m.Success);
            int n = int.Parse(m.Groups[1].Value);
            int v0 = int.Parse(td.InputData[1]);
            int expected = v0 - v0 / ((n + 1) * (n + 1) * (n + 1));
            Assert.AreEqual(expected.ToString(), td.Answer[0]);
        }

        [TestMethod]
        public void Task12_ValidData_And_Answer()
        {
            var td = new TaskData();
            new Type4.Task12().GenerateData(td);
            TaskAssert.AssertInputCount(td, 2, "3.4.12");
            TaskAssert.AssertValidAnswer(td.Answer[0]);
            var m = Regex.Match(td.InputData[1], @"^(\d+):(\d+)$");
            Assert.IsTrue(m.Success);
            int a = int.Parse(m.Groups[1].Value);
            int b = int.Parse(m.Groups[2].Value);
            int s0 = int.Parse(td.InputData[0]);
            int expected = s0 * a * a / ((a + b) * (a + b));
            Assert.AreEqual(expected.ToString(), td.Answer[0]);
        }
    }

    [TestClass]
    public sealed class TestBlock1Type5
    {
        // Тесты для Type5 (Цилиндр)

        [TestMethod]
        public void Task1_ValidData_And_Answer()
        {
            var td = new TaskData();
            new Type5.Task1().GenerateData(td);
            TaskAssert.AssertInputCount(td, 2, "3.5.1");
            TaskAssert.AssertValidAnswer(td.Answer[0]);

            // Ищем "20Pi" или "20π"
            var m = Regex.Match(td.InputData[0], @"^(\d+)(?:π|Pi)$");
            Assert.IsTrue(m.Success, $"3.5.1: неверный формат входных данных '{td.InputData[0]}'.");

            int s = int.Parse(m.Groups[1].Value);
            int h = int.Parse(td.InputData[1]);
            Assert.AreEqual((s / h).ToString(), td.Answer[0]);
        }

        [TestMethod]
        public void Task2_ValidData_And_Answer()
        {
            var td = new TaskData();
            new Type5.Task2().GenerateData(td);
            TaskAssert.AssertInputCount(td, 2, "3.5.2");
            TaskAssert.AssertValidAnswer(td.Answer[0]);

            // Ищем "12Pi" или "12π"
            var m = Regex.Match(td.InputData[0], @"^(\d+)(?:π|Pi)$");
            Assert.IsTrue(m.Success, $"3.5.2: неверный формат входных данных '{td.InputData[0]}'.");

            int s = int.Parse(m.Groups[1].Value);
            int d = int.Parse(td.InputData[1]);
            Assert.AreEqual((s / d).ToString(), td.Answer[0]);
        }

        [TestMethod]
        public void Task3_ValidData_And_Answer()
        {
            var td = new TaskData();
            new Type5.Task3().GenerateData(td);
            TaskAssert.AssertInputCount(td, 3, "3.5.3");
            TaskAssert.AssertValidAnswer(td.Answer[0]);
            int v = int.Parse(td.InputData[0]);
            int h0 = int.Parse(td.InputData[1]);
            int dh = int.Parse(td.InputData[2]);
            int expected = v * dh / h0;
            Assert.AreEqual(expected.ToString(), td.Answer[0]);
        }

        [TestMethod]
        public void Task4_ValidData_And_Answer()
        {
            var td = new TaskData();
            new Type5.Task4().GenerateData(td);
            TaskAssert.AssertInputCount(td, 2, "3.5.4");
            TaskAssert.AssertValidAnswer(td.Answer[0]);

            int v = int.Parse(td.InputData[0]);
            double k = double.Parse(td.InputData[1], System.Globalization.CultureInfo.InvariantCulture);

            // Считаем ожидаемое как double
            double expected = v * (k - 1);

            // Читаем фактическое как double
            double actual = double.Parse(td.Answer[0], System.Globalization.CultureInfo.InvariantCulture);

            // Сравниваем с точностью 1e-9
            Assert.AreEqual(expected, actual, 1e-9,
                $"3.5.4: для V={v}, k={k} ожидался объём {expected}.");
        }

        [TestMethod]
        public void Task5_ValidData_And_Answer()
        {
            var td = new TaskData();
            new Type5.Task5().GenerateData(td);
            TaskAssert.AssertInputCount(td, 2, "3.5.5");
            TaskAssert.AssertValidAnswer(td.Answer[0]);
            int h0 = int.Parse(td.InputData[0]);
            int k = int.Parse(td.InputData[1]);
            int expected = h0 / (k * k);
            Assert.AreEqual(expected.ToString(), td.Answer[0],
                $"3.5.5: для h0={h0}, k={k} ожидалась высота {expected}.");
        }

        [TestMethod]
        public void Task6_ValidData_And_Answer()
        {
            var td = new TaskData();
            new Type5.Task6().GenerateData(td);
            TaskAssert.AssertInputCount(td, 2, "3.5.6");
            TaskAssert.AssertValidAnswer(td.Answer[0]);
            int h0 = int.Parse(td.InputData[0]);
            int k = int.Parse(td.InputData[1]);
            int expected = h0 * k * k;
            Assert.AreEqual(expected.ToString(), td.Answer[0],
                $"3.5.6: для h0={h0}, k={k} ожидалась высота {expected}.");
        }

        [TestMethod]
        public void Task7_ValidData_And_Answer()
        {
            var td = new TaskData();
            new Type5.Task7().GenerateData(td);
            TaskAssert.AssertInputCount(td, 3, "3.5.7");
            TaskAssert.AssertValidAnswer(td.Answer[0]);
            int v1 = int.Parse(td.InputData[0]);
            int k = int.Parse(td.InputData[1]);
            int m = int.Parse(td.InputData[2]);
            int expected = v1 * (m * m) / k;
            Assert.AreEqual(expected.ToString(), td.Answer[0],
                $"3.5.7: для V1={v1}, k={k}, m={m} ожидался объём {expected}.");
        }

        [TestMethod]
        public void Task8_ValidData_And_Answer()
        {
            var td = new TaskData();
            new Type5.Task8().GenerateData(td);
            TaskAssert.AssertInputCount(td, 1, "3.5.8");
            TaskAssert.AssertValidAnswer(td.Answer[0]);

            double m = double.Parse(td.InputData[0], System.Globalization.CultureInfo.InvariantCulture);

            // Считаем ожидаемое: m^2 / 2
            double expected = (m * m) / 2.0;

            // Читаем ответ (он тоже с точкой)
            double actual = double.Parse(td.Answer[0], System.Globalization.CultureInfo.InvariantCulture);

            Assert.AreEqual(expected, actual, 1e-9,
                $"3.5.8: для m={m} ожидалось отношение {expected}, получено {actual}.");
        }
    }

    [TestClass]
    public sealed class TestBlock3Type6
    {
        [TestMethod]
        public void Task1_SurfaceAreaIsFourTimesCentralSection()
        {
            foreach (var (input, answer) in TaskAssert.GeneratePositiveNumericSamples("3.6.1", 1))
                Assert.AreEqual(4 * input[0], answer, "3.6.1: площадь сферы равна четырём площадям большого круга.");
        }

        [TestMethod]
        public void Task2_CombinedSphereHasSumOfSurfaceAreas()
        {
            foreach (var (input, answer) in TaskAssert.GeneratePositiveNumericSamples("3.6.2", 2))
                Assert.AreEqual(input[0] * input[0] + input[1] * input[1], answer * answer,
                    "3.6.2: квадрат искомого радиуса равен сумме квадратов данных радиусов.");
        }

        [TestMethod]
        public void Task3_SurfaceAreaRatioIsSquareOfRadiusRatio()
        {
            foreach (var (input, answer) in TaskAssert.GeneratePositiveNumericSamples("3.6.3", 1))
            {
                Assert.IsTrue(input[0] > 1, "3.6.3: первый радиус должен быть больше второго.");
                Assert.AreEqual(input[0] * input[0], answer, "3.6.3: площади относятся как квадраты радиусов.");
            }
        }

        [TestMethod]
        public void Task4_VolumeRatioIsCubeOfRadiusRatio()
        {
            foreach (var (input, answer) in TaskAssert.GeneratePositiveNumericSamples("3.6.4", 1))
            {
                Assert.IsTrue(input[0] > 1, "3.6.4: первый радиус должен быть больше второго.");
                Assert.AreEqual(input[0] * input[0] * input[0], answer, "3.6.4: объёмы относятся как кубы радиусов.");
            }
        }
    }

    [TestClass]
    public sealed class TestBlock3Type7
    {
        [TestMethod]
        public void Task1_ValidData_And_Answer()
        {
            var td = new TaskData();
            new Type7.Task1().GenerateData(td);
            TaskAssert.AssertInputCount(td, 1, "3.7.1");
            TaskAssert.AssertValidAnswer(td.Answer[0]);

            // Читаем с точкой, без Replace
            double r = double.Parse(td.InputData[0], System.Globalization.CultureInfo.InvariantCulture);
            double expected = 4 * r * r * r;
            double actual = double.Parse(td.Answer[0], System.Globalization.CultureInfo.InvariantCulture);

            Assert.AreEqual(expected, actual, 1e-9,
                $"3.7.1: для r={r} ожидался объём {expected}.");
        }

        [TestMethod]
        public void Task2_ValidData_And_Answer()
        {
            var td = new TaskData();
            new Type7.Task2().GenerateData(td);
            TaskAssert.AssertInputCount(td, 1, "3.7.2");
            TaskAssert.AssertValidAnswer(td.Answer[0]);

            double r = double.Parse(td.InputData[0], System.Globalization.CultureInfo.InvariantCulture);
            double expected = 4 * r * r * r;
            double actual = double.Parse(td.Answer[0], System.Globalization.CultureInfo.InvariantCulture);

            Assert.AreEqual(expected, actual, 1e-9);
        }

        [TestMethod]
        public void Task3_ValidData_And_Answer()
        {
            var td = new TaskData();
            new Type7.Task3().GenerateData(td);
            TaskAssert.AssertInputCount(td, 2, "3.7.3");
            TaskAssert.AssertValidAnswer(td.Answer[0]);

            // Читаем с точкой, без Replace
            double r = double.Parse(td.InputData[0], System.Globalization.CultureInfo.InvariantCulture);
            double v = double.Parse(td.InputData[1], System.Globalization.CultureInfo.InvariantCulture);

            double expected = v / (4 * r * r);
            double actual = double.Parse(td.Answer[0], System.Globalization.CultureInfo.InvariantCulture);

            Assert.AreEqual(expected, actual, 1e-9,
                $"3.7.3: для r={r}, V={v} ожидалась высота {expected}.");
        }

        [TestMethod]
        public void Task4_ValidData_And_Answer()
        {
            var td = new TaskData();
            new Type7.Task4().GenerateData(td);
            TaskAssert.AssertInputCount(td, 3, "3.7.4");
            TaskAssert.AssertValidAnswer(td.Answer[0]);

            var height = Regex.Match(td.InputData[2], @"^(\d+)/π$");
            Assert.IsTrue(height.Success, "Высота должна быть задана дробью со знаменателем π.");
            int a = int.Parse(td.InputData[0], CultureInfo.InvariantCulture);
            int b = int.Parse(td.InputData[1], CultureInfo.InvariantCulture);
            int numerator = int.Parse(height.Groups[1].Value, CultureInfo.InvariantCulture);
            decimal volume = decimal.Parse(td.Answer[0], CultureInfo.InvariantCulture);
            Assert.AreEqual((decimal)(numerator * (a * a + b * b)), 4 * volume);
        }

        [TestMethod]
        public void Task5_ValidData_And_Answer()
        {
            var td = new TaskData();
            new Type7.Task5().GenerateData(td);
            TaskAssert.AssertInputCount(td, 1, "3.7.5");
            TaskAssert.AssertValidAnswer(td.Answer[0]);

            int vc = int.Parse(td.InputData[0]);
            Assert.AreEqual((vc / 3).ToString(), td.Answer[0]);
        }

        [TestMethod]
        public void Task6_ValidData_And_Answer()
        {
            var td = new TaskData();
            new Type7.Task6().GenerateData(td);
            TaskAssert.AssertInputCount(td, 1, "3.7.6");
            TaskAssert.AssertValidAnswer(td.Answer[0]);

            int vk = int.Parse(td.InputData[0]);
            Assert.AreEqual((vk * 3).ToString(), td.Answer[0]);
        }

        [TestMethod]
        public void Task7_ValidData_And_Answer()
        {
            var td = new TaskData();
            new Type7.Task7().GenerateData(td);
            TaskAssert.AssertInputCount(td, 1, "3.7.7");
            TaskAssert.AssertValidAnswer(td.Answer[0]);

            // S_цил = S_кон * √2.
            // Вход: "k√2", Выход: "2k"
            var m = Regex.Match(td.InputData[0], @"^(\d+)√2$");
            Assert.IsTrue(m.Success);
            int k = int.Parse(m.Groups[1].Value);
            Assert.AreEqual((k * 2).ToString(), td.Answer[0]);
        }

        [TestMethod]
        public void Task8_ValidData_And_Answer()
        {
            var td = new TaskData();
            new Type7.Task8().GenerateData(td);
            TaskAssert.AssertInputCount(td, 1, "3.7.8");
            TaskAssert.AssertValidAnswer(td.Answer[0]);

            // S_кон = S_цил * √2 / 2.
            // Вход: "k√2", Выход: "k"
            var m = Regex.Match(td.InputData[0], @"^(\d+)√2$");
            Assert.IsTrue(m.Success);
            int k = int.Parse(m.Groups[1].Value);
            Assert.AreEqual(k.ToString(), td.Answer[0]);
        }
    }

    [TestClass]
    public sealed class TestBlock1Type8
    {
        [TestMethod]
        public void Task1_ValidData_And_Answer()
        {
            var task = new Type8.Task1();
            for (int i = 0; i < 32; i++)
            {
                var td = new TaskData();
                task.GenerateData(td);
                TaskAssert.AssertInputCount(td, 1, "3.8.1");
                TaskAssert.AssertValidAnswer(td.Answer[0]);

                int edge = int.Parse(td.InputData[0], CultureInfo.InvariantCulture);
                decimal volumeDividedByPi = decimal.Parse(td.Answer[0], CultureInfo.InvariantCulture);
                Assert.AreEqual((decimal)(edge * edge * edge), 6 * volumeDividedByPi,
                    $"3.8.1: при ребре {edge} значение V/π должно равняться a³/6.");
            }
        }

        [TestMethod]
        public void Task2_CubeEdgeEqualsSphereDiameter()
        {
            foreach (var (input, answer) in TaskAssert.GeneratePositiveNumericSamples("3.8.2", 1))
                Assert.AreEqual(2 * input[0], Math.Cbrt(answer), 1e-9,
                    "3.8.2: ребро описанного куба равно диаметру сферы.");
        }

        [TestMethod]
        public void Task3_BoxEdgesEqualSphereDiameter()
        {
            foreach (var (input, answer) in TaskAssert.GeneratePositiveNumericSamples("3.8.3", 1))
                Assert.AreEqual(2 * input[0], Math.Cbrt(answer), 1e-9,
                    "3.8.3: каждое ребро описанного параллелепипеда равно диаметру сферы.");
        }

        [TestMethod]
        public void Task4_CylinderSurfaceHasCorrectRatioToSphereSurface()
        {
            foreach (var (input, answer) in TaskAssert.GeneratePositiveNumericSamples("3.8.4", 1))
                Assert.AreEqual(3 * input[0], 2 * answer,
                    "3.8.4: полная поверхность цилиндра равна 3/2 площади сферы.");
        }

        [TestMethod]
        public void Task5_SphereSurfaceHasCorrectRatioToCylinderSurface()
        {
            foreach (var (input, answer) in TaskAssert.GeneratePositiveNumericSamples("3.8.5", 1))
                Assert.AreEqual(2 * input[0], 3 * answer,
                    "3.8.5: площадь сферы равна 2/3 полной поверхности цилиндра.");
        }

        [TestMethod]
        public void Task6_CylinderVolumeHasCorrectRatioToBallVolume()
        {
            foreach (var (input, answer) in TaskAssert.GeneratePositiveNumericSamples("3.8.6", 1))
                Assert.AreEqual(3 * input[0], 2 * answer,
                    "3.8.6: объём описанного цилиндра равен 3/2 объёма шара.");
        }

        [TestMethod]
        public void Task7_BallVolumeHasCorrectRatioToCylinderVolume()
        {
            foreach (var (input, answer) in TaskAssert.GeneratePositiveNumericSamples("3.8.7", 1))
                Assert.AreEqual(2 * input[0], 3 * answer,
                    "3.8.7: объём вписанного шара равен 2/3 объёма цилиндра.");
        }

        [TestMethod]
        public void Task8_ConeSlantHeightFollowsPythagoras()
        {
            foreach (var (input, answer) in TaskAssert.GeneratePositiveNumericSamples("3.8.8", 1))
                Assert.AreEqual(input[0] * Math.Sqrt(2), answer, 1e-9,
                    "3.8.8: высота конуса и радиус основания равны радиусу сферы.");
        }

        [TestMethod]
        public void Task9_SphereRadiusFollowsPythagoras()
        {
            foreach (var (input, answer) in TaskAssert.GeneratePositiveNumericSamples("3.8.9", 1))
                Assert.AreEqual(input[0], answer * Math.Sqrt(2), 1e-9,
                    "3.8.9: образующая равна радиусу сферы, умноженному на корень из двух.");
        }

        [TestMethod]
        public void Task10_BallVolumeIsFourTimesConeVolume()
        {
            foreach (var (input, answer) in TaskAssert.GeneratePositiveNumericSamples("3.8.10", 1))
                Assert.AreEqual(4 * input[0], answer, "3.8.10: объём шара равен четырём объёмам конуса.");
        }

        [TestMethod]
        public void Task11_ConeVolumeIsQuarterOfBallVolume()
        {
            foreach (var (input, answer) in TaskAssert.GeneratePositiveNumericSamples("3.8.11", 1))
                Assert.AreEqual(input[0], 4 * answer, "3.8.11: объём конуса равен четверти объёма шара.");
        }
    }
}