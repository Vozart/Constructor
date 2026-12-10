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
            //AllTaskPDFGenerator();
            MultipleVariantsPDFGenerator();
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
            System.IO.File.WriteAllBytes("output.pdf", pdfBytes);
            Process.Start(new ProcessStartInfo("output.pdf") { UseShellExecute = true });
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
                .Take(5)
                .ToArray();

            (string, TaskData[])[] variants = new (string, TaskData[])[5];

            for (int i = 1; i<6; i++)
            {
                variants[i-1].Item1 = "Вариант " + i;
                variants[i-1].Item2 = generator.GenerateData(taskIds);
            }
            // 4. Создаем экземпляр генератора PDF
            var pdfMaker = new ThePdfCreator();
            // 5. Генерируем байты PDF
            byte[] pdfBytes = pdfMaker.GeneratePDF(variants);
            // 6. Сохраняем в файл
            System.IO.File.WriteAllBytes("OutputMultipleVariants.pdf", pdfBytes);
            Process.Start(new ProcessStartInfo("output.pdf") { UseShellExecute = true });
            System.Console.WriteLine($"PDF успешно создан! Сгенерировано вариантов: {variants.Length}");
        }
    }
}