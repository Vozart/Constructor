using Core;

Console.WriteLine("Hello, World!");

public class Programm
{
    public TaskData Generate(string id)
    {
        var td = new TaskData { ID = id };
        // Генерация данных
        return td;
    }
}
