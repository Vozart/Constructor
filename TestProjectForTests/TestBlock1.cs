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
        
        [TestMethod] public void Task1_Generated() => TaskAssert.AssertGenerated(new Type1.Task1());
        [TestMethod] public void Task1_SumOfAngles()
        {
            var td = new TaskData();
            var task = new Type1.Task1();
            task.GenerateData(td);
            // Проверяем, что сумма углов равна 180
            int angleA = int.Parse(td.InputData[0]);
            //int angleB = int.Parse(td.InputData[1]);
            int angleC = int.Parse(td.Answer[0]);
            Assert.AreEqual(180, angleA + angleA + angleC, "Сумма углов треугольника должна быть равна 180°");

        }
        [TestMethod] public void Task2_Generated() => TaskAssert.AssertGenerated(new Type1.Task2());
        [TestMethod] public void Task3_Generated() => TaskAssert.AssertGenerated(new Type1.Task3());
        [TestMethod] public void Task4_Generated() => TaskAssert.AssertGenerated(new Type1.Task4());
        [TestMethod] public void Task5_Generated() => TaskAssert.AssertGenerated(new Type1.Task5());
        [TestMethod] public void Task6_Generated() => TaskAssert.AssertGenerated(new Type1.Task6());
        [TestMethod] public void Task7_Generated() => TaskAssert.AssertGenerated(new Type1.Task7());
        [TestMethod] public void Task8_Generated() => TaskAssert.AssertGenerated(new Type1.Task8());
        [TestMethod] public void Task9_Generated() => TaskAssert.AssertGenerated(new Type1.Task9());
        [TestMethod] public void Task10_Generated() => TaskAssert.AssertGenerated(new Type1.Task10());
        [TestMethod] public void Task11_Generated() => TaskAssert.AssertGenerated(new Type1.Task11());
        [TestMethod] public void Task12_Generated() => TaskAssert.AssertGenerated(new Type1.Task12());
    }

    /// <summary>
    /// Тесты для задач блока 1, типа 2 (Углы в четырёхугольниках).
    /// </summary>
    [TestClass]
    public sealed class TestBlock1Type2
    {
        [TestMethod] public void Task1_Generated() => TaskAssert.AssertGenerated(new Type2.Task1());
        [TestMethod] public void Task2_Generated() => TaskAssert.AssertGenerated(new Type2.Task2());
        [TestMethod] public void Task3_Generated() => TaskAssert.AssertGenerated(new Type2.Task3());
        [TestMethod] public void Task4_Generated() => TaskAssert.AssertGenerated(new Type2.Task4());
        [TestMethod] public void Task5_Generated() => TaskAssert.AssertGenerated(new Type2.Task5());

    }
    /// <summary>
    /// Тесты для задач блока 1, типа 3 (Площадь и теорема Пифагора).
    /// </summary>
    [TestClass]
    public sealed class TestBlock1Type3
    {
        [TestMethod] public void Task1_Generated() => TaskAssert.AssertGenerated(new Type3.Task1());
        [TestMethod] public void Task2_Generated() => TaskAssert.AssertGenerated(new Type3.Task2());
        [TestMethod] public void Task3_Generated() => TaskAssert.AssertGenerated(new Type3.Task3());
        [TestMethod] public void Task4_Generated() => TaskAssert.AssertGenerated(new Type3.Task4());
        [TestMethod] public void Task5_Generated() => TaskAssert.AssertGenerated(new Type3.Task5());
        [TestMethod] public void Task6_Generated() => TaskAssert.AssertGenerated(new Type3.Task6());
    }
    /// <summary>
    /// Тесты для задач блока 1, типа 4 (Подобные треугольники).
    /// </summary>
    [TestClass]
    public sealed class TestBlock1Type4
    {
        [TestMethod] public void Task1_Generated() => TaskAssert.AssertGenerated(new Type4.Task1());
        [TestMethod] public void Task2_Generated() => TaskAssert.AssertGenerated(new Type4.Task2());
        [TestMethod] public void Task3_Generated() => TaskAssert.AssertGenerated(new Type4.Task3());
        [TestMethod] public void Task4_Generated() => TaskAssert.AssertGenerated(new Type4.Task4());

    }
    /// <summary>
    /// Тесты для задач блока 1, типа 5 (Тригонометрия и теорема Пифагора). 
    /// </summary>
    [TestClass]
    public sealed class TestBlock1Type5
    {
        [TestMethod] public void Task1_Generated() => TaskAssert.AssertGenerated(new Type5.Task1());
        [TestMethod] public void Task2_Generated() => TaskAssert.AssertGenerated(new Type5.Task2());
        [TestMethod] public void Task3_Generated() => TaskAssert.AssertGenerated(new Type5.Task3());
        [TestMethod] public void Task4_Generated() => TaskAssert.AssertGenerated(new Type5.Task4());
        [TestMethod] public void Task5_Generated() => TaskAssert.AssertGenerated(new Type5.Task5());
        [TestMethod] public void Task6_Generated() => TaskAssert.AssertGenerated(new Type5.Task6());
        [TestMethod] public void Task7_Generated() => TaskAssert.AssertGenerated(new Type5.Task7());
        [TestMethod] public void Task8_Generated() => TaskAssert.AssertGenerated(new Type5.Task8());
        [TestMethod] public void Task9_Generated() => TaskAssert.AssertGenerated(new Type5.Task9());
        [TestMethod] public void Task10_Generated() => TaskAssert.AssertGenerated(new Type5.Task10());
    }
    /// <summary>
    /// Тесты для задач блока 1, типа 6 (Вписанные и центральные углы).
    /// </summary>
    [TestClass]
    public sealed class TestBlock1Type6
    {
        [TestMethod] public void Task1_Generated() => TaskAssert.AssertGenerated(new Type6.Task1());
        [TestMethod] public void Task2_Generated() => TaskAssert.AssertGenerated(new Type6.Task2());
        [TestMethod] public void Task3_Generated() => TaskAssert.AssertGenerated(new Type6.Task3());
        [TestMethod] public void Task4_Generated() => TaskAssert.AssertGenerated(new Type6.Task4());
        [TestMethod] public void Task5_Generated() => TaskAssert.AssertGenerated(new Type6.Task5());
        [TestMethod] public void Task6_Generated() => TaskAssert.AssertGenerated(new Type6.Task6());
        [TestMethod] public void Task7_Generated() => TaskAssert.AssertGenerated(new Type6.Task7());
        [TestMethod] public void Task8_Generated() => TaskAssert.AssertGenerated(new Type6.Task8());
        [TestMethod] public void Task9_Generated() => TaskAssert.AssertGenerated(new Type6.Task9());
        [TestMethod] public void Task10_Generated() => TaskAssert.AssertGenerated(new Type6.Task10());
        [TestMethod] public void Task11_Generated() => TaskAssert.AssertGenerated(new Type6.Task11());
    }
    /// <summary>
    /// Тесты для задач блока 1, типа 7 (Вписанная окружность).
    /// </summary>
    [TestClass]
    public sealed class TestBlock1Type7
    {
        [TestMethod] public void Task1_Generated() => TaskAssert.AssertGenerated(new Type7.Task1());
        [TestMethod] public void Task2_Generated() => TaskAssert.AssertGenerated(new Type7.Task2());
        [TestMethod] public void Task3_Generated() => TaskAssert.AssertGenerated(new Type7.Task3());
        [TestMethod] public void Task4_Generated() => TaskAssert.AssertGenerated(new Type7.Task4());
        [TestMethod] public void Task5_Generated() => TaskAssert.AssertGenerated(new Type7.Task5());
    }
    /// <summary>
    /// Тесты для задач блока 1, типа 8 (Описанная окружность).
    /// </summary>
    [TestClass]
    public sealed class TestBlock1Type8
    {
        [TestMethod] public void Task1_Generated() => TaskAssert.AssertGenerated(new Type8.Task1());
        [TestMethod] public void Task2_Generated() => TaskAssert.AssertGenerated(new Type8.Task2());
        [TestMethod] public void Task3_Generated() => TaskAssert.AssertGenerated(new Type8.Task3());
        [TestMethod] public void Task4_Generated() => TaskAssert.AssertGenerated(new Type8.Task4());
        [TestMethod] public void Task5_Generated() => TaskAssert.AssertGenerated(new Type8.Task5());
        [TestMethod] public void Task6_Generated() => TaskAssert.AssertGenerated(new Type8.Task6());
    }
    /// <summary>
    /// Тесты для задач блока 1, типа 9 (Расширенная теорема синусов).
    /// </summary>
    [TestClass]
    public sealed class TestBlock1Type9
    {
        [TestMethod] public void Task1_Generated() => TaskAssert.AssertGenerated(new Type9.Task1());
    }
}

