//using Core;

//Console.WriteLine("Hello, World!");

//public class Programm
//{
//    public TaskData Generate(string id)
//    {
//        var td = new TaskData { ID = id };
//        // Генерация данных
//        return td;
//    }


//}
using Core;
using Generator;
using Core.Content;
namespace ConsoleApp;

internal static class Program
{
    private static void Main()
    {
        // 1. Формируем запрос: 3 варианта, в каждом — три задачи.
        var request = new GenerationRequest();

        for (int v = 1; v <= 3; v++)
        {
            request.Variants.Add(new VariantRequest
            {
                VariantNumber = v,
                Tasks = new List<TaskRequest>
                {
                    new() { TaskId = "1.2.1", Count = 1 },   // 1 блок, тип 2.1
                    new() { TaskId = "1.5.5", Count = 1 },   // 1 блок, тип 2.5
                    new() { TaskId = "1.3.1", Count = 1 },   // 3 блок, тип 2.1
                }
            });
        }

        // 2. Генерируем.
        List<GeneratedVariant> variants = VariantGenerator.Generate(request);

        // 3. Печатаем.
        foreach (var variant in variants)
        {
            Console.WriteLine($"=== Вариант {variant.VariantNumber} ===");
            Console.WriteLine();

            int n = 1;
            foreach (var task in variant.Tasks)
            {
                Console.WriteLine($"  Задача {n++} (ID {task.ID})");
                Console.WriteLine($"    Условие : {TaskInfo.GetInfo(task.ID).Last()}");
                Console.WriteLine($"    Вход    : {string.Join(", ", task.InputData)}");
                Console.WriteLine($"    Ответ   : {string.Join(", ", task.Answer)}");
                Console.WriteLine();
            }

            Console.WriteLine();
        }

        Console.WriteLine("Готово");
        Console.ReadKey();
    }
}
