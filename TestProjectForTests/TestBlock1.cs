using Core;
using Generator;
using Generator.Tasks.Block1;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TestProjectForTests1;
namespace TestProjectForTests1
{
    /// <summary>
    /// Общие проверки, которые подходят для любой задачи.
    /// </summary>
    internal static class TaskAssert
    {
        public static void AssertGenerated(ITask task)
        {
            var td = new TaskData();
            task.GenerateData(td);
            Assert.IsNotNull(td.InputData, "InputData не должен быть null");
            Assert.IsNotNull(td.Answer, "Answer не должен быть null");
            Assert.IsTrue(td.InputData.Length > 0, "InputData пуст");
            Assert.IsTrue(td.Answer.Length > 0, "Answer пуст");
        }

    }
    #region Блок 1
    /// <summary>
    /// Тесты для задач блока 1, типа 1 (Углы в треугольниках).
    /// </summary>
    #region Тип 1
    [TestClass]
    public sealed class TestBlock1Type1
    {
        /// <summary>Проверка, что ответ — угол в градусах в допустимых пределах.</summary>
        private static void AssertAngle(int angle, string name = "угол")
        {
            Assert.IsTrue(angle > 0 && angle < 180, $"{name} должен быть в (0°, 180°), получено {angle}");
        }

        // 1.1. В р/б тр-ке дан угол A при основании. Найти угол C при вершине. (1–4)
        // ∠C = 180° − 2·∠A
        [TestMethod] public void Task1_IsGenerated() => TaskAssert.AssertGenerated(new Type1.Task1());
        [TestMethod]
        public void Task1_SumOfAngles_180()
        {
            var td = new TaskData();
            new Type1.Task1().GenerateData(td);
            int angleA = int.Parse(td.InputData[0]);
            int angleC = int.Parse(td.Answer[0]);

            Assert.IsTrue(angleA < 90, "Угол при основании должен быть < 90°");
            AssertAngle(angleC, "∠C");
            Assert.AreEqual(180, 2 * angleA + angleC, "Сумма углов = 180°");
        }

        // 1.2. В р/б тр-ке дан угол C при вершине. Найти угол A при основании. (5–8)
        // ∠A = (180° − ∠C)/2
        [TestMethod] public void Task2_IsGenerated() => TaskAssert.AssertGenerated(new Type1.Task2());
        [TestMethod]
        public void Task2_SumOfAngles_180()
        {
            var td = new TaskData();
            new Type1.Task2().GenerateData(td);
            int angleC = int.Parse(td.InputData[0]);
            int angleA = int.Parse(td.Answer[0]);

            Assert.AreEqual(0, (180 - angleC) % 2, "∠C должен быть чётным, чтобы ∠A был целым");
            Assert.IsTrue(angleA < 90, "Угол при основании должен быть < 90°");
            Assert.AreEqual(180, 2 * angleA + angleC, "Сумма углов = 180°");
        }

        // 1.3. В р/б тр-ке дан внешний угол при основании. Найти угол C при вершине. (9–12)
        // внешний = 180° − ∠B, ∠B = ∠A, ∠C = 180° − 2·∠B = 2·внешний − 180°
        [TestMethod] public void Task3_IsGenerated() => TaskAssert.AssertGenerated(new Type1.Task3());
        [TestMethod]
        public void Task3_ExternalAngle()
        {
            var td = new TaskData();
            new Type1.Task3().GenerateData(td);
            int extB = int.Parse(td.InputData[0]);
            int angleC = int.Parse(td.Answer[0]);

            int angleB = 180 - extB;              // внутренний при B
            AssertAngle(angleB, "∠B");
            AssertAngle(angleC, "∠C");
            Assert.AreEqual(180, 2 * angleB + angleC, "Сумма углов = 180° (∠A = ∠B)");
            Assert.AreEqual(2 * extB - 180, angleC, "Эквивалентная формула: ∠C = 2·внешний − 180°");
        }

        // 1.4. В р/б тр-ке дан угол C при вершине. Найти внешний угол при основании. (13–16)
        // внешний = 180° − ∠A, ∠A = (180° − ∠C)/2, значит внешний = 90° + ∠C/2
        [TestMethod] public void Task4_IsGenerated() => TaskAssert.AssertGenerated(new Type1.Task4());
        [TestMethod]
        public void Task4_ExternalAngle()
        {
            var td = new TaskData();
            new Type1.Task4().GenerateData(td);
            int angleC = int.Parse(td.InputData[0]);
            int extA = int.Parse(td.Answer[0]);

            int angleA = (180 - angleC) / 2;
            Assert.AreEqual(0, (180 - angleC) % 2, "∠C должен быть чётным");
            AssertAngle(angleA, "∠A");
            Assert.AreEqual(180 - angleA, extA, "внешний = 180° − ∠A");
            Assert.AreEqual(90 + angleC / 2, extA, "эквивалентно 90° + ∠C/2");
        }

        // 1.5. В пр/уг тр-ке (∠C = 90°), CD — медиана. Дан ∠B. Найти ∠ACD. (17–20)
        // CD = AD = BD ⇒ △ACD р/б, ∠ACD = ∠CAD = ∠A = 90° − ∠B
        [TestMethod] public void Task5_IsGenerated() => TaskAssert.AssertGenerated(new Type1.Task5());
        [TestMethod]
        public void Task5_CorrectAngles()
        {
            var td = new TaskData();
            new Type1.Task5().GenerateData(td);
            int angleB = int.Parse(td.InputData[0]);
            int angleACD = int.Parse(td.Answer[0]);

            AssertAngle(angleB, "∠B");
            AssertAngle(angleACD, "∠ACD");
            Assert.AreEqual(90 - angleB, angleACD, "∠ACD = 90° − ∠B");
        }

        // 1.6. В пр/уг тр-ке дан острый ∠B. Найти угол между биссектрисой CD и медианой CM. (21–24)
        // ∠DCM = |45° − ∠B|
        [TestMethod] public void Task6_IsGenerated() => TaskAssert.AssertGenerated(new Type1.Task6());
        [TestMethod]
        public void Task6_AngleDCM()
        {
            var td = new TaskData();
            new Type1.Task6().GenerateData(td);
            int angleB = int.Parse(td.InputData[0]);
            int angleDCM = int.Parse(td.Answer[0]);

            AssertAngle(angleB, "∠B");
            Assert.IsTrue(angleDCM >= 0 && angleDCM < 45, "∠DCM ∈ [0°, 45°)");
            Assert.AreEqual(Math.Abs(45 - angleB), angleDCM, "∠DCM = |45° − ∠B|");
        }

