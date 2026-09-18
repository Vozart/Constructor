Console.WriteLine("Hello, World!");

public static class Generator
{
    public static TaskData Generate(string id)
    {
        var td = new TaskData { ID = id };
        // Генерация данных
        return td;
    }
}
