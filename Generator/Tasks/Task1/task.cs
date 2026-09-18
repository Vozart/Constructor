namespace Generator.Tasks.Task1;

public class Task1 : ITask
{
    private Task1() { }
    public static void GenerateData(in TaskData td)
    {
        Random rnd = new Random();
        int inputAngle = rnd.Next(10, 80);
        td.InputData = new[] { inputAngle.ToString() };
        int answerAngle = 180 - 2 * inputAngle;
        td.Answer = new[] { answerAngle.ToString() };
    }
}
public class Task2 : ITask
{
    private Task2() { }
    public static void GenerateData(in TaskData td)
    {
        Random rnd = new Random();
        int inputAngle = rnd.Next(10, 80) * 2;
        td.InputData = new[] { inputAngle.ToString() };
        int answerAngle = (180 - inputAngle) / 2;
        td.Answer = new[] { answerAngle.ToString() };
    }
}
public class Task3 : ITask
{
    private Task3() { }
    public static void GenerateData(in TaskData td)
    {
        Random rnd = new Random();
        int inputAngle = rnd.Next(100, 170);
        td.InputData = new[] { inputAngle.ToString() };
        int answerAngle = 2 * inputAngle - 180;
        td.Answer = new[] { answerAngle.ToString() };
    }
}
public class Task4 : ITask
{
    private Task4() { }
    public static void GenerateData(in TaskData td)
    {
        Random rnd = new Random();
        int inputAngle = rnd.Next(10, 80) * 2;
        td.InputData = new[] { inputAngle.ToString() };
        int answerAngle = 90 + inputAngle / 2;
        td.Answer = new[] { answerAngle.ToString() };
    }
}
public class Task5 : ITask
{
    private Task5() { }
    public static void GenerateData(in TaskData td)
    {
        Random rnd = new Random();
        int inputAngle = rnd.Next(5, 85);
        td.InputData = new[] { inputAngle.ToString() };
        int answerAngle = 90 - inputAngle;
        td.Answer = new[] { answerAngle.ToString() };
    }
}
public class Task6 : ITask
{
    private Task6() { }
    public static void GenerateData(in TaskData td)
    {
        Random rnd = new Random();
        int inputAngle = rnd.Next(5, 40);
        td.InputData = new[] { inputAngle.ToString() };
        int answerAngle = 45 - inputAngle;
        td.Answer = new[] { answerAngle.ToString() };
    }
}
public class Task7 : ITask
{
    private Task7() { }
    public static void GenerateData(in TaskData td)
    {
        Random rnd = new Random();
        int inputAngle = rnd.Next(5, 40);
        td.InputData = new[] { inputAngle.ToString() };
        int answerAngle = 45 - inputAngle;
        td.Answer = new[] { answerAngle.ToString() };
    }
}
public class Task8 : ITask
{
    private Task8() { }
    public static void GenerateData(in TaskData td)
    {
        Random rnd = new Random();
        int inputAngle = rnd.Next(5, 40);
        td.InputData = new[] { inputAngle.ToString() };
        int answerAngle = 45 - inputAngle;
        td.Answer = new[] { answerAngle.ToString() };
    }
}
public class Task9 : ITask
{
    private Task9() { }
    public static void GenerateData(in TaskData td)
    {
        Random rnd = new Random();
        int inputAngle = rnd.Next(5, 40);
        td.InputData = new[] { inputAngle.ToString() };
        int answerAngle = 45 - inputAngle;
        td.Answer = new[] { answerAngle.ToString() };
    }
}
public class Task10 : ITask
{
    private Task10() { }
    public static void GenerateData(in TaskData td)
    {
        Random rnd = new Random();
        int inputAngle = rnd.Next(5, 40);
        td.InputData = new[] { inputAngle.ToString() };
        int answerAngle = 90 - 2 * inputAngle;
        td.Answer = new[] { answerAngle.ToString() };
    }
}
public class Task11 : ITask
{
    private Task11() { }
    public static void GenerateData(in TaskData td)
    {
        Random rnd = new Random();
        int inputAngle1 = rnd.Next(10, 70); //BAD
        int inputAngle2 = rnd.Next(20, 160 - 2 * inputAngle1); //C
        td.InputData = new[] { inputAngle2.ToString(), inputAngle1.ToString() };
        int answerAngle = inputAngle1 + inputAngle2;
        td.Answer = new[] { answerAngle.ToString() };
    }
}
public class Task12 : ITask
{
    private Task12() { }
    public static void GenerateData(in TaskData td)
    {
        Random rnd = new Random();
        int inputAngle1 = rnd.Next(10, 70); //CAD
        int inputAngle2 = rnd.Next(20, 160 - 2 * inputAngle1); //C
        td.InputData = new[] { inputAngle2.ToString(), inputAngle1.ToString() };
        int answerAngle = 180 - 2 * inputAngle1 - inputAngle2;
        td.Answer = new[] { answerAngle.ToString() };
    }
}