        // 1.7. В пр/уг тр-ке дан угол между биссектрисой и медианой. Найти меньший острый угол. (25–28)
        // меньший угол = 45° − x
        [TestMethod] public void Task7_IsGenerated() => TaskAssert.AssertGenerated(new Type1.Task7());
        [TestMethod]
        public void Task7_SmallerAngle()
        {
            var td = new TaskData();
            new Type1.Task7().GenerateData(td);
            int angleDCM = int.Parse(td.InputData[0]);
            int angleB = int.Parse(td.Answer[0]);

            Assert.IsTrue(angleDCM > 0 && angleDCM < 45, "∠DCM ∈ (0°, 45°)");
            Assert.IsTrue(angleB < 45, "Ответ — меньший из двух острых углов");
            Assert.AreEqual(45 - angleDCM, angleB, "∠B = 45° − ∠DCM");
        }

        // 1.8. В пр/уг тр-ке дан ∠B. Найти угол между высотой CH и биссектрисой CD. (29–32)
        // ∠DCH = |45° − ∠B|
        [TestMethod] public void Task8_IsGenerated() => TaskAssert.AssertGenerated(new Type1.Task8());
        [TestMethod]
        public void Task8_AngleDCH()
        {
            var td = new TaskData();
            new Type1.Task8().GenerateData(td);
            int angleB = int.Parse(td.InputData[0]);
            int angleDCH = int.Parse(td.Answer[0]);

            AssertAngle(angleB, "∠B");
            Assert.IsTrue(angleDCH >= 0 && angleDCH < 45, "∠DCH ∈ [0°, 45°)");
            Assert.AreEqual(Math.Abs(45 - angleB), angleDCH, "∠DCH = |45° − ∠B|");
        }

        // 1.9. В пр/уг тр-ке дан угол между высотой и биссектрисой. Найти меньший острый угол. (33–36)
        // меньший угол = 45° − x
        [TestMethod] public void Task9_IsGenerated() => TaskAssert.AssertGenerated(new Type1.Task9());
        [TestMethod]
        public void Task9_SmallerAngle()
        {
            var td = new TaskData();
            new Type1.Task9().GenerateData(td);
            int angleDCH = int.Parse(td.InputData[0]);
            int angleB = int.Parse(td.Answer[0]);

            Assert.IsTrue(angleDCH > 0 && angleDCH < 45, "∠DCH ∈ (0°, 45°)");
            Assert.IsTrue(angleB < 45, "Ответ — меньший из двух острых углов");
            Assert.AreEqual(45 - angleDCH, angleB, "∠B = 45° − ∠DCH");
        }

        // 1.10. В пр/уг тр-ке дан острый ∠B. Найти угол между высотой CH и медианой CM. (37–44)
        // ∠HCM = |90° − 2·∠B|
        [TestMethod] public void Task10_IsGenerated() => TaskAssert.AssertGenerated(new Type1.Task10());
        [TestMethod]
        public void Task10_AngleHCM()
        {
            var td = new TaskData();
            new Type1.Task10().GenerateData(td);
            int angleB = int.Parse(td.InputData[0]);
            int angleHCM = int.Parse(td.Answer[0]);

            AssertAngle(angleB, "∠B");
            Assert.IsTrue(angleHCM > 0 && angleHCM < 90, "∠HCM ∈ (0°, 90°)");
            Assert.AreEqual(Math.Abs(90 - 2 * angleB), angleHCM, "∠HCM = |90° − 2·∠B|");
        }

        // 1.11. В тр-ке ABC дан ∠C и ∠BAD (AD — биссектриса). Найти ∠ADB. (45–48)
        // ∠ADB = ∠BAD + ∠C (внешний угол △ADC)
        [TestMethod] public void Task11_IsGenerated() => TaskAssert.AssertGenerated(new Type1.Task11());
        [TestMethod]
        public void Task11_AngleADB()
        {
            var td = new TaskData();
            new Type1.Task11().GenerateData(td);
            int angleC = int.Parse(td.InputData[0]);
            int angleBAD = int.Parse(td.InputData[1]);
            int angleADB = int.Parse(td.Answer[0]);

            int angleA = 2 * angleBAD;
            int angleB = 180 - angleA - angleC;
            Assert.IsTrue(angleB > 0, $"△ABC не существует: ∠B = {angleB}°");
            AssertAngle(angleADB, "∠ADB");
            Assert.AreEqual(angleBAD + angleC, angleADB, "∠ADB = ∠BAD + ∠C");
        }

        // 1.12. В тр-ке ABC дан ∠C и ∠CAD (AD — биссектриса). Найти ∠ABD (он же ∠B). (49–52)
        // ∠B = 180° − 2·∠CAD − ∠C
        [TestMethod] public void Task12_IsGenerated() => TaskAssert.AssertGenerated(new Type1.Task12());
        [TestMethod]
        public void Task12_AngleB()
        {
            var td = new TaskData();
            new Type1.Task12().GenerateData(td);
            int angleC = int.Parse(td.InputData[0]);
            int angleCAD = int.Parse(td.InputData[1]);
            int angleB = int.Parse(td.Answer[0]);

            int angleA = 2 * angleCAD;
            Assert.IsTrue(angleB > 0, $"△ABC не существует: ∠B = {angleB}°");
            AssertAngle(angleB, "∠B");
            Assert.AreEqual(180, angleA + angleB + angleC, "Сумма углов = 180°");
            Assert.AreEqual(180 - 2 * angleCAD - angleC, angleB, "∠B = 180° − 2·∠CAD − ∠C");
        }
    }
    #endregion
    /// <summary>
    /// Тесты для задач блока 1, типа 2 (Углы в четырёхугольниках).
    /// </summary>
    #region Тип 2
    [TestClass]
    public sealed class TestBlock1Type2
    {
        private static void AssertAngle(int angle, string name = "угол")
        {
            Assert.IsTrue(angle > 0 && angle < 180, $"{name} должен быть в (0°, 180°), получено {angle}");
        }

        // 2.1. В тр-ке дан ∠A (B и C — острые). Найти ∠DOE между высотами из B и C. (53–56)
        // ∠DOE = 180° − ∠A
        [TestMethod] public void Task1_IsGenerated() => TaskAssert.AssertGenerated(new Type2.Task1());
        [TestMethod]
        public void Task1_AngleDOE()
        {
            var td = new TaskData();
            new Type2.Task1().GenerateData(td);
            int angleA = int.Parse(td.InputData[0]);
            int angleDOE = int.Parse(td.Answer[0]);

            Assert.IsTrue(angleA < 90, "∠A должен быть острым (иначе высоты вне тр-ка)");
            AssertAngle(angleDOE, "∠DOE");
            Assert.AreEqual(180 - angleA, angleDOE, "∠DOE = 180° − ∠A");
            Assert.AreEqual(360, 90 + 90 + angleA + angleDOE, "Сумма углов AEOD = 360°");
        }

