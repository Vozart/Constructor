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
        var request = new GenerationRequest();

        Console.WriteLine("=== Генератор вариантов ===");
        Console.Write("1 или 3 блок: ");
        int i = int.Parse(Console.ReadLine());

        Console.Write("Введите количество вариантов: ");
        int variantCount = int.Parse(Console.ReadLine());
        switch (i)
        {
            case 1:
                for (int v = 1; v <= variantCount; v++)
                {
                    request.Variants.Add(new VariantRequest
                    {
                        VariantNumber = v,
                        Tasks = new List<TaskRequest>
                {

                    new() { TaskId = "1.1.1", Count = 1 },
                    new() { TaskId = "1.1.2", Count = 1 },
                    new() { TaskId = "1.1.3", Count = 1 },
                    new() { TaskId = "1.1.4", Count = 1 },
                    new() { TaskId = "1.1.5", Count = 1 },
                    new() { TaskId = "1.1.6", Count = 1 },
                    new() { TaskId = "1.1.7", Count = 1 },
                    new() { TaskId = "1.1.8", Count = 1 },
                    new() { TaskId = "1.1.9", Count = 1 },
                    new() { TaskId = "1.1.10", Count = 1 },
                    new() { TaskId = "1.1.11", Count = 1 },
                    new() { TaskId = "1.1.12", Count = 1 },

                    new() { TaskId = "1.2.1", Count = 1 },
                    new() { TaskId = "1.2.2", Count = 1 },
                    new() { TaskId = "1.2.3", Count = 1 },
                    new() { TaskId = "1.2.4", Count = 1 },
                    new() { TaskId = "1.2.5", Count = 1 },

                    new() { TaskId = "1.3.1", Count = 1 },
                    new() { TaskId = "1.3.2", Count = 1 },
                    new() { TaskId = "1.3.3", Count = 1 },
                    new() { TaskId = "1.3.4", Count = 1 },
                    new() { TaskId = "1.3.5", Count = 1 },
                    new() { TaskId = "1.3.6", Count = 1 },

                    new() { TaskId = "1.4.1", Count = 1 },
                    new() { TaskId = "1.4.2", Count = 1 },
                    new() { TaskId = "1.4.3", Count = 1 },
                    new() { TaskId = "1.4.4", Count = 1 },

                    new() { TaskId = "1.5.1", Count = 1 },
                    new() { TaskId = "1.5.2", Count = 1 },
                    new() { TaskId = "1.5.3", Count = 1 },
                    new() { TaskId = "1.5.4", Count = 1 },
                    new() { TaskId = "1.5.5", Count = 1 },
                    new() { TaskId = "1.5.6", Count = 1 },
                    new() { TaskId = "1.5.7", Count = 1 },
                    new() { TaskId = "1.5.8", Count = 1 },
                    new() { TaskId = "1.5.9", Count = 1 },
                    new() { TaskId = "1.5.10", Count = 1 },

                    new() { TaskId = "1.6.1", Count = 1 },
                    new() { TaskId = "1.6.2", Count = 1 },
                    new() { TaskId = "1.6.3", Count = 1 },
                    new() { TaskId = "1.6.4", Count = 1 },
                    new() { TaskId = "1.6.5", Count = 1 },
                    new() { TaskId = "1.6.6", Count = 1 },
                    new() { TaskId = "1.6.7", Count = 1 },
                    new() { TaskId = "1.6.8", Count = 1 },
                    new() { TaskId = "1.6.9", Count = 1 },
                    new() { TaskId = "1.6.10", Count = 1 },
                    new() { TaskId = "1.6.11", Count = 1 },

                    new() { TaskId = "1.7.1", Count = 1 },
                    new() { TaskId = "1.7.2", Count = 1 },
                    new() { TaskId = "1.7.3", Count = 1 },
                    new() { TaskId = "1.7.4", Count = 1 },
                    new() { TaskId = "1.7.5", Count = 1 },

                    new() { TaskId = "1.8.1", Count = 1 },
                    new() { TaskId = "1.8.2", Count = 1 },
                    new() { TaskId = "1.8.3", Count = 1 },
                    new() { TaskId = "1.8.4", Count = 1 },
                    new() { TaskId = "1.8.5", Count = 1 },
                    new() { TaskId = "1.8.6", Count = 1 },

                    new() { TaskId = "1.9.1", Count = 1 },
                }
                    });
                }

                break;
            case 3:
                for (int v = 1; v <= variantCount; v++)
                {
                    request.Variants.Add(new VariantRequest
                    {
                        VariantNumber = v,
                        Tasks = new List<TaskRequest>
                {

                    new() { TaskId = "3.1.1", Count = 1 },
                    new() { TaskId = "3.1.2", Count = 1 },
                    new() { TaskId = "3.1.3", Count = 1 },
                    new() { TaskId = "3.1.4", Count = 1 },
                    new() { TaskId = "3.1.5", Count = 1 },
                    new() { TaskId = "3.1.6", Count = 1 },
                    new() { TaskId = "3.1.7", Count = 1 },
                    new() { TaskId = "3.1.8", Count = 1 },
                    new() { TaskId = "3.1.9", Count = 1 },
                    new() { TaskId = "3.1.10", Count = 1 },
                    new() { TaskId = "3.1.11", Count = 1 },
                    new() { TaskId = "3.1.12", Count = 1 },

                    new() { TaskId = "3.2.1", Count = 1 },
                    new() { TaskId = "3.2.2", Count = 1 },
                    new() { TaskId = "3.2.3", Count = 1 },
                    new() { TaskId = "3.2.4", Count = 1 },
                    new() { TaskId = "3.2.5", Count = 1 },
                    new() { TaskId = "3.2.6", Count = 1 },
                    new() { TaskId = "3.2.7", Count = 1 },
                    new() { TaskId = "3.2.8", Count = 1 },
                    new() { TaskId = "3.2.9", Count = 1 },
                    new() { TaskId = "3.2.10", Count = 1 },

                    new() { TaskId = "3.3.1", Count = 1 },
                    new() { TaskId = "3.3.2", Count = 1 },
                    new() { TaskId = "3.3.3", Count = 1 },
                    new() { TaskId = "3.3.4", Count = 1 },
                    new() { TaskId = "3.3.5", Count = 1 },
                    new() { TaskId = "3.3.6", Count = 1 },
                    new() { TaskId = "3.3.7", Count = 1 },
                    new() { TaskId = "3.3.8", Count = 1 },
                    new() { TaskId = "3.3.9", Count = 1 },
                    new() { TaskId = "3.3.10", Count = 1 },
                    new() { TaskId = "3.3.11", Count = 1 },
                    new() { TaskId = "3.3.12", Count = 1 },

                    new() { TaskId = "3.4.1", Count = 1 },
                    new() { TaskId = "3.4.2", Count = 1 },
                    new() { TaskId = "3.4.3", Count = 1 },
                    new() { TaskId = "3.4.4", Count = 1 },
                    new() { TaskId = "3.4.5", Count = 1 },
                    new() { TaskId = "3.4.6", Count = 1 },
                    new() { TaskId = "3.4.7", Count = 1 },
                    new() { TaskId = "3.4.8", Count = 1 },
                    new() { TaskId = "3.4.9", Count = 1 },
                    new() { TaskId = "3.4.10", Count = 1 },
                    new() { TaskId = "3.4.11", Count = 1 },
                    new() { TaskId = "3.4.12", Count = 1 },

                    new() { TaskId = "3.5.1", Count = 1 },
                    new() { TaskId = "3.5.2", Count = 1 },
                    new() { TaskId = "3.5.3", Count = 1 },
                    new() { TaskId = "3.5.4", Count = 1 },
                    new() { TaskId = "3.5.5", Count = 1 },
                    new() { TaskId = "3.5.6", Count = 1 },
                    new() { TaskId = "3.5.7", Count = 1 },
                    new() { TaskId = "3.5.8", Count = 1 },

                    new() { TaskId = "3.6.1", Count = 1 },
                    new() { TaskId = "3.6.2", Count = 1 },
                    new() { TaskId = "3.6.3", Count = 1 },
                    new() { TaskId = "3.6.4", Count = 1 },

                    new() { TaskId = "3.7.1", Count = 1 },
                    new() { TaskId = "3.7.2", Count = 1 },
                    new() { TaskId = "3.7.3", Count = 1 },
                    new() { TaskId = "3.7.4", Count = 1 },
                    new() { TaskId = "3.7.5", Count = 1 },
                    new() { TaskId = "3.7.6", Count = 1 },
                    new() { TaskId = "3.7.7", Count = 1 },
                    new() { TaskId = "3.7.8", Count = 1 },

                    new() { TaskId = "3.8.1", Count = 1 },
                    new() { TaskId = "3.8.2", Count = 1 },
                    new() { TaskId = "3.8.3", Count = 1 },
                    new() { TaskId = "3.8.4", Count = 1 },
                    new() { TaskId = "3.8.5", Count = 1 },
                    new() { TaskId = "3.8.6", Count = 1 },
                    new() { TaskId = "3.8.7", Count = 1 },
                    new() { TaskId = "3.8.8", Count = 1 },
                    new() { TaskId = "3.8.9", Count = 1 },
                    new() { TaskId = "3.8.10", Count = 1 },
                    new() { TaskId = "3.8.11", Count = 1 },

                        }
                    });
                }
                break;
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
                Console.WriteLine($"    Условие : {TaskInfo.GetInfo(task.ID, task.InputData).Last()}");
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

public class INPUTYOURNAMEFORGENERATOR : ITasksGenerator
{
    public TaskData[] GenerateData((string, int)[] tcs)
    {
        var request = new GenerationRequest();

        List<TaskRequest> tasks = new List<TaskRequest>();

        foreach (var task in tcs)
            tasks.Add(new TaskRequest() { TaskId = task.Item1, Count = task.Item2});

        request.Variants.Add(new VariantRequest
        {
            VariantNumber = tcs.Length,
            Tasks = tasks
        });

        List<GeneratedVariant> variants = VariantGenerator.Generate(request);

        List<TaskData> tds = new();

        foreach (var variant in variants)
        {
            tds.AddRange(variant.Tasks);
        }

        return tds.ToArray();
    }
}