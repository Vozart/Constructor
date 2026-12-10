using Core;
using Generator;
using Converter;
using Core.Content;
using Converter.Pdf;
using System.Diagnostics;

namespace AllZadachaTestator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            AllTaskPDFGenerator();
            MultipleVariantsPDFGenerator();
            MultipleVariantsPDFGenerator_только_без_подписей();
        }

        static void AllTaskPDFGenerator()
        {
            // 1. Создаем экземпляр генератора задач
            var generator = new TaskRegistry.AutoGenerator();
            // 2. Фильтруем ключи: берем только конкретные задачи (где 2 и более точек)
            // Например: "1.1.1" подойдет, а "1" или "1.1" - нет.
            string[] taskIds = TaskInfo.GetKeys()
                .Where(id => id.Count(c => c == '.') >= 2) 
                .ToArray();
            // 3. Получаем массив задач
            var tasks = generator.GenerateData(taskIds);
            // 4. Создаем экземпляр генератора PDF
            var pdfMaker = new ThePdfCreator();
            // 5. Генерируем байты PDF
            byte[] pdfBytes = pdfMaker.GeneratePDF(tasks);
            // 6. Сохраняем в файл
            System.IO.File.WriteAllBytes("AllTaskPDFGenerator.pdf", pdfBytes);
            Process.Start(new ProcessStartInfo("AllTaskPDFGenerator.pdf") { UseShellExecute = true });
            System.Console.WriteLine($"PDF успешно создан! Сгенерировано задач: {tasks.Length}");
        }
        static void MultipleVariantsPDFGenerator()
        {
            // 1. Создаем экземпляр генератора задач
            var generator = new TaskRegistry.AutoGenerator();
            // 2. Фильтруем ключи: берем только конкретные задачи (где 2 и более точек)
            // Например: "1.1.1" подойдет, а "1" или "1.1" - нет.
            string[] taskIds = TaskInfo.GetKeys()
                .Where(id => id.Count(c => c == '.') >= 2)
                .Take(9)
                .ToArray();

            (string, TaskData[])[] variants = new (string, TaskData[])[8];

            for (int i = 0; i<variants.Length; i++)
            {
                variants[i].Item1 = $"Ученик_{i}";
                variants[i].Item2 = generator.GenerateData(taskIds);
            }
            // 4. Создаем экземпляр генератора PDF
            var pdfMaker = new ThePdfCreator();
            // 5. Генерируем байты PDF
            byte[] pdfBytes = pdfMaker.GeneratePDF(variants);
            // 6. Сохраняем в файл
            System.IO.File.WriteAllBytes("MultipleVariantsPDFGenerator.pdf", pdfBytes);
            Process.Start(new ProcessStartInfo("MultipleVariantsPDFGenerator.pdf") { UseShellExecute = true });
            System.Console.WriteLine($"PDF успешно создан! Сгенерировано вариантов: {variants.Length}");
        }
        static void MultipleVariantsPDFGenerator_только_без_подписей()
        {
            // 1. Создаем экземпляр генератора задач
            var generator = new TaskRegistry.AutoGenerator();
            // 2. Фильтруем ключи: берем только конкретные задачи (где 2 и более точек)
            // Например: "1.1.1" подойдет, а "1" или "1.1" - нет.
            string[] taskIds = TaskInfo.GetKeys()
                .Where(id => id.Count(c => c == '.') >= 2)
                .Take(8)
                .ToArray();

            int variantCount = 10;
            TaskData[][] variants = new TaskData[variantCount][];
            for (int i = 0; i < variantCount; i++) variants[i] = generator.GenerateData(taskIds);

            // 4. Создаем экземпляр генератора PDF
            var pdfMaker = new ThePdfCreator();
            // 5. Генерируем байты PDF
            byte[] pdfBytes = pdfMaker.GeneratePDF(variants);
            // 6. Сохраняем в файл
            System.IO.File.WriteAllBytes("MVPDFG_только_без_подписей.pdf", pdfBytes);
            Process.Start(new ProcessStartInfo("MVPDFG_только_без_подписей.pdf") { UseShellExecute = true });
            System.Console.WriteLine($"PDF успешно создан! Сгенерировано вариантов: {variants.Length}");
        }
    }
}