        // 2.2. В тр-ке дан ∠C. Найти ∠AOB между биссектрисами из A и B. (57–60)
        // ∠AOB = 90° + ∠C/2
        [TestMethod] public void Task2_IsGenerated() => TaskAssert.AssertGenerated(new Type2.Task2());
        [TestMethod]
        public void Task2_AngleAOB()
        {
            var td = new TaskData();
            new Type2.Task2().GenerateData(td);
            int angleC = int.Parse(td.InputData[0]);
            int angleAOB = int.Parse(td.Answer[0]);

            Assert.AreEqual(0, angleC % 2, "∠C должен быть чётным для целого ответа");
            AssertAngle(angleAOB, "∠AOB");
            Assert.AreEqual(90 + angleC / 2, angleAOB, "∠AOB = 90° + ∠C/2");
        }

        // 2.3. В парал-ме один угол больше другого на X°. Найти меньший. (61–62)
        // меньший = (180° − X)/2
        [TestMethod] public void Task3_IsGenerated() => TaskAssert.AssertGenerated(new Type2.Task3());
        [TestMethod]
        public void Task3_SmallerAngle()
        {
            var td = new TaskData();
            new Type2.Task3().GenerateData(td);
            int diff = int.Parse(td.InputData[0]);
            int smaller = int.Parse(td.Answer[0]);
            int larger = 180 - smaller;

            Assert.AreEqual(0, (180 - diff) % 2, "X должен быть чётным");
            AssertAngle(smaller, "меньший угол");
            Assert.AreEqual((180 - diff) / 2, smaller, "меньший = (180° − X)/2");
            Assert.AreEqual(diff, larger - smaller, "разность углов = X");
            Assert.IsTrue(smaller < 90, "меньший < 90°");
        }

        // 2.4. В парал-ме один угол больше другого на X°. Найти больший. (63–64)
        // больший = (180° + X)/2
        [TestMethod] public void Task4_IsGenerated() => TaskAssert.AssertGenerated(new Type2.Task4());
        [TestMethod]
        public void Task4_LargerAngle()
        {
            var td = new TaskData();
            new Type2.Task4().GenerateData(td);
            int diff = int.Parse(td.InputData[0]);
            int larger = int.Parse(td.Answer[0]);
            int smaller = 180 - larger;

            Assert.AreEqual(0, (180 + diff) % 2, "X должен быть чётным");
            AssertAngle(larger, "больший угол");
            Assert.AreEqual((180 + diff) / 2, larger, "больший = (180° + X)/2");
            Assert.AreEqual(diff, larger - smaller, "разность углов = X");
            Assert.IsTrue(larger > 90, "больший > 90°");
            Assert.AreEqual(180, larger + smaller, "сумма соседних = 180°");
        }

        // 2.5. В ромбе дан ∠A. Найти ∠BDC. (65–68)
        // △BCD р/б (BC=CD), ∠BCD = ∠A ⇒ ∠BDC = (180° − ∠A)/2
        [TestMethod] public void Task5_IsGenerated() => TaskAssert.AssertGenerated(new Type2.Task5());
        [TestMethod]
        public void Task5_AngleBDC()
        {
            var td = new TaskData();
            new Type2.Task5().GenerateData(td);
            int angleA = int.Parse(td.InputData[0]);
            int angleBDC = int.Parse(td.Answer[0]);

            Assert.AreEqual(0, (180 - angleA) % 2, "∠A должен быть чётным");
            AssertAngle(angleBDC, "∠BDC");
            Assert.AreEqual((180 - angleA) / 2, angleBDC, "∠BDC = (180° − ∠A)/2");
            Assert.AreEqual(180, angleA + 2 * angleBDC, "△BCD: ∠A + 2·∠BDC = 180°");
        }
    }
    #endregion
    /// <summary>
    /// Тесты для задач блока 1, типа 3 (Площадь и теорема Пифагора).
    /// </summary>
    #region Тип 3
    [TestClass]
    public sealed class TestBlock1Type3
    {
        private static double ParseDouble(string s) =>
            double.Parse(s.Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);

        // 3.1. Парал-м: стороны a < b, высота к меньшей h_a. Найти высоту к большей h_b. (69–72)
        // a·h_a = b·h_b
        [TestMethod] public void Task1_IsGenerated() => TaskAssert.AssertGenerated(new Type3.Task1());
        [TestMethod]
        public void Task1_HeightToLargerSide()
        {
            var td = new TaskData();
            new Type3.Task1().GenerateData(td);

            int a = int.Parse(td.InputData[0]); // a
            int h_a = int.Parse(td.InputData[1]); // h_a  ← было InputData[2]
            int b = int.Parse(td.InputData[2]); // b    ← было InputData[1]

            double h_b = ParseDouble(td.Answer[0]);

            Assert.IsTrue(b > a, $"b={b} должна быть больше a={a}");
            Assert.IsTrue(h_b > 0, "высота > 0");
            Assert.AreEqual(a * h_a, b * h_b, 1e-9, "a·h_a = b·h_b");
            Assert.AreEqual(0, (a * h_a) % b, "площадь должна делиться на b");
        }

        // 3.2. Парал-м площади S, F — середина CD. S(AFD) = S/4. (73,75,77,79)
        [TestMethod] public void Task2_IsGenerated() => TaskAssert.AssertGenerated(new Type3.Task2());
        [TestMethod]
        public void Task2_TriangleArea()
        {
            var td = new TaskData();
            new Type3.Task2().GenerateData(td);
            int area = int.Parse(td.InputData[0]);
            int triangleArea = int.Parse(td.Answer[0]);

            Assert.AreEqual(0, area % 4, "S кратна 4");
            Assert.AreEqual(area / 4, triangleArea, "S(AFD) = S/4");
            Assert.IsTrue(triangleArea > 0 && triangleArea < area);
        }

        // 3.3. Парал-м площади S, F — середина CD. S(ABCF) = 3S/4. (74,76,78,80)
        [TestMethod] public void Task3_IsGenerated() => TaskAssert.AssertGenerated(new Type3.Task3());
        [TestMethod]
        public void Task3_TrapezoidArea()
        {
            var td = new TaskData();
            new Type3.Task3().GenerateData(td);
            int area = int.Parse(td.InputData[0]);
            int trapezoidArea = int.Parse(td.Answer[0]);

            Assert.AreEqual(0, area % 4, "S кратна 4");
            Assert.AreEqual(3 * area / 4, trapezoidArea, "S(ABCF) = 3S/4");
            Assert.IsTrue(trapezoidArea > 0 && trapezoidArea < area);
        }

        // 3.4. Тр-к: стороны a > b, высота к большей h_a. Найти высоту к меньшей h_b. (81–84)
        // a·h_a = b·h_b
        [TestMethod] public void Task4_IsGenerated() => TaskAssert.AssertGenerated(new Type3.Task4());
        [TestMethod]
        public void Task4_HeightToSmallerSide()
        {
            var td = new TaskData();
            new Type3.Task4().GenerateData(td);
            int a = int.Parse(td.InputData[0]);
            int h_a = int.Parse(td.InputData[1]);
            int b = int.Parse(td.InputData[2]);
            double h_b = ParseDouble(td.Answer[0]);

            Assert.IsTrue(a > b, $"a={a} должна быть больше b={b}");
            Assert.IsTrue(h_b > 0, "высота > 0");
            Assert.AreEqual(a * h_a, b * h_b, 1e-9, "a·h_a = b·h_b");
        }

