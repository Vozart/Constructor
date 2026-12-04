using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core;
using Core.Content;

namespace Converter.Pdf
{
    public class ThePdfCreator : IPDFMaker
    {
        // Настройки страницы (формат A4 в пунктах)
        private const float width_of_page = 595;
        private const float heigh_of_page = 842;
        private const float margin = 40;       
        // Настройки шрифтов
        private const float TextSize = 12;
        private const float HeaderSize = 16;
        // Словарь задача-картинка(метод)
        private readonly ThePdfPictureDictionaty _pdf_picture_dictionaty = new ThePdfPictureDictionaty();
        /// <summary>
        /// Метод, создающий файл с задачами и страницами ответов.
        /// </summary>
        /// <param name="tds">Массив данных задачи.</param>
        /// <returns></returns>
        public byte[] GeneratePDF(TaskData[] tds)
        {
            if (tds==null || tds.Length==0) return Array.Empty<byte>();         

            string bufer = "bufer.pdf";
            using (var document = SKDocument.CreatePdf(bufer))
            {
                ThePdfOutOfLimitLogic limit_logic = new ThePdfOutOfLimitLogic(document, width_of_page, heigh_of_page, margin);
                int taskNumber = 1; // нумерация задач
                // Отрисовка задач из массива
                foreach (var task in tds)
                {
                    //string[] componenty = TaskInfo.GetInfo(task.ID, task.InputData);
                    //string full_text_of_task = string.Join("\n", componenty);
                    string full_text_of_task = string.Join("\n", TaskInfo.GetInfo(task.ID, task.InputData));

                    float width_to_all = width_of_page - 2 * margin;
                    // хочу попробовать чисто 1/4 ширины под рисунок отдавать
                    float width_to_draw = width_to_all * 0.25f; 
                    float width_to_text = width_to_all - width_to_draw - 20; // 20 - это отступ между рисунком и текстом

                    float textHeight = TextHeightCalculating(full_text_of_task, width_to_text);
                    float drawingHeight = width_to_draw; // Рисунок квадратный                    
                    // Высота всего блока задачи (плюс отступ снизу 20)
                    float blockHeight = Math.Max(drawingHeight, textHeight) + 20;

                    // Проверка: влезает ли на текущую страницу
                    if (limit_logic.IsPageFull(blockHeight)) limit_logic.StartNewPage();

                    // Отрисовка задачи
                    DrawTaskBlock(limit_logic.Canvas, task, full_text_of_task, limit_logic.Y, width_to_draw, width_to_text, taskNumber);
                    taskNumber ++;
                    // Сдвигаем Y вниз для следующей задачи
                    limit_logic.Y += blockHeight;
                }
                // Отрисовка страницы ответов
                DrawAnswersPage(document, tds);

                document.Close();
            }

            byte[] bytes = File.ReadAllBytes(bufer);
            if (File.Exists(bufer)) File.Delete(bufer);
            return bytes;
        }
        /// <summary>
        /// Метод замера высоты текста. 
        /// Через временные строки текста задачи.
        /// </summary>
        /// <param name="text"></param>
        /// <param name="maxWidth"></param>
        /// <returns>Число занимаемых текстом определённого размера строк с учётом отступов между строками.</returns>
        private float TextHeightCalculating(string text, float maxWidth)
        {
            // Создание временных кисти и шрифта
            using var paint = new SKPaint { Typeface = SKTypeface.FromFamilyName("Arial"), TextSize = TextSize };
            using var font = new SKFont { Size = TextSize, Typeface = SKTypeface.FromFamilyName("Arial") };

            var words = text.Split(' ');
            int lines = 1;
            float X = 0;

            // Цикл рисует строки задачи по одному слову из текста
            // (без переносов в словах)
            foreach (var word in words)
            {
                // Измерение с помощью SKPaint
                float width_of_word = paint.MeasureText(word);

                if (X + width_of_word > maxWidth) { lines++; X = width_of_word; }
                else X += width_of_word + paint.MeasureText(" ");
            }        
            return lines * (TextSize + 4);
        }
        /// <summary>
        /// Рисует рисунок к задаче и пишет рядом текст.
        /// </summary>
        /// <param name="canvas"></param>
        /// <param name="task"></param>
        /// <param name="textLines"></param>
        /// <param name="startY"></param>
        /// <param name="drawingWidth"></param>
        /// <param name="textWidth"></param>
        private void DrawTaskBlock(SKCanvas canvas, TaskData task, string fullText, float startY, float drawingWidth, float textWidth, int taskNumber)
        {
            using var headerFont = new SKFont { Size = HeaderSize, Typeface = SKTypeface.FromFamilyName("Arial", SKFontStyle.Bold) };
            using var textFont = new SKFont { Size = TextSize, Typeface = SKTypeface.FromFamilyName("Arial") };
            using var paint = new SKPaint { Color = SKColors.Black, IsAntialias = true };

            float drawLeft = margin;
            float drawTop = startY;
            float textLeft = margin + drawingWidth + 20; 

            _pdf_picture_dictionaty.DrawImage(canvas, task.ID, drawLeft, drawTop, drawLeft + drawingWidth, drawTop + drawingWidth);
            canvas.DrawText($"Задача №{taskNumber}", textLeft, drawTop + HeaderSize, headerFont, paint);
            float textStartY = drawTop + HeaderSize + 10; 
            DrawTextWithWrap(canvas, fullText, textLeft, textStartY, textLeft + textWidth, textFont, paint);
        }
        /// <summary>
        /// Рисует текст с автоматическим переносом строк.
        /// </summary>
        private void DrawTextWithWrap(SKCanvas canvas, string text, float startX, float startY, float maxWidth, SKFont font, SKPaint paint)
        {
            if (string.IsNullOrEmpty(text)) return;

            string[] words = text.Split(' ');
            float X = startX;
            
            // Ввысота строки из метрик шрифта
            float height_of_line = font.Spacing;          
            // Y для базовой линии первой строки
            float Y = startY + font.Size; 

            foreach (var word in words)
            {
                // Меряем ширину слова через SKPaint
                float wordWidth = paint.MeasureText(word);
                float spaceWidth = paint.MeasureText(" ");

                if (X + wordWidth > maxWidth && X > startX) { X = startX; Y += height_of_line; } // Перенос на новую строку

                canvas.DrawText(word, X, Y, font, paint);  
                // Сдвигаем X для следующего слова
                X += wordWidth + spaceWidth;
            }
        }
        /// <summary>
        /// Метод отрисовки страницы с ответами на задачи.
        /// </summary>
        /// <param name="document">Текущий документ с задачами.</param>
        /// <param name="tds">Массив задач.</param>
        private void DrawAnswersPage(SKDocument document, TaskData[] tds)
        {
            const float pageWidth = 595;
            const float pageHeight = 842;
            const float margin = 40;

            SKCanvas canvas = document.BeginPage(pageWidth, pageHeight);
            canvas.Clear(SKColors.White);

            using var headerFont = new SKFont { Size = 16, Typeface = SKTypeface.FromFamilyName("Arial", SKFontStyle.Bold) };
            using var textFont = new SKFont { Size = 12, Typeface = SKTypeface.FromFamilyName("Arial") };
            using var paint = new SKPaint { Color = SKColors.Black, IsAntialias = true };

            canvas.DrawText("Ответы", margin, margin + 16, headerFont, paint);
            
            float currentY = margin + 40;

            foreach (var task in tds)
            {
                string answerString = $"{task.ID}: {string.Join(", ", task.Answer)}";
                
                // Проверяем, влезет ли строка. Если нет, то создаём новую страницу.
                if (currentY > pageHeight - margin - 20) 
                {
                    document.EndPage(); // Закрываем старую
                    
                    // Создаем новую и переприсваиваем canvas. 
                    // Для этого canvas НЕ должен быть объявлен через using!
                    canvas = document.BeginPage(pageWidth, pageHeight); 
                    canvas.Clear(SKColors.White);
                    currentY = margin + 20; // Сброс Y
                }

                canvas.DrawText(answerString, margin, currentY, textFont, paint);
                currentY += 20;
            }
            document.EndPage(); // закрывается последняя страница
        }
    }
}