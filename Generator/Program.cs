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

        for (int v = 1; v <= 100; v++)
        {
            request.Variants.Add(new VariantRequest
            {
                VariantNumber = v,
                Tasks = new List<TaskRequest>
                {
                    new() { TaskId = "1.5.10", Count = 1 },                       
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