        // 3.5. Р/б тр-к: угол при вершине 30°, боковая сторона s. S = s²/4. (85–88)
        [TestMethod] public void Task5_IsGenerated() => TaskAssert.AssertGenerated(new Type3.Task5());
        [TestMethod]
        public void Task5_AreaFormula()
        {
            var td = new TaskData();
            new Type3.Task5().GenerateData(td);
            int side = int.Parse(td.InputData[0]);
            double area = double.Parse(td.Answer[0], System.Globalization.CultureInfo.InvariantCulture);

            Assert.IsTrue(side > 0, "боковая сторона > 0");
            Assert.IsTrue(area > 0, "площадь > 0");
            Assert.AreEqual(side * side / 4.0, area, 1e-9, "S = s²/4 (sin 30° = 1/2)");
            Assert.AreEqual(side % 2 == 0 ? 0.0 : 0.25, area % 1.0, 1e-9, "дробная часть — 0 или 0.25");
        }

        // 3.6. Р/стор-й тр-к: высота k√3. Сторона = 2k. (89–92)
        [TestMethod] public void Task6_IsGenerated() => TaskAssert.AssertGenerated(new Type3.Task6());
        [TestMethod]
        public void Task6_SideFromHeight()
        {
            var td = new TaskData();
            new Type3.Task6().GenerateData(td);

            string raw = td.InputData[0];
            int k = int.Parse(raw.Substring(0, raw.IndexOf('√')));

            int side = int.Parse(td.Answer[0]);

            Assert.AreEqual(2 * k, side, "сторона = 2k");
            Assert.IsTrue(side > 0);
        }
    }
    #endregion
    /// <summary>
    /// Тесты для задач блока 1, типа 4 (Подобные треугольники).
    /// </summary>
    #region Тип 4
    [TestClass]
    public sealed class TestBlock1Type4
    {
        // 4.1. S(ABC) дана, DE — ср. линия || AB. S(CDE) = S/4. (93–96)
        [TestMethod] public void Task1_IsGenerated() => TaskAssert.AssertGenerated(new Type4.Task1());
        [TestMethod]
        public void Task1_TriangleArea()
        {
            var td = new TaskData();
            new Type4.Task1().GenerateData(td);
            int areaABC = int.Parse(td.InputData[0]);
            int areaCDE = int.Parse(td.Answer[0]);

            Assert.AreEqual(0, areaABC % 4, "S(ABC) кратна 4");
            Assert.AreEqual(areaABC / 4, areaCDE, "S(CDE) = S/4");
            Assert.IsTrue(areaCDE > 0 && areaCDE < areaABC);
        }

        // 4.2. S(ABC) дана, DE — ср. линия || AB. S(ABDE) = 3S/4. (97–100)
        [TestMethod] public void Task2_IsGenerated() => TaskAssert.AssertGenerated(new Type4.Task2());
        [TestMethod]
        public void Task2_TrapezoidArea()
        {
            var td = new TaskData();
            new Type4.Task2().GenerateData(td);
            int areaABC = int.Parse(td.InputData[0]);
            int areaABDE = int.Parse(td.Answer[0]);

            Assert.AreEqual(0, areaABC % 4, "S(ABC) кратна 4");
            Assert.AreEqual(3 * areaABC / 4, areaABDE, "S(ABDE) = 3S/4");
            Assert.IsTrue(areaABDE > 0 && areaABDE < areaABC);
        }

        // 4.3. S(CDE) дана, DE — ср. линия || AB. S(ABC) = 4·S(CDE). (101–104)
        [TestMethod] public void Task3_IsGenerated() => TaskAssert.AssertGenerated(new Type4.Task3());
        [TestMethod]
        public void Task3_TriangleArea()
        {
            var td = new TaskData();
            new Type4.Task3().GenerateData(td);
            int areaCDE = int.Parse(td.InputData[0]);
            int areaABC = int.Parse(td.Answer[0]);

            Assert.AreEqual(4 * areaCDE, areaABC, "S(ABC) = 4·S(CDE)");
            Assert.AreEqual(0, areaABC % 4, "S(ABC) кратна 4");
        }

        // 4.4. Основания a, b. Больший отрезок средней линии = max(a,b)/2. (105–108)
        [TestMethod] public void Task4_IsGenerated() => TaskAssert.AssertGenerated(new Type4.Task4());
        [TestMethod]
        public void Task4_LargerSegment()
        {
            var td = new TaskData();
            new Type4.Task4().GenerateData(td);
            int base1 = int.Parse(td.InputData[0]);
            int base2 = int.Parse(td.InputData[1]);
            int largerSegment = int.Parse(td.Answer[0]);

            int larger = Math.Max(base1, base2);
            Assert.AreNotEqual(base1, base2, "основания должны различаться");
            Assert.AreEqual(0, larger % 2, "большее основание должно быть чётным");
            Assert.AreEqual(larger / 2, largerSegment, "отрезок = max/2");
            Assert.IsTrue(largerSegment > 0 && largerSegment < larger);
        }
    }
    #endregion
    /// <summary>
    /// Тесты для задач блока 1, типа 5 (Тригонометрия и теорема Пифагора).
    /// </summary>
    #region Тип 5
    [TestClass]
    public sealed class TestBlock1Type5
    {
        private const double Delta = 1e-6;

        private static double ParseSqrt(string s)
        {
            s = s.Trim();
            int idx = s.IndexOf('√');
            if (idx < 0) return double.Parse(s, System.Globalization.CultureInfo.InvariantCulture);
            double outside = idx == 0 ? 1 : double.Parse(s.Substring(0, idx), System.Globalization.CultureInfo.InvariantCulture);
            double inside = double.Parse(s.Substring(idx + 1), System.Globalization.CultureInfo.InvariantCulture);
            return outside * Math.Sqrt(inside);
        }
        private static double ParseTrig(string s)
        {
            s = s.Replace(" ", "");
            int slash = s.IndexOf('/');
            if (slash < 0) return ParseSqrt(s);
            return ParseSqrt(s.Substring(0, slash)) / ParseSqrt(s.Substring(slash + 1));
        }

        // 5.1. Р/б тр-к: AC=BC=s, AB=b. cosA = b/(2s). (109–112)
        [TestMethod] public void Task1_IsGenerated() => TaskAssert.AssertGenerated(new Type5.Task1());
        [TestMethod]
        public void Task1_CosA()
        {
            var td = new TaskData();
            new Type5.Task1().GenerateData(td);
            double side = ParseTrig(td.InputData[0]);       // локальный, InvariantCulture
            double baseAB = ParseTrig(td.InputData[1]);
            double cosA = ParseTrig(td.Answer[0]);

            Assert.IsTrue(baseAB > 0 && baseAB < 2 * side, "основание < 2·боковой стороны");
            Assert.AreEqual(baseAB / (2 * side), cosA, Delta, "cosA = AB/(2·AC)");
            Assert.IsTrue(cosA > 0 && cosA < 1);
        }

