using Core;

namespace Generator.Tasks.Task1;

public class Task1 : ITask
{
    public void GenerateData(TaskData td)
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
    public void GenerateData(TaskData td)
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
    public void GenerateData(TaskData td)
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
    public void GenerateData(TaskData td)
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
    public void GenerateData(TaskData td)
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
    public void GenerateData(TaskData td)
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
    public void GenerateData(TaskData td)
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
    public void GenerateData(TaskData td)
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
    public void GenerateData(TaskData td)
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
    public void GenerateData(TaskData td)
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
    public void GenerateData(TaskData td)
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
    public void GenerateData(TaskData td)
    {
        Random rnd = new Random();
        int inputAngle1 = rnd.Next(10, 70); //CAD
        int inputAngle2 = rnd.Next(20, 160 - 2 * inputAngle1); //C
        td.InputData = new[] { inputAngle2.ToString(), inputAngle1.ToString() };
        int answerAngle = 180 - 2 * inputAngle1 - inputAngle2;
        td.Answer = new[] { answerAngle.ToString() };
    }
}
