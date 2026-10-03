using Core;
using Generator;
using Generator.Tasks.Block1;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TestProjectForTests;
namespace TestProjectForTests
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
    /// <summary>
    /// Тесты для задач блока 1, типа 1 (Углы в треугольниках).
    /// </summary>
    [TestClass]
    public sealed class TestBlock1Type1
    {
        //1.1. В р/б тр-ке дан угол при основании. Найти угол при вершине. (1-4)
        [TestMethod] public void Task1_IsGenerated() => TaskAssert.AssertGenerated(new Type1.Task1());
        [TestMethod] 
        public void Task1_SumOfAngles_180()
        {
            var td = new TaskData();
            var task = new Type1.Task1();
            task.GenerateData(td);
            int angleA = int.Parse(td.InputData[0]);
            int angleC = int.Parse(td.Answer[0]);
            Assert.IsTrue(angleA < 90, "Угол при основании должен быть < 90°");
            Assert.AreEqual(180, 2 * angleA + angleC, "Сумма углов = 180°");
        }
        //1.2. В р/б тр-ке дан угол при вершине. Найти угол при основании. (5-8)
        [TestMethod] public void Task2_IsGenerated() => TaskAssert.AssertGenerated(new Type1.Task2());
        [TestMethod] 
        public void Task2_SumOfAngles_180()
        {
            var td = new TaskData();
            var task = new Type1.Task2();
            task.GenerateData(td);
            int angleC = int.Parse(td.InputData[0]);
            int angleA = int.Parse(td.Answer[0]);
            Assert.IsTrue(angleA < 90, "Угол при основании должен быть < 90°");
            Assert.AreEqual(180, 2 * angleA + angleC, "Сумма углов = 180°");
        }
        //1.3. В р/б тр-ке дан внешний угол при основании. Найти угол при вершине. (9-12)
        [TestMethod] public void Task3_IsGenerated() => TaskAssert.AssertGenerated(new Type1.Task3());
        [TestMethod] 
        public void Task3_SumOfAngles_180()
        {
            var td = new TaskData();
            var task = new Type1.Task3();
            task.GenerateData(td);
            int angleD = int.Parse(td.InputData[0]);
            int angleC = int.Parse(td.Answer[0]);
            Assert.AreEqual(2 * angleD - 180, angleC, "∠C = 2·внешний − 180°");
        }
        //1.4. В р/б тр-ке дан угол при вершине. Найти внешний угол при основании. (13-16)
        [TestMethod] public void Task4_IsGenerated() => TaskAssert.AssertGenerated(new Type1.Task4());
        [TestMethod] 
        public void Task4_SumOfAngles_180()
        {
            var td = new TaskData();
            var task = new Type1.Task4();
            task.GenerateData(td);
            int angleC = int.Parse(td.InputData[0]);
            int angleD = int.Parse(td.Answer[0]);
            Assert.AreEqual(2 * angleD - 180, angleC, "∠C = 2·внешний − 180°");
        }
        //1.5. В пр/уг тр-ке дан угол.Найти второй угол между медианой и катетом. (17-20)
        [TestMethod] public void Task5_IsGenerated() => TaskAssert.AssertGenerated(new Type1.Task5());
        [TestMethod] 
        public void Task5_CorrectAngles()
        {
            var td = new TaskData();
            var task = new Type1.Task5();
            task.GenerateData(td);
            int angleB = int.Parse(td.InputData[0]);
            int angleACD = int.Parse(td.Answer[0]);
            Assert.AreEqual(90 - angleB, angleACD, "∠ACD = 90° − ∠B");
        }
        //1.6. В пр/уг тр-ке дан угол. Найти угол между бис-сой и медианой из прямого угла. (21-24) 
        [TestMethod] public void Task6_IsGenerated() => TaskAssert.AssertGenerated(new Type1.Task6());
        [TestMethod] 
        public void Task6_ThirdAngle()
        {
            var td = new TaskData();
            var task = new Type1.Task6();
            task.GenerateData(td);
            int angleB = int.Parse(td.InputData[0]); //B==BCM
            int angleDCM = int.Parse(td.Answer[0]); //A==ACM==ACD+DCM==BCM+DCM+DCM
            Assert.AreEqual(90-angleB,angleB+angleDCM+angleDCM, "90-B = A = B+DCM+DCM");
        }
        //1.7. В пр/уг тр-ке дан угол между бис-сой и медианой из прямого угла. Найти меньший угол тр-ка. (25-28) 
        [TestMethod] public void Task7_IsGenerated() => TaskAssert.AssertGenerated(new Type1.Task7());
        [TestMethod] 
        public void Task7_CorrectAngles()
        {
            var td = new TaskData();
            var task = new Type1.Task7();
            task.GenerateData(td);
            int angleDCM = int.Parse(td.InputData[0]);
            int angleB = int.Parse(td.Answer[0]);
            Assert.AreEqual(45 - angleDCM, angleB, "∠B = 45° − ∠DCM");
            Assert.IsTrue(angleB < 45, "Ответ - это меньший из двух углов");

        }
        //1.8. В пр/уг тр-ке дан угол. Найти угол между бис-сой и высотой из прямого угла. (29-32)
        [TestMethod] public void Task8_IsGenerated() => TaskAssert.AssertGenerated(new Type1.Task8());
        [TestMethod]
        public void Task8_AngleDCH()
        {
            var td = new TaskData();
            var task = new Type1.Task8();
            task.GenerateData(td);
            int angleB = int.Parse(td.InputData[0]);
            int angleDCH = int.Parse(td.Answer[0]);
            Assert.AreEqual(45 - angleB, angleDCH, "∠DCH = 45° − ∠B");
        }

        //1.9. В пр/уг тр-ке дан угол между бис-сой и высотой из прямого угла. Найти меньший угол тр-ка. (33-36)
        [TestMethod] public void Task9_IsGenerated() => TaskAssert.AssertGenerated(new Type1.Task9());
        [TestMethod]
        public void Task9_SmallerAngle()
        {
            var td = new TaskData();
            var task = new Type1.Task9();
            task.GenerateData(td);
            int angleDCH = int.Parse(td.InputData[0]);
            int angleB = int.Parse(td.Answer[0]);
            Assert.IsTrue(angleB < 45, "Ответ — меньший из двух углов");
            Assert.AreEqual(45 - angleDCH, angleB, "∠B = 45° − ∠DCH");
        }

        //1.10. В пр/уг тр-ке даны все(один) углы. Найти угол между высотой и медианой из прямого угла. (37-40)(41-44)
        [TestMethod] public void Task10_IsGenerated() => TaskAssert.AssertGenerated(new Type1.Task10());
        [TestMethod]
        public void Task10_AngleHCM()
        {
            var td = new TaskData();
            var task = new Type1.Task10();
            task.GenerateData(td);
            int angleB = int.Parse(td.InputData[0]);
            int angleHCM = int.Parse(td.Answer[0]);
            Assert.AreEqual(90 - 2 * angleB, angleHCM, "∠HCM = |90° − 2·∠B|");
        }

        //1.11. В тр-ке ABC дан угол C и угол BAD (AD - бис-са). Найти угол ADB. (45-48)
        [TestMethod] public void Task11_IsGenerated() => TaskAssert.AssertGenerated(new Type1.Task11());
        [TestMethod]
        public void Task11_AngleADB()
        {
            var td = new TaskData();
            var task = new Type1.Task11();
            task.GenerateData(td);
            int angleC = int.Parse(td.InputData[0]);
            int angleBAD = int.Parse(td.InputData[1]);
            int angleADB = int.Parse(td.Answer[0]);
            Assert.AreEqual(angleBAD + angleC, angleADB, "∠ADB = ∠BAD + ∠C");
        }

        //1.12. В тр-ке ABC дан угол C и угол CAD (AD - бис-са). Найти угол B. (49-52)
        [TestMethod] public void Task12_IsGenerated() => TaskAssert.AssertGenerated(new Type1.Task12());
        [TestMethod]
        public void Task12_AngleB()
        {
            var td = new TaskData();
            var task = new Type1.Task12();
            task.GenerateData(td);
            int angleC = int.Parse(td.InputData[0]);
            int angleCAD = int.Parse(td.InputData[1]);
            int angleB = int.Parse(td.Answer[0]);
            Assert.AreEqual(180 - 2 * angleCAD - angleC, angleB, "∠B = 180° − 2·∠CAD − ∠C");
        }
    }

    /// <summary>
    /// Тесты для задач блока 1, типа 2 (Углы в четырёхугольниках).
    /// </summary>
    [TestClass]
    public sealed class TestBlock1Type2
    {
        //2.1. В тр-ке дан угол A. Найти угол DOE между высотами из B и C. (53-56)
        [TestMethod] public void Task1_IsGenerated() => TaskAssert.AssertGenerated(new Type2.Task1());
        [TestMethod]
        public void Task1_AngleDOE()
        {
            var td = new TaskData();
            var task = new Type2.Task1();
            task.GenerateData(td);
            int angleA = int.Parse(td.InputData[0]);
            int angleDOE = int.Parse(td.Answer[0]);
            Assert.AreEqual(180 - angleA, angleDOE, "∠DOE = 180° − ∠A");
        }

        //2.2. В тр-ке дан угол C. Найти угол AOB между биссектрисами из A и B. (57-60)
        [TestMethod] public void Task2_IsGenerated() => TaskAssert.AssertGenerated(new Type2.Task2());
        [TestMethod]
        public void Task2_AngleAOB()
        {
            var td = new TaskData();
            var task = new Type2.Task2();
            task.GenerateData(td);
            int angleC = int.Parse(td.InputData[0]);
            int angleAOB = int.Parse(td.Answer[0]);
            Assert.AreEqual(90 + angleC / 2, angleAOB, "∠AOB = 90° + ∠C/2");
        }

        //2.3. В парал-ме один угол больше другого на X°. Найти меньший угол. (61-62)
        [TestMethod] public void Task3_IsGenerated() => TaskAssert.AssertGenerated(new Type2.Task3());
        [TestMethod]
        public void Task3_SmallerAngle()
        {
            var td = new TaskData();
            var task = new Type2.Task3();
            task.GenerateData(td);
            int diff = int.Parse(td.InputData[0]);
            int smaller = int.Parse(td.Answer[0]);
            Assert.AreEqual((180 - diff) / 2, smaller, "Меньший угол = (180° − X)/2");
            Assert.IsTrue(smaller < 90, "Меньший угол должен быть < 90°");
        }

        //2.4. В парал-ме один угол больше другого на X°. Найти больший угол. (63-64)
        [TestMethod] public void Task4_IsGenerated() => TaskAssert.AssertGenerated(new Type2.Task4());
        [TestMethod]
        public void Task4_LargerAngle()
        {
            var td = new TaskData();
            var task = new Type2.Task4();
            task.GenerateData(td);
            int diff = int.Parse(td.InputData[0]);
            int larger = int.Parse(td.Answer[0]);
            Assert.AreEqual((180 + diff) / 2, larger, "Больший угол = (180° + X)/2");
            Assert.IsTrue(larger > 90, "Больший угол должен быть > 90°");
        }

        //2.5. В ромбе дан угол A. Найти угол BDC между диагональю и стороной. (65-68)
        [TestMethod] public void Task5_IsGenerated() => TaskAssert.AssertGenerated(new Type2.Task5());
        [TestMethod]
        public void Task5_AngleBDC()
        {
            var td = new TaskData();
            var task = new Type2.Task5();
            task.GenerateData(td);
            int angleA = int.Parse(td.InputData[0]);
            int angleBDC = int.Parse(td.Answer[0]);
            Assert.AreEqual((180 - angleA) / 2, angleBDC, "∠BDC = (180° − ∠A)/2");
        }
    }
    /// <summary>
    /// Тесты для задач блока 1, типа 3 (Площадь и теорема Пифагора).
    /// </summary>
    [TestClass]
    public sealed class TestBlock1Type3
    {
        //3.1. В парал-ме даны стороны и высота к меньшей стороне. Найти высоту к большей стороне. (69-72)
        [TestMethod] public void Task1_IsGenerated() => TaskAssert.AssertGenerated(new Type3.Task1());
        [TestMethod]
        public void Task1_HeightToLargerSide()
        {
            var td = new TaskData();
            var task = new Type3.Task1();
            task.GenerateData(td);
            int a = int.Parse(td.InputData[0]);
            int h_a = int.Parse(td.InputData[1]);
            int b = int.Parse(td.InputData[2]);
            int h_b = int.Parse(td.Answer[0]);
            Assert.AreEqual(a * h_a, b * h_b, "Площадь параллелограмма должна совпадать: a·h_a = b·h_b");
        }

        //3.2. В парал-ме дана площадь. F — середина CD. Найти площадь тр-ка AFD. (73, 75, 77, 79)
        [TestMethod] public void Task2_IsGenerated() => TaskAssert.AssertGenerated(new Type3.Task2());
        [TestMethod]
        public void Task2_TriangleArea()
        {
            var td = new TaskData();
            var task = new Type3.Task2();
            task.GenerateData(td);
            int area = int.Parse(td.InputData[0]);
            int triangleArea = int.Parse(td.Answer[0]);
            Assert.AreEqual(area / 4, triangleArea, "Площадь треугольника AFD = S/4");
        }

        //3.3. В парал-ме дана площадь. F — середина CD. Найти площадь трапеции ABCF. (74, 76, 78, 80)
        [TestMethod] public void Task3_IsGenerated() => TaskAssert.AssertGenerated(new Type3.Task3());
        [TestMethod]
        public void Task3_TrapezoidArea()
        {
            var td = new TaskData();
            var task = new Type3.Task3();
            task.GenerateData(td);
            int area = int.Parse(td.InputData[0]);
            int trapezoidArea = int.Parse(td.Answer[0]);
            Assert.AreEqual(3 * area / 4, trapezoidArea, "Площадь трапеции ABCF = 3S/4");
        }

        //3.4. В тр-ке даны 2 стороны и высота на большую. Найти высоту на меньшую. (81-84)
        [TestMethod] public void Task4_IsGenerated() => TaskAssert.AssertGenerated(new Type3.Task4());
        [TestMethod]
        public void Task4_HeightToSmallerSide()
        {
            var td = new TaskData();
            var task = new Type3.Task4();
            task.GenerateData(td);
            int a = int.Parse(td.InputData[0]);
            int h_a = int.Parse(td.InputData[1]);
            int b = int.Parse(td.InputData[2]);
            int h_b = int.Parse(td.Answer[0]);
            Assert.AreEqual(a * h_a, b * h_b, "Площадь треугольника должна совпадать: a·h_a = b·h_b");
        }

        //3.5. В р/б тр-ке угол при вершине 30° и боковая сторона. Найти площадь. (85-88)
        [TestMethod] public void Task5_IsGenerated() => TaskAssert.AssertGenerated(new Type3.Task5());
        [TestMethod]
        public void Task5_AreaFormula()
        {
            var td = new TaskData();
            var task = new Type3.Task5();
            task.GenerateData(td);
            int side = int.Parse(td.InputData[0]);
            int area = int.Parse(td.Answer[0]);
            Assert.AreEqual(side * side / 4, area, "Площадь = side²/4 (sin 30° = 1/2)");
        }

        //3.6. В р/стор-м тр-ке высота равна k√3. Найти сторону. (89-92)
        [TestMethod] public void Task6_IsGenerated() => TaskAssert.AssertGenerated(new Type3.Task6());
        [TestMethod]
        public void Task6_SideFromHeight()
        {
            var td = new TaskData();
            var task = new Type3.Task6();
            task.GenerateData(td);
            int k = int.Parse(td.InputData[0]);
            int side = int.Parse(td.Answer[0]);
            Assert.AreEqual(2 * k, side, "Сторона = 2k, где h = k√3");
        }
    }
    /// <summary>
    /// Тесты для задач блока 1, типа 4 (Подобные треугольники).
    /// </summary>
    [TestClass]
    public sealed class TestBlock1Type4
    {
        //4.1. Дана S тр-ка ABC. DE — ср. линия || AB. Найти S тр-ка CDE. (93-96)
        [TestMethod] public void Task1_IsGenerated() => TaskAssert.AssertGenerated(new Type4.Task1());
        [TestMethod]
        public void Task1_TriangleArea()
        {
            var td = new TaskData();
            var task = new Type4.Task1();
            task.GenerateData(td);
            int areaABC = int.Parse(td.InputData[0]);
            int areaCDE = int.Parse(td.Answer[0]);
            Assert.AreEqual(areaABC / 4, areaCDE, "S_CDE = S_ABC / 4");
        }

        //4.2. Дана S тр-ка ABC. DE — ср. линия || AB. Найти S трапеции ABDE. (97-100)
        [TestMethod] public void Task2_IsGenerated() => TaskAssert.AssertGenerated(new Type4.Task2());
        [TestMethod]
        public void Task2_TrapezoidArea()
        {
            var td = new TaskData();
            var task = new Type4.Task2();
            task.GenerateData(td);
            int areaABC = int.Parse(td.InputData[0]);
            int areaABDE = int.Parse(td.Answer[0]);
            Assert.AreEqual(3 * areaABC / 4, areaABDE, "S_ABDE = 3·S_ABC / 4");
        }

        //4.3. Дана S тр-ка CDE. DE — ср. линия || AB. Найти S тр-ка ABC. (101-104)
        [TestMethod] public void Task3_IsGenerated() => TaskAssert.AssertGenerated(new Type4.Task3());
        [TestMethod]
        public void Task3_TriangleArea()
        {
            var td = new TaskData();
            var task = new Type4.Task3();
            task.GenerateData(td);
            int areaCDE = int.Parse(td.InputData[0]);
            int areaABC = int.Parse(td.Answer[0]);
            Assert.AreEqual(4 * areaCDE, areaABC, "S_ABC = 4 · S_CDE");
        }

        //4.4. Даны основания трапеции. Найти больший отрезок средней линии, отсекаемый диагональю. (105-108)
        [TestMethod] public void Task4_IsGenerated() => TaskAssert.AssertGenerated(new Type4.Task4());
        [TestMethod]
        public void Task4_LargerSegment()
        {
            var td = new TaskData();
            var task = new Type4.Task4();
            task.GenerateData(td);
            int base1 = int.Parse(td.InputData[0]);
            int base2 = int.Parse(td.InputData[1]);
            int largerSegment = int.Parse(td.Answer[0]);
            int expected = Math.Max(base1, base2) / 2;
            Assert.AreEqual(expected, largerSegment, "Больший отрезок = max(a, b) / 2");
        }
    }
    /// <summary>
    /// Тесты для задач блока 1, типа 5 (Тригонометрия и теорема Пифагора).
    /// </summary>
    [TestClass]
    public sealed class TestBlock1Type5
    {
        /// <summary>Точность сравнения для десятичных дробей.</summary>
        private const double Delta = 0.01;

        //5.1. В р/б тр-ке даны все стороны. Найти косинус угла при основании. (109-112)
        [TestMethod] public void Task1_IsGenerated() => TaskAssert.AssertGenerated(new Type5.Task1());
        [TestMethod]
        public void Task1_CosA()
        {
            var td = new TaskData();
            var task = new Type5.Task1();
            task.GenerateData(td);
            int side = int.Parse(td.InputData[0]);
            int baseAB = int.Parse(td.InputData[1]);
            double cosA = double.Parse(td.Answer[0]);
            double expected = (double)baseAB / (2 * side);
            Assert.AreEqual(expected, cosA, Delta, "cos(A) = AB / (2·AC)");
        }

        //5.2. В пр/уг тр-ке дан катет BC и cos(B). Найти гипотенузу AB. (113-116)
        [TestMethod] public void Task2_IsGenerated() => TaskAssert.AssertGenerated(new Type5.Task2());
        [TestMethod]
        public void Task2_Hypotenuse()
        {
            var td = new TaskData();
            var task = new Type5.Task2();
            task.GenerateData(td);
            int BC = int.Parse(td.InputData[0]);
            string[] cosParts = td.InputData[1].Split('/');
            int num = int.Parse(cosParts[0]);
            int den = int.Parse(cosParts[1]);
            double cosB = (double)num / den;
            int AB = int.Parse(td.Answer[0]);
            double expected = BC / cosB;
            Assert.AreEqual(expected, AB, Delta, "AB = BC / cos(B)");
        }

        //5.3. В пр/уг тр-ке даны гипотенуза и катет. Найти синус угла между ними. (117-120, 125-128)
        [TestMethod] public void Task3_IsGenerated() => TaskAssert.AssertGenerated(new Type5.Task3());
        [TestMethod]
        public void Task3_SinA()
        {
            var td = new TaskData();
            var task = new Type5.Task3();
            task.GenerateData(td);
            int AB = int.Parse(td.InputData[0]);
            int AC = int.Parse(td.InputData[1]);
            double sinA = double.Parse(td.Answer[0]);
            double BC = Math.Sqrt(AB * AB - AC * AC);
            double expected = BC / AB;
            Assert.AreEqual(expected, sinA, Delta, "sin(A) = BC / AB");
        }

        //5.4. В пр/уг тр-ке даны гипотенуза и катет. Найти косинус угла между ними. (121-124)
        [TestMethod] public void Task4_IsGenerated() => TaskAssert.AssertGenerated(new Type5.Task4());
        [TestMethod]
        public void Task4_CosA()
        {
            var td = new TaskData();
            var task = new Type5.Task4();
            task.GenerateData(td);
            int AB = int.Parse(td.InputData[0]);
            int BC = int.Parse(td.InputData[1]);
            double cosA = double.Parse(td.Answer[0]);
            double AC = Math.Sqrt(AB * AB - BC * BC);
            double expected = AC / AB;
            Assert.AreEqual(expected, cosA, Delta, "cos(A) = AC / AB");
        }

        //5.5. В пр/уг тр-ке дан sin(A). Найти sin(B). (129-130)
        [TestMethod] public void Task5_IsGenerated() => TaskAssert.AssertGenerated(new Type5.Task5());
        [TestMethod]
        public void Task5_SinB()
        {
            var td = new TaskData();
            var task = new Type5.Task5();
            task.GenerateData(td);
            double sinA = double.Parse(td.InputData[0]);
            double sinB = double.Parse(td.Answer[0]);
            double expected = Math.Sqrt(1 - sinA * sinA);
            Assert.AreEqual(expected, sinB, Delta, "sin(B) = sqrt(1 − sin²(A))");
        }

        //5.6. В пр/уг тр-ке дан катет AC и tg(A). Найти гипотенузу AB. (131-134)
        [TestMethod] public void Task6_IsGenerated() => TaskAssert.AssertGenerated(new Type5.Task6());
        [TestMethod]
        public void Task6_Hypotenuse()
        {
            var td = new TaskData();
            var task = new Type5.Task6();
            task.GenerateData(td);
            int AC = int.Parse(td.InputData[0]);
            string[] tgParts = td.InputData[1].Split('/');
            int num = int.Parse(tgParts[0]);
            int den = int.Parse(tgParts[1]);
            double tgA = (double)num / den;
            int AB = int.Parse(td.Answer[0]);
            double BC = AC * tgA;
            double expected = Math.Sqrt(AC * AC + BC * BC);
            Assert.AreEqual(expected, AB, Delta, "AB = sqrt(AC² + BC²)");
        }

        //5.7. В р/б тр-ке дана высота и cos(A). Найти боковую сторону. (135-140)
        [TestMethod] public void Task7_IsGenerated() => TaskAssert.AssertGenerated(new Type5.Task7());
        [TestMethod]
        public void Task7_Side()
        {
            var td = new TaskData();
            var task = new Type5.Task7();
            task.GenerateData(td);
            int CH = int.Parse(td.InputData[0]);
            double cosA = double.Parse(td.InputData[1]);
            int AC = int.Parse(td.Answer[0]);
            double sinA = Math.Sqrt(1 - cosA * cosA);
            double expected = CH / sinA;
            Assert.AreEqual(expected, AC, Delta, "AC = CH / sin(A)");
        }

        //5.8. В р/б тр-ке дано основание AB и высота AH. Найти синус BAC. (141-144)
        [TestMethod] public void Task8_IsGenerated() => TaskAssert.AssertGenerated(new Type5.Task8());
        [TestMethod]
        public void Task8_SinBAC()
        {
            var td = new TaskData();
            var task = new Type5.Task8();
            task.GenerateData(td);
            int AB = int.Parse(td.InputData[0]);
            int AH = int.Parse(td.InputData[1]);
            double sinBAC = double.Parse(td.Answer[0]);
            double expected = (double)AH / AB;
            Assert.AreEqual(expected, sinBAC, Delta, "sin(BAC) = AH / AB");
        }

        //5.9. В р/б тр-ке дано основание AB, высота AH и BH. Найти косинус BAC. (145-146)
        [TestMethod] public void Task9_IsGenerated() => TaskAssert.AssertGenerated(new Type5.Task9());
        [TestMethod]
        public void Task9_CosBAC()
        {
            var td = new TaskData();
            var task = new Type5.Task9();
            task.GenerateData(td);
            int AB = int.Parse(td.InputData[0]);
            int BH = int.Parse(td.InputData[1]);
            double cosBAC = double.Parse(td.Answer[0]);
            double expected = (double)BH / AB;
            Assert.AreEqual(expected, cosBAC, Delta, "cos(BAC) = BH / AB");
        }

        //5.10. В р/б тр-ке дано основание AB и высота AH. Найти синус ACB. (147-150)
        [TestMethod] public void Task10_IsGenerated() => TaskAssert.AssertGenerated(new Type5.Task10());
        [TestMethod]
        public void Task10_SinACB()
        {
            var td = new TaskData();
            var task = new Type5.Task10();
            task.GenerateData(td);
            int AB = int.Parse(td.InputData[0]);
            int AH = int.Parse(td.InputData[1]);
            double sinC = double.Parse(td.Answer[0]);
            double sinA = (double)AH / AB;
            double cosA = Math.Sqrt(1 - sinA * sinA);
            double expected = 2 * sinA * cosA;
            Assert.AreEqual(expected, sinC, Delta, "sin(C) = 2·sin(A)·cos(A)");
        }
    }
    /// <summary>
    /// Тесты для задач блока 1, типа 6 (Вписанные и центральные углы).
    /// </summary>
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
            var task = new Type6.Task5();
            task.GenerateData(td);
            int k = int.Parse(td.InputData[0]);
            int n = int.Parse(td.InputData[1]);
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

        //6.11. Дан ∠ACB и дуга AB. Найти ∠DAE. (191-194)
        [TestMethod] public void Task11_IsGenerated() => TaskAssert.AssertGenerated(new Type6.Task11());
        [TestMethod]
        public void Task11_AngleDAE()
        {
            var td = new TaskData();
            var task = new Type6.Task11();
            task.GenerateData(td);
            int ACB = int.Parse(td.InputData[0]);
            int DAE = int.Parse(td.Answer[0]);
            Assert.AreEqual(ACB, DAE, "∠DAE = ∠ACB");
        }
    }
    /// <summary>
    /// Тесты для задач блока 1, типа 7 (Вписанная окружность).
    /// </summary>
    [TestClass]
    public sealed class TestBlock1Type7
    {
        //7.1. В четырёхугольник вписана окружность. Даны три стороны. Найти четвёртую. (195-198)
        [TestMethod] public void Task1_IsGenerated() => TaskAssert.AssertGenerated(new Type7.Task1());
        [TestMethod]
        public void Task1_FourthSide()
        {
            var td = new TaskData();
            var task = new Type7.Task1();
            task.GenerateData(td);
            int s1 = int.Parse(td.InputData[0]);
            int s2 = int.Parse(td.InputData[1]);
            int s3 = int.Parse(td.InputData[2]);
            int s4 = int.Parse(td.Answer[0]);
            bool sumOk = (s1 + s4 == s2 + s3) || (s1 + s3 == s2 + s4) || (s1 + s2 == s3 + s4);
            Assert.IsTrue(sumOk, "Суммы противоположных сторон должны быть равны");
            Assert.IsTrue(s4 > 0, "Четвёртая сторона должна быть положительной");
        }

        //7.2. В четырёхугольник вписана окружность. Даны AB и CD. Найти периметр. (199-202)
        [TestMethod] public void Task2_IsGenerated() => TaskAssert.AssertGenerated(new Type7.Task2());
        [TestMethod]
        public void Task2_Perimeter()
        {
            var td = new TaskData();
            var task = new Type7.Task2();
            task.GenerateData(td);
            int AB = int.Parse(td.InputData[0]);
            int CD = int.Parse(td.InputData[1]);
            int P = int.Parse(td.Answer[0]);
            Assert.AreEqual(2 * (AB + CD), P, "P = 2·(AB + CD)");
        }

        //7.3. В четырёхугольник вписана окружность. Дан периметр и AB. Найти CD. (203-206)
        [TestMethod] public void Task3_IsGenerated() => TaskAssert.AssertGenerated(new Type7.Task3());
        [TestMethod]
        public void Task3_CD()
        {
            var td = new TaskData();
            var task = new Type7.Task3();
            task.GenerateData(td);
            int P = int.Parse(td.InputData[0]);
            int AB = int.Parse(td.InputData[1]);
            int CD = int.Parse(td.Answer[0]);
            Assert.AreEqual(P / 2 - AB, CD, "CD = P/2 − AB");
            Assert.AreEqual(0, P % 2, "Периметр должен быть чётным");
        }

        //7.4. Прямоугольная трапеция описана около окружности. Дан периметр и большая боковая. Найти радиус. (207-210)
        [TestMethod] public void Task4_IsGenerated() => TaskAssert.AssertGenerated(new Type7.Task4());
        [TestMethod]
        public void Task4_Radius()
        {
            var td = new TaskData();
            var task = new Type7.Task4();
            task.GenerateData(td);
            int P = int.Parse(td.InputData[0]);
            int c = int.Parse(td.InputData[1]);
            int r = int.Parse(td.Answer[0]);
            int d = P / 2 - c; // меньшая боковая = высота = 2r
            Assert.AreEqual(d / 2, r, "r = (P/2 − c)/2");
            Assert.IsTrue(r > 0, "Радиус должен быть положительным");
        }

        //7.5. Трапеция описана около окружности. Даны боковые стороны. Найти среднюю линию. (211-214)
        [TestMethod] public void Task5_IsGenerated() => TaskAssert.AssertGenerated(new Type7.Task5());
        [TestMethod]
        public void Task5_MiddleLine()
        {
            var td = new TaskData();
            var task = new Type7.Task5();
            task.GenerateData(td);
            int c = int.Parse(td.InputData[0]);
            int d = int.Parse(td.InputData[1]);
            int m = int.Parse(td.Answer[0]);
            Assert.AreEqual((c + d) / 2, m, "m = (c + d)/2");
        }
    }
    /// <summary>
    /// Тесты для задач блока 1, типа 8 (Описанная окружность).
    /// </summary>
    [TestClass]
    public sealed class TestBlock1Type8
    {
        //8.1. ABCD вписан в окружность. Даны ∠ABD и ∠CAD. Найти ∠ABC. (215-218)
        [TestMethod] public void Task1_IsGenerated() => TaskAssert.AssertGenerated(new Type8.Task1());
        [TestMethod]
        public void Task1_AngleABC()
        {
            var td = new TaskData();
            var task = new Type8.Task1();
            task.GenerateData(td);
            int ABD = int.Parse(td.InputData[0]);
            int CAD = int.Parse(td.InputData[1]);
            int ABC = int.Parse(td.Answer[0]);
            Assert.AreEqual(ABD + CAD, ABC, "∠ABC = ∠ABD + ∠CAD");
            Assert.IsTrue(ABC < 180, "∠ABC должен быть < 180°");
        }

        //8.2. ABCD вписан в окружность. Даны ∠ABC и ∠CAD. Найти ∠ABD. (219-222)
        [TestMethod] public void Task2_IsGenerated() => TaskAssert.AssertGenerated(new Type8.Task2());
        [TestMethod]
        public void Task2_AngleABD()
        {
            var td = new TaskData();
            var task = new Type8.Task2();
            task.GenerateData(td);
            int ABC = int.Parse(td.InputData[0]);
            int CAD = int.Parse(td.InputData[1]);
            int ABD = int.Parse(td.Answer[0]);
            Assert.AreEqual(ABC - CAD, ABD, "∠ABD = ∠ABC − ∠CAD");
            Assert.IsTrue(ABD > 0, "∠ABD должен быть > 0°");
        }

        //8.3. ABCD вписан в окружность. Даны ∠ABC и ∠ABD. Найти ∠CAD. (223-226)
        [TestMethod] public void Task3_IsGenerated() => TaskAssert.AssertGenerated(new Type8.Task3());
        [TestMethod]
        public void Task3_AngleCAD()
        {
            var td = new TaskData();
            var task = new Type8.Task3();
            task.GenerateData(td);
            int ABC = int.Parse(td.InputData[0]);
            int ABD = int.Parse(td.InputData[1]);
            int CAD = int.Parse(td.Answer[0]);
            Assert.AreEqual(ABC - ABD, CAD, "∠CAD = ∠ABC − ∠ABD");
            Assert.IsTrue(CAD > 0, "∠CAD должен быть > 0°");
        }

        //8.4. ABCD вписан в окружность. Дан ∠BAD. Найти ∠BCD. (227-230)
        [TestMethod] public void Task4_IsGenerated() => TaskAssert.AssertGenerated(new Type8.Task4());
        [TestMethod]
        public void Task4_AngleBCD()
        {
            var td = new TaskData();
            var task = new Type8.Task4();
            task.GenerateData(td);
            int BAD = int.Parse(td.InputData[0]);
            int BCD = int.Parse(td.Answer[0]);
            Assert.AreEqual(180 - BAD, BCD, "∠BCD = 180° − ∠BAD");
            Assert.AreEqual(180, BAD + BCD, "Сумма противоположных углов = 180°");
        }

        //8.5. Два угла вписанного четырёхугольника равны X° и Y°. Найти меньший из оставшихся. (231-234)
        [TestMethod] public void Task5_IsGenerated() => TaskAssert.AssertGenerated(new Type8.Task5());
        [TestMethod]
        public void Task5_SmallerAngle()
        {
            var td = new TaskData();
            var task = new Type8.Task5();
            task.GenerateData(td);
            int X = int.Parse(td.InputData[0]);
            int Y = int.Parse(td.InputData[1]);
            int smaller = int.Parse(td.Answer[0]);
            Assert.AreEqual(180 - Math.Max(X, Y), smaller, "Меньший = 180° − max(X, Y)");
            Assert.IsTrue(smaller > 0, "Меньший угол > 0°");
        }

        //8.6. Два угла вписанного четырёхугольника равны X° и Y°. Найти больший из оставшихся. (235-238)
        [TestMethod] public void Task6_IsGenerated() => TaskAssert.AssertGenerated(new Type8.Task6());
        [TestMethod]
        public void Task6_LargerAngle()
        {
            var td = new TaskData();
            var task = new Type8.Task6();
            task.GenerateData(td);
            int X = int.Parse(td.InputData[0]);
            int Y = int.Parse(td.InputData[1]);
            int larger = int.Parse(td.Answer[0]);
            Assert.AreEqual(180 - Math.Min(X, Y), larger, "Больший = 180° − min(X, Y)");
            Assert.IsTrue(larger > 0, "Больший угол > 0°");
        }
    }
    /// <summary>
    /// Тесты для задач блока 1, типа 9 (Расширенная теорема синусов).
    /// </summary>
    [TestClass]
    public sealed class TestBlock1Type9
    {
        //9.1. Дана сторона AB и противолежащий угол C. Найти радиус описанной окружности. (239-242)
        [TestMethod] public void Task1_IsGenerated() => TaskAssert.AssertGenerated(new Type9.Task1());
        [TestMethod]
        public void Task1_RadiusBySineRule()
        {
            var td = new TaskData();
            var task = new Type9.Task1();
            task.GenerateData(td);
            int k = int.Parse(td.InputData[0]);       // коэффициент при корне в стороне AB
            int angleC = int.Parse(td.InputData[1]);  // угол C (120 или 135)
            int R = int.Parse(td.Answer[0]);

            // Проверяем: R равен коэффициенту k
            Assert.AreEqual(k, R, "R = k, где AB = k√2 или k√3");

            double sinC = angleC == 120 ? Math.Sqrt(3) / 2 : Math.Sqrt(2) / 2;
            double AB = angleC == 120 ? k * Math.Sqrt(3) : k * Math.Sqrt(2);
            double expectedR = AB / (2 * sinC);
            Assert.AreEqual(expectedR, R, 0.01, "R = AB / (2·sin(C))");
        }

        [TestMethod]
        public void Task1_AngleIsValid()
        {
            // Проверяем, что угол C всегда 120° или 135°
            for (int i = 0; i < 100; i++)
            {
                var td = new TaskData();
                new Type9.Task1().GenerateData(td);
                int angleC = int.Parse(td.InputData[1]);
                Assert.IsTrue(angleC == 120 || angleC == 135,
                    $"Угол C должен быть 120° или 135°, но получен {angleC}°");
            }
        }

        [TestMethod]
        public void Task1_RadiusIsPositive()
        {
            // Проверяем, что радиус всегда положительный
            for (int i = 0; i < 100; i++)
            {
                var td = new TaskData();
                new Type9.Task1().GenerateData(td);
                int R = int.Parse(td.Answer[0]);
                Assert.IsTrue(R > 0, "Радиус должен быть положительным");
            }
        }
    }
}