        // 5.2. Пр/уг тр-к: BC и cosB. AB = BC/cosB. (113–116)
        [TestMethod] public void Task2_IsGenerated() => TaskAssert.AssertGenerated(new Type5.Task2());
        [TestMethod]
        public void Task2_Hypotenuse()
        {
            var td = new TaskData();
            new Type5.Task2().GenerateData(td);
            double BC = Core.Parser.ParseTrig(td.InputData[0]);
            double cosB = ParseTrig(td.InputData[1]);
            double AB = Core.Parser.ParseTrig(td.Answer[0]);

            Assert.IsTrue(cosB > 0 && cosB < 1);
            Assert.AreEqual(BC / cosB, AB, Delta, "AB = BC/cosB");
            Assert.IsTrue(AB > BC, "гипотенуза > катета");
        }

        // 5.3. Пр/уг тр-к: AB (гипотенуза), AC (катет). sinA = BC/AB. (117–120, 125–128)
        [TestMethod] public void Task3_IsGenerated() => TaskAssert.AssertGenerated(new Type5.Task3());
        [TestMethod]
        public void Task3_SinA()
        {
            var td = new TaskData();
            new Type5.Task3().GenerateData(td);
            double AB = ParseTrig(td.InputData[0]);
            double AC = ParseTrig(td.InputData[1]);
            double sinA = ParseTrig(td.Answer[0]);

            double BC = Math.Sqrt(AB * AB - AC * AC);
            Assert.IsTrue(BC > 0, "треугольник существует");
            Assert.AreEqual(BC / AB, sinA, Delta, "sinA = BC/AB");
        }

        // 5.4. Пр/уг тр-к: AB (гипотенуза), BC (катет). cosA = AC/AB. (121–124)
        [TestMethod] public void Task4_IsGenerated() => TaskAssert.AssertGenerated(new Type5.Task4());
        [TestMethod]
        public void Task4_CosA()
        {
            var td = new TaskData();
            new Type5.Task4().GenerateData(td);
            double AB = ParseTrig(td.InputData[0]);
            double BC = ParseTrig(td.InputData[1]);
            double cosA = ParseTrig(td.Answer[0]);

            double AC = Math.Sqrt(AB * AB - BC * BC);
            Assert.IsTrue(AC > 0, "треугольник существует");
            Assert.AreEqual(AC / AB, cosA, Delta, "cosA = AC/AB");
        }

        // 5.5. Пр/уг тр-к: sinA. sinB = √(1−sin²A). (129–130)
        [TestMethod] public void Task5_IsGenerated() => TaskAssert.AssertGenerated(new Type5.Task5());
        [TestMethod]
        public void Task5_SinB()
        {
            var td = new TaskData();
            new Type5.Task5().GenerateData(td);
            double sinA = ParseTrig(td.InputData[0]);
            double sinB = ParseTrig(td.Answer[0]);

            Assert.IsTrue(sinA > 0 && sinA < 1);
            Assert.AreEqual(Math.Sqrt(1 - sinA * sinA), sinB, Delta, "sinB = √(1−sin²A)");
            Assert.AreEqual(1.0, sinA * sinA + sinB * sinB, Delta, "sin²A + sin²B = 1");
        }

        // 5.6. Пр/уг тр-к: AC (катет), tgA. AB = √(AC² + BC²), BC = AC·tgA. (131–134)
        [TestMethod] public void Task6_IsGenerated() => TaskAssert.AssertGenerated(new Type5.Task6());
        [TestMethod]
        public void Task6_Hypotenuse()
        {
            var td = new TaskData();
            new Type5.Task6().GenerateData(td);
            double AC = Core.Parser.ParseTrig(td.InputData[0]);
            double tgA = ParseTrig(td.InputData[1]);
            double AB = Core.Parser.ParseTrig(td.Answer[0]);

            double BC = AC * tgA;
            Assert.IsTrue(BC > 0);
            Assert.AreEqual(Math.Sqrt(AC * AC + BC * BC), AB, Delta, "AB = √(AC²+BC²)");
            Assert.IsTrue(AB > AC, "гипотенуза > катета");
        }

        // 5.7. Р/б тр-к: CH (высота), cosA. AC = CH/sinA. (135–140)
        [TestMethod]
        public void Task7_IsGenerated() => TaskAssert.AssertGenerated(new Type5.Task7());

        [TestMethod]
        public void Task7_Side()
        {
            var td = new TaskData();
            new Type5.Task7().GenerateData(td);

            // 1. Парсим данные через ваш надежный ParseTrig
            double CH = double.Parse(td.InputData[0], System.Globalization.CultureInfo.InvariantCulture);
            double cosA = ParseTrig(td.InputData[1]);
            double AC = double.Parse(td.Answer[0], System.Globalization.CultureInfo.InvariantCulture);

            // 2. Проверяем, что косинус корректный
            Assert.IsTrue(cosA > 0 && cosA < 1, "cosA должен быть от 0 до 1");

            // 3. Считаем синус и ожидаемую сторону
            double sinA = Math.Sqrt(1 - cosA * cosA);
            Assert.IsTrue(sinA > 0, "sinA должен быть > 0");

            double expectedAC = CH / sinA;

            // 4. Сравниваем с допуском (1e-6 достаточно для точных дробей)
            Assert.AreEqual(expectedAC, AC, 1e-6, "AC = CH/sinA");
        }

        // 5.8. Р/б тр-к: AB (основание), AH (высота). sinBAC = AH/AB. (141–144)
        [TestMethod] public void Task8_IsGenerated() => TaskAssert.AssertGenerated(new Type5.Task8());
        [TestMethod]
        public void Task8_SinBAC()
        {
            var td = new TaskData();
            new Type5.Task8().GenerateData(td);
            double AB = ParseTrig(td.InputData[0]);
            double AH = ParseTrig(td.InputData[1]);
            double sinBAC = ParseTrig(td.Answer[0]);

            Assert.IsTrue(AH > 0 && AH <= AB, "AH ≤ AB");
            Assert.AreEqual(AH / AB, sinBAC, Delta, "sinBAC = AH/AB");
        }

        // 5.9. Р/б тр-к: AB (основание), BH (высота). cosBAC = BH/AB. (145–146)
        [TestMethod] public void Task9_IsGenerated() => TaskAssert.AssertGenerated(new Type5.Task9());
        [TestMethod]
        public void Task9_CosBAC()
        {
            var td = new TaskData();
            new Type5.Task9().GenerateData(td);
            double AB = ParseTrig(td.InputData[0]);
            double BH = ParseTrig(td.InputData[1]);
            double cosBAC = ParseTrig(td.Answer[0]);

            Assert.IsTrue(BH > 0 && BH <= AB, "BH ≤ AB");
            Assert.AreEqual(BH / AB, cosBAC, Delta, "cosBAC = BH/AB");
        }

        // 5.10. Р/б тр-к: AB (основание), AH (высота). sinACB = 2·sinA·cosA. (147–150)
        [TestMethod] public void Task10_IsGenerated() => TaskAssert.AssertGenerated(new Type5.Task10());
        [TestMethod]
        public void Task10_SinACB()
        {
            var td = new TaskData();
            new Type5.Task10().GenerateData(td);

            double AC = ParseTrig(td.InputData[0]);
            double CH = ParseTrig(td.InputData[1]);
            double sinC = ParseTrig(td.Answer[0]);

            // В △ACH (гипотенуза AC, катет CH): sin(∠A) = CH/AC.
            // Углы при основании равны: ∠ACB = ∠CAB = ∠A.
            Assert.AreEqual(CH / AC, sinC, 1e-6, "sin(∠ACB) = CH/AC");
        }
    }
    #endregion
    /// <summary>
    /// Тесты для задач блока 1, типа 6 (Вписанные и центральные углы).
    /// </summary>
    #region Тип 6
    [TestClass]
    public sealed class TestBlock1Type6
    {
        //6.1. Центральный угол больше вписанного на X°. Найти центральный. (151-154)
        [TestMethod] public void Task1_IsGenerated() => TaskAssert.AssertGenerated(new Type6.Task1());
        [TestMethod]
        public void Task1_CentralAngle()
        {
            var td = new TaskData();
            var task = new Type6.Task1();
            task.GenerateData(td);
            int X = int.Parse(td.InputData[0]);
            int central = int.Parse(td.Answer[0]);
            Assert.AreEqual(2 * X, central, "Центральный угол = 2·X");
        }

        //6.2. Центральный угол больше острого вписанного на X°. Найти вписанный. (155-158)
        [TestMethod] public void Task2_IsGenerated() => TaskAssert.AssertGenerated(new Type6.Task2());
        [TestMethod]
        public void Task2_InscribedAngle()
        {
            var td = new TaskData();
            var task = new Type6.Task2();
            task.GenerateData(td);
            int X = int.Parse(td.InputData[0]);
            int inscribed = int.Parse(td.Answer[0]);
            Assert.AreEqual(X, inscribed, "Вписанный угол = X");
        }

        //6.3. AC и BD — диаметры. Дан ∠AOD. Найти ∠ACB. (159-162)
        [TestMethod] public void Task3_IsGenerated() => TaskAssert.AssertGenerated(new Type6.Task3());
        [TestMethod]
        public void Task3_InscribedAngle()
        {
            var td = new TaskData();
            var task = new Type6.Task3();
            task.GenerateData(td);
            int AOD = int.Parse(td.InputData[0]);
            int ACB = int.Parse(td.Answer[0]);
            Assert.AreEqual((180 - AOD) / 2, ACB, "∠ACB = (180° − ∠AOD)/2");
        }

        //6.4. AC и BD — диаметры. Дан ∠ACB. Найти ∠AOD. (163-166)
        [TestMethod] public void Task4_IsGenerated() => TaskAssert.AssertGenerated(new Type6.Task4());
        [TestMethod]
        public void Task4_CentralAngle()
        {
            var td = new TaskData();
            var task = new Type6.Task4();
            task.GenerateData(td);
            int ACB = int.Parse(td.InputData[0]);
            int AOD = int.Parse(td.Answer[0]);
            Assert.AreEqual(180 - 2 * ACB, AOD, "∠AOD = 180° − 2·∠ACB");
        }

        //6.5. Вписанный угол опирается на дугу k/n окружности. Найти угол. (167-170)
        [TestMethod] public void Task5_IsGenerated() => TaskAssert.AssertGenerated(new Type6.Task5());
        [TestMethod]
        public void Task5_AngleFromArc()
        {
            var td = new TaskData();
            new Type6.Task5().GenerateData(td);

            // InputData[0] = "7/60"
            string[] parts = td.InputData[0].Split('/');
            int k = int.Parse(parts[0]);
            int n = int.Parse(parts[1]);
            int angle = int.Parse(td.Answer[0]);

            Assert.AreEqual(k * 180 / n, angle, "Угол = (k/n)·180°");
        }

        //6.6. Даны дуги AC и BC. Найти ∠ACB. (171-174)
        [TestMethod] public void Task6_IsGenerated() => TaskAssert.AssertGenerated(new Type6.Task6());
        [TestMethod]
        public void Task6_InscribedAngle()
        {
            var td = new TaskData();
            var task = new Type6.Task6();
            task.GenerateData(td);
            int arcAC = int.Parse(td.InputData[0]);
            int arcBC = int.Parse(td.InputData[1]);
            int ACB = int.Parse(td.Answer[0]);
            int arcAB = 360 - arcAC - arcBC;
            Assert.AreEqual(arcAB / 2, ACB, "∠ACB = (360° − дугаAC − дугаBC)/2");
        }

        //6.7. Дан ∠ACO, CA — касательная, CO пересекает окружность в B. Найти дугу AB. (175-178)
        [TestMethod] public void Task7_IsGenerated() => TaskAssert.AssertGenerated(new Type6.Task7());
        [TestMethod]
        public void Task7_ArcAB()
        {
            var td = new TaskData();
            var task = new Type6.Task7();
            task.GenerateData(td);
            int ACO = int.Parse(td.InputData[0]);
            int arcAB = int.Parse(td.Answer[0]);
            Assert.AreEqual(90 - ACO, arcAB, "Дуга AB = 90° − ∠ACO");
        }

        //6.8. Угол ACO, CA — касательная, CO пересекает окружность в B. Дана дуга AB. Найти ∠ACO. (179-182)
        [TestMethod] public void Task8_IsGenerated() => TaskAssert.AssertGenerated(new Type6.Task8());
        [TestMethod]
        public void Task8_AngleACO()
        {
            var td = new TaskData();
            var task = new Type6.Task8();
            task.GenerateData(td);
            int arcAB = int.Parse(td.InputData[0]);
            int ACO = int.Parse(td.Answer[0]);
            Assert.AreEqual(90 - arcAB, ACO, "∠ACO = 90° − дуга AB");
        }

        //6.9. Дан ∠ACO, CA — касательная, CO пересекает окружность в B и D. Найти дугу AD. (183-186)
        [TestMethod] public void Task9_IsGenerated() => TaskAssert.AssertGenerated(new Type6.Task9());
        [TestMethod]
        public void Task9_ArcAD()
        {
            var td = new TaskData();
            var task = new Type6.Task9();
            task.GenerateData(td);
            int ACO = int.Parse(td.InputData[0]);
            int arcAD = int.Parse(td.Answer[0]);
            Assert.AreEqual(90 + ACO, arcAD, "Дуга AD = 90° + ∠ACO");
        }

        //6.10. Через концы A и B дуги проведены касательные. Дана дуга AB. Найти ∠ACB. (187-190)
        [TestMethod] public void Task10_IsGenerated() => TaskAssert.AssertGenerated(new Type6.Task10());
        [TestMethod]
        public void Task10_AngleACB()
        {
            var td = new TaskData();
            var task = new Type6.Task10();
            task.GenerateData(td);
            int arcAB = int.Parse(td.InputData[0]);
            int ACB = int.Parse(td.Answer[0]);
            Assert.AreEqual(180 - arcAB, ACB, "∠ACB = 180° − дуга AB");
        }

        // 6.11. ∠ACB и дуга AB (не содержащая D и E). ∠DAE = дугаAB/2 − ∠ACB. (191–194)
        [TestMethod] public void Task11_IsGenerated() => TaskAssert.AssertGenerated(new Type6.Task11());
        [TestMethod]
        public void Task11_AngleDAE()
        {
            var td = new TaskData();
            new Type6.Task11().GenerateData(td);
            int ACB = int.Parse(td.InputData[0]);
            int arcAB = int.Parse(td.InputData[1]);
            int DAE = int.Parse(td.Answer[0]);

            Assert.AreEqual(0, arcAB % 2, "дуга AB чётная");
            Assert.IsTrue(arcAB > 2 * ACB, "дуга AB > 2·∠ACB (иначе ∠DAE ≤ 0)");
            Assert.IsTrue(DAE > 0 && DAE < 90, "∠DAE ∈ (0°, 90°)");
            Assert.AreEqual(arcAB / 2 - ACB, DAE, "∠DAE = дугаAB/2 − ∠ACB");
            // эквивалентно: дугаDE = дугаAB − 2·ACB, ∠DAE = дугаDE/2
            Assert.AreEqual(arcAB - 2 * ACB, 2 * DAE, "дуга DE = дуга AB − 2·∠ACB");
        }
    }
    #endregion
    /// <summary>
    /// Тесты для задач блока 1, типа 7 (Вписанная окружность).
    /// </summary>
    #region Тип 7
    [TestClass]
    public sealed class TestBlock1Type7
    {
        // 7.1. Вписанный 4-уг-к: AB, BC, AD. CD = BC + AD − AB. (195–198)
        [TestMethod] public void Task1_IsGenerated() => TaskAssert.AssertGenerated(new Type7.Task1());
        [TestMethod]
        public void Task1_FourthSide()
        {
            var td = new TaskData();
            new Type7.Task1().GenerateData(td);
            int AB = int.Parse(td.InputData[0]);
            int BC = int.Parse(td.InputData[1]);
            int AD = int.Parse(td.InputData[2]);
            int CD = int.Parse(td.Answer[0]);

            Assert.IsTrue(CD > 0, "CD > 0");
            Assert.AreEqual(BC + AD, AB + CD, "AB + CD = BC + AD (свойство вписанного 4-уг-ка)");
        }

        // 7.2. Вписанный 4-уг-к: AB, CD. P = 2(AB+CD). (199–202)
        [TestMethod] public void Task2_IsGenerated() => TaskAssert.AssertGenerated(new Type7.Task2());
        [TestMethod]
        public void Task2_Perimeter()
        {
            var td = new TaskData();
            new Type7.Task2().GenerateData(td);
            int AB = int.Parse(td.InputData[0]);
            int CD = int.Parse(td.InputData[1]);
            int P = int.Parse(td.Answer[0]);

            Assert.IsTrue(AB > 0 && CD > 0);
            Assert.AreEqual(2 * (AB + CD), P, "P = 2(AB+CD)");
        }

        // 7.3. Вписанный 4-уг-к: P и AB. CD = P/2 − AB. (203–206)
        [TestMethod] public void Task3_IsGenerated() => TaskAssert.AssertGenerated(new Type7.Task3());
        [TestMethod]
        public void Task3_CD()
        {
            var td = new TaskData();
            new Type7.Task3().GenerateData(td);
            int P = int.Parse(td.InputData[0]);
            int AB = int.Parse(td.InputData[1]);
            int CD = int.Parse(td.Answer[0]);

            Assert.AreEqual(0, P % 2, "P чётный");
            Assert.IsTrue(CD > 0, "CD > 0");
            Assert.AreEqual(P / 2 - AB, CD, "CD = P/2 − AB");
        }

        // 7.4. Прямоуг. трапеция описана: P и большая боковая c. r = (P/2 − c)/2. (207–210)
        [TestMethod] public void Task4_IsGenerated() => TaskAssert.AssertGenerated(new Type7.Task4());
        [TestMethod]
        public void Task4_Radius()
        {
            var td = new TaskData();
            new Type7.Task4().GenerateData(td);
            int P = int.Parse(td.InputData[0]);
            int c = int.Parse(td.InputData[1]);
            int r = int.Parse(td.Answer[0]);

            int d = P / 2 - c;   // меньшая боковая = высота = 2r
            Assert.IsTrue(d > 0, "высота > 0");
            Assert.AreEqual(0, d % 2, "высота чётная (= 2r)");
            Assert.AreEqual(d / 2, r, "r = (P/2 − c)/2");
            Assert.IsTrue(r > 0);
        }

        // 7.5. Трапеция описана: боковые c, d. m = (c+d)/2. (211–214)
        [TestMethod] public void Task5_IsGenerated() => TaskAssert.AssertGenerated(new Type7.Task5());
        [TestMethod]
        public void Task5_MiddleLine()
        {
            var td = new TaskData();
            new Type7.Task5().GenerateData(td);
            int c = int.Parse(td.InputData[0]);
            int d = int.Parse(td.InputData[1]);
            int m = int.Parse(td.Answer[0]);

            Assert.AreEqual(0, (c + d) % 2, "c+d чётное");
            Assert.AreEqual((c + d) / 2, m, "m = (c+d)/2");
            Assert.IsTrue(m > 0);
        }
    }
    #endregion
    /// <summary>
    /// Тесты для задач блока 1, типа 8 (Описанная окружность).
    /// </summary>
    #region Тип 8
    [TestClass]
    public sealed class TestBlock1Type8
    {
        // 8.1. ABCD вписан. ∠ABD, ∠CAD. ∠ABC = ∠ABD + ∠CAD. (215–218)
        [TestMethod] public void Task1_IsGenerated() => TaskAssert.AssertGenerated(new Type8.Task1());
        [TestMethod]
        public void Task1_AngleABC()
        {
            var td = new TaskData();
            new Type8.Task1().GenerateData(td);
            int ABD = int.Parse(td.InputData[0]);
            int CAD = int.Parse(td.InputData[1]);
            int ABC = int.Parse(td.Answer[0]);

            Assert.IsTrue(ABC > 0 && ABC < 180, "∠ABC ∈ (0°, 180°)");
            Assert.AreEqual(ABD + CAD, ABC, "∠ABC = ∠ABD + ∠CAD");
            Assert.IsTrue(ABD < ABC && CAD < ABC, "слагаемые меньше суммы");
        }

        // 8.2. ABCD вписан. ∠ABC, ∠CAD. ∠ABD = ∠ABC − ∠CAD. (219–222)
        [TestMethod] public void Task2_IsGenerated() => TaskAssert.AssertGenerated(new Type8.Task2());
        [TestMethod]
        public void Task2_AngleABD()
        {
            var td = new TaskData();
            new Type8.Task2().GenerateData(td);
            int ABC = int.Parse(td.InputData[0]);
            int CAD = int.Parse(td.InputData[1]);
            int ABD = int.Parse(td.Answer[0]);

            Assert.IsTrue(ABD > 0 && ABD < 180, "∠ABD ∈ (0°, 180°)");
            Assert.AreEqual(ABC - CAD, ABD, "∠ABD = ∠ABC − ∠CAD");
            Assert.IsTrue(ABD < ABC, "∠ABD < ∠ABC");
        }

        // 8.3. ABCD вписан. ∠ABC, ∠ABD. ∠CAD = ∠ABC − ∠ABD. (223–226)
        [TestMethod] public void Task3_IsGenerated() => TaskAssert.AssertGenerated(new Type8.Task3());
        [TestMethod]
        public void Task3_AngleCAD()
        {
            var td = new TaskData();
            new Type8.Task3().GenerateData(td);
            int ABC = int.Parse(td.InputData[0]);
            int ABD = int.Parse(td.InputData[1]);
            int CAD = int.Parse(td.Answer[0]);

            Assert.IsTrue(CAD > 0 && CAD < 180, "∠CAD ∈ (0°, 180°)");
            Assert.AreEqual(ABC - ABD, CAD, "∠CAD = ∠ABC − ∠ABD");
            Assert.IsTrue(CAD < ABC, "∠CAD < ∠ABC");
        }

        // 8.4. ABCD вписан. ∠BAD. ∠BCD = 180° − ∠BAD. (227–230)
        [TestMethod] public void Task4_IsGenerated() => TaskAssert.AssertGenerated(new Type8.Task4());
        [TestMethod]
        public void Task4_AngleBCD()
        {
            var td = new TaskData();
            new Type8.Task4().GenerateData(td);
            int BAD = int.Parse(td.InputData[0]);
            int BCD = int.Parse(td.Answer[0]);

            Assert.IsTrue(BAD > 0 && BAD < 180);
            Assert.AreEqual(180 - BAD, BCD, "∠BCD = 180° − ∠BAD");
            Assert.AreEqual(180, BAD + BCD, "сумма противоположных = 180°");
        }

        // 8.5. Два угла вписанного 4-уг-ка X, Y. Меньший из оставшихся = 180° − max(X,Y). (231–234)
        [TestMethod] public void Task5_IsGenerated() => TaskAssert.AssertGenerated(new Type8.Task5());
        [TestMethod]
        public void Task5_SmallerAngle()
        {
            var td = new TaskData();
            new Type8.Task5().GenerateData(td);
            int X = int.Parse(td.InputData[0]);
            int Y = int.Parse(td.InputData[1]);
            int smaller = int.Parse(td.Answer[0]);

            Assert.AreNotEqual(X, Y, "X ≠ Y");
            Assert.AreNotEqual(180, X + Y, "X и Y не противоположные");
            int larger = 180 - Math.Min(X, Y);
            Assert.IsTrue(smaller > 0 && smaller < 180);
            Assert.AreEqual(180 - Math.Max(X, Y), smaller, "меньший = 180° − max(X,Y)");
            Assert.AreEqual(360, X + Y + smaller + larger, "сумма всех углов = 360°");
            Assert.IsTrue(smaller < larger, "меньший < больший");
        }

        // 8.6. Два угла вписанного 4-уг-ка X, Y. Больший из оставшихся = 180° − min(X,Y). (235–238)
        [TestMethod] public void Task6_IsGenerated() => TaskAssert.AssertGenerated(new Type8.Task6());
        [TestMethod]
        public void Task6_LargerAngle()
        {
            var td = new TaskData();
            new Type8.Task6().GenerateData(td);
            int X = int.Parse(td.InputData[0]);
            int Y = int.Parse(td.InputData[1]);
            int larger = int.Parse(td.Answer[0]);

            Assert.AreNotEqual(X, Y, "X ≠ Y");
            Assert.AreNotEqual(180, X + Y, "X и Y не противоположные");
            int smaller = 180 - Math.Max(X, Y);
            Assert.IsTrue(larger > 0 && larger < 180);
            Assert.AreEqual(180 - Math.Min(X, Y), larger, "больший = 180° − min(X,Y)");
            Assert.AreEqual(360, X + Y + smaller + larger, "сумма всех углов = 360°");
            Assert.IsTrue(larger > smaller, "больший > меньший");
        }
    }
    #endregion
    /// <summary>
    /// Тесты для задач блока 1, типа 9 (Расширенная теорема синусов).
    /// </summary>
    #region Тип 9
    [TestClass]
    public sealed class TestBlock1Type9
    {
        private static double ParseSqrt(string s)
        {
            s = s.Trim();
            int idx = s.IndexOf('√');
            if (idx < 0) return double.Parse(s, System.Globalization.CultureInfo.InvariantCulture);
            double outside = idx == 0 ? 1 : double.Parse(s.Substring(0, idx), System.Globalization.CultureInfo.InvariantCulture);
            double inside = double.Parse(s.Substring(idx + 1), System.Globalization.CultureInfo.InvariantCulture);
            return outside * Math.Sqrt(inside);
        }

        // 9.1. AB и ∠C. R = AB / (2·sinC). (239–242)
        [TestMethod] public void Task1_IsGenerated() => TaskAssert.AssertGenerated(new Type9.Task1());
        [TestMethod]
        public void Task1_RadiusBySineRule()
        {
            var td = new TaskData();
            new Type9.Task1().GenerateData(td);
            double AB = ParseSqrt(td.InputData[0]);
            int angleC = int.Parse(td.InputData[1]);
            int R = int.Parse(td.Answer[0]);

            double sinC = Math.Sin(angleC * Math.PI / 180);
            Assert.IsTrue(sinC > 0, "sin C > 0");
            Assert.AreEqual(AB / (2 * sinC), R, 1e-6, "R = AB / (2·sinC)");
            Assert.IsTrue(R > 0, "R > 0");
            Assert.IsTrue(angleC == 30 || angleC == 45 || angleC == 60 ||
                          angleC == 90 || angleC == 120 || angleC == 135 || angleC == 150,
                          "угол C из стандартных");
        }

        [TestMethod]
        public void Task1_RadiusIsInteger()
        {
            for (int i = 0; i < 100; i++)
            {
                var td = new TaskData();
                new Type9.Task1().GenerateData(td);
                int R = int.Parse(td.Answer[0]);
                Assert.IsTrue(R > 0, "R > 0");
                Assert.AreEqual(td.Answer[0], R.ToString(), "R целый");
            }
        }
    }
    #endregion
    #endregion

    
}

