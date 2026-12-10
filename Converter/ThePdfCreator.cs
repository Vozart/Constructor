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
        #region Поля и константы настройки параметров файла
        // Настройки страницы (формат A4 в пунктах)
        private const float width_of_page = 595;
        private const float heigh_of_page = 842;
        private const float margin = 30;
        // Настройки шрифтов
        private const float TextSize = 13;
        private const float HeaderSize = 16;
        private const string TotalFontName = "Times New Roman";
        // Словарь задача-картинка(метод)
        private readonly ThePdfPictureDictionaty _pdf_picture_dictionaty = new ThePdfPictureDictionaty();
        // Константы для изменения распределения под текст рисуцнок и поля
        private const float width_to_draw_const = 0.3f; // часть под рисунок от всего
        private const float otstup_betwen_text_and_picture = 15;
        private const float dopolnitelny_otstup_betwen_bloks = 20;
        // Константы сраниц ответов
        private const float answer_line_height = 20; // межстрочный интервал на странице с ответами
        private const int answer_columns = 4; // число колонок на странице ответов
        private const float answer_column_otstup = 10f; // отступ между колонками
        private const float answer_header_to_text_otstup = 24f; // вертикальный отступ от заголовка блока до первой строки ответов в пунктах
        private const float answer_block_otstup = 20f; // отступ между блоками ответов разных вариантов
        #endregion
        
        #region Основные методы создания PDF
        /// <summary>
        /// Метод, создающий файл с задачами и страницами ответов.
        /// </summary>
        /// <param name="tds">Массив данных задачи.</param>
        /// <returns></returns>
        public byte[] GeneratePDF(TaskData[] tds)
        {
            if (tds == null || tds.Length == 0) return Array.Empty<byte>();

            using var buffer = new MemoryStream();
            using (var document = SKDocument.CreatePdf(buffer)
                ?? throw new IOException("Не удалось создать PDF-документ."))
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
                    // тут определяется, сколько ширины под рисунок отдавать
                    float width_to_draw = width_to_all * width_to_draw_const;
                    float width_to_text = width_to_all - width_to_draw - otstup_betwen_text_and_picture;

                    float textHeight = TextHeightCalculating(full_text_of_task, width_to_text);
                    float drawingHeight = width_to_draw; // Рисунок квадратный по умолчанию, но м.б. увеличен в высоту, если текста больше.                   
                    // Высота всего блока задачи плюс отступ снизу
                    float blockHeight = Math.Max(drawingHeight, textHeight) + dopolnitelny_otstup_betwen_bloks;

                    // Проверка: влезает ли на текущую страницу
                    if (limit_logic.IsPageFull(blockHeight)) limit_logic.StartNewPage();

                    // Отрисовка задачи
                    DrawTaskBlock(limit_logic.Canvas, task, full_text_of_task, limit_logic.Y, width_to_draw, width_to_text, taskNumber);
                    taskNumber++;
                    // Сдвигаем Y вниз для следующей задачи
                    limit_logic.Y += blockHeight;
                }
                // Отрисовка страницы ответов
                DrawAnswersPage(document, tds);
                document.Close();
            }
            return buffer.ToArray();
        }
        /// <summary>
        /// Метод, создающий файл с задачами и страницами ответов. Перегрузка под многие варианты.
        /// </summary>
        /// <param name="variants"></param>
        /// <returns>Массив массивов с данными задач.</returns>
        /// <exception cref="IOException"></exception>
         public byte[] GeneratePDF(TaskData[][] variants)
        {
            if (variants == null || variants.Length == 0) return Array.Empty<byte>();
            string bufer = "bufer.pdf";
            using (var document = SKDocument.CreatePdf(bufer)
                ?? throw new IOException("Не удалось создать PDF-документ."))
            {
                ThePdfOutOfLimitLogic limit_logic = new ThePdfOutOfLimitLogic(document, width_of_page, heigh_of_page, margin);

                using var headerFont = new SKFont { Size = HeaderSize, Typeface = SKTypeface.FromFamilyName(TotalFontName, SKFontStyle.Bold) };
                using var paint = new SKPaint { Color = SKColors.Black, IsAntialias = true };

                for (int i = 0; i < variants.Length; i++)
                {
                    var tds = variants[i];
                    if (tds == null || tds.Length == 0) continue;

                    int variantNumber = i + 1;

                    // каждый вариант начинается с новой страницы
                    if (i > 0) limit_logic.StartNewPage();

                    // подпись варианта можно просто делать вот так
                    limit_logic.Canvas.DrawText($"Вариант №{variantNumber}", margin, limit_logic.Y + HeaderSize, headerFont, paint);
                    limit_logic.Y += HeaderSize + dopolnitelny_otstup_betwen_bloks;

                    int taskNumber = 1;
                    foreach (var task in tds)
                    {
                        string full_text_of_task = string.Join("\n", TaskInfo.GetInfo(task.ID, task.InputData));

                        float width_to_all = width_of_page - 2 * margin;
                        float width_to_draw = width_to_all * width_to_draw_const;
                        float width_to_text = width_to_all - width_to_draw - otstup_betwen_text_and_picture;

                        float textHeight = TextHeightCalculating(full_text_of_task, width_to_text);
                        float drawingHeight = width_to_draw;
                        float blockHeight = Math.Max(drawingHeight, textHeight) + dopolnitelny_otstup_betwen_bloks;

                        if (limit_logic.IsPageFull(blockHeight)) limit_logic.StartNewPage();

                        DrawTaskBlock(limit_logic.Canvas, task, full_text_of_task, limit_logic.Y, width_to_draw, width_to_text, taskNumber);
                        taskNumber++;
                        limit_logic.Y += blockHeight;
                    }
                }
                // все ответы в конце, блоками по вариантам
                DrawAllAnswers(limit_logic, variants);
                document.Close();
            }
            byte[] bytes = File.ReadAllBytes(bufer);
            if (File.Exists(bufer)) File.Delete(bufer);
            return bytes;
        }
        /// <summary>
        /// Метод, создающий файл с задачами и страницами ответов. 
        /// Перегрузка под многие варианты c внешним наименованием.
        /// </summary>
        /// <param name="variants"></param>
        /// <returns>Массив массивов с данными задач.</returns>
        /// <exception cref="IOException"></exception>
         public byte[] GeneratePDF((string,TaskData[])[] variants)
        {
            if (variants == null || variants.Length == 0) return Array.Empty<byte>();
            string bufer = "bufer.pdf";
            using (var document = SKDocument.CreatePdf(bufer)
                ?? throw new IOException("Не удалось создать PDF-документ."))
            {
                ThePdfOutOfLimitLogic limit_logic = new ThePdfOutOfLimitLogic(document, width_of_page, heigh_of_page, margin);

                using var headerFont = new SKFont { Size = HeaderSize, Typeface = SKTypeface.FromFamilyName(TotalFontName, SKFontStyle.Bold) };
                using var paint = new SKPaint { Color = SKColors.Black, IsAntialias = true };

                for (int i = 0; i < variants.Length; i++)
                {
                    var tds = variants[i].Item2;
                    if (tds == null || tds.Length == 0) continue;

                    int variantNumber = i + 1;

                    // каждый вариант начинается с новой страницы
                    if (i > 0) limit_logic.StartNewPage();

                    // подпись варианта можно просто делать вот так
                    limit_logic.Canvas.DrawText($"Вариант №{variantNumber}, {variants[i].Item1} ", margin, limit_logic.Y + HeaderSize, headerFont, paint);
                    limit_logic.Y += HeaderSize + dopolnitelny_otstup_betwen_bloks;

                    int taskNumber = 1;
                    foreach (var task in tds)
                    {
                        string full_text_of_task = string.Join("\n", TaskInfo.GetInfo(task.ID, task.InputData));

                        float width_to_all = width_of_page - 2 * margin;
                        float width_to_draw = width_to_all * width_to_draw_const;
                        float width_to_text = width_to_all - width_to_draw - otstup_betwen_text_and_picture;

                        float textHeight = TextHeightCalculating(full_text_of_task, width_to_text);
                        float drawingHeight = width_to_draw;
                        float blockHeight = Math.Max(drawingHeight, textHeight) + dopolnitelny_otstup_betwen_bloks;

                        if (limit_logic.IsPageFull(blockHeight)) limit_logic.StartNewPage();

                        DrawTaskBlock(limit_logic.Canvas, task, full_text_of_task, limit_logic.Y, width_to_draw, width_to_text, taskNumber);
                        taskNumber++;
                        limit_logic.Y += blockHeight;
                    }
                }
                // все ответы в конце, блоками по вариантам
                DrawAllAnswers(limit_logic, variants);
                document.Close();
            }
            byte[] bytes = File.ReadAllBytes(bufer);
            if (File.Exists(bufer)) File.Delete(bufer);
            return bytes;
        }
        #endregion

        #region Вспомогательные методы для создания PDf.
        /// <summary>
        /// Метод замера высоты текста. Через временные строки текста задачи.
        /// </summary>
        /// <param name="text"></param>
        /// <param name="maxWidth"></param>
        /// <returns>Число занимаемых текстом определённого размера строк с учётом отступов между строками.</returns>
        private float TextHeightCalculating(string text, float maxWidth)
        {
            // Создание временных кисти и шрифта
            using var paint = new SKPaint { Typeface = SKTypeface.FromFamilyName(TotalFontName), TextSize = TextSize };
            using var font = new SKFont { Size = TextSize, Typeface = SKTypeface.FromFamilyName(TotalFontName) };

            var words = text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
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
            using var headerFont = new SKFont { Size = HeaderSize, Typeface = SKTypeface.FromFamilyName(TotalFontName, SKFontStyle.Bold) };
            using var textFont = new SKFont { Size = TextSize, Typeface = SKTypeface.FromFamilyName(TotalFontName) };
            using var paint = new SKPaint { Color = SKColors.Black, IsAntialias = true };

            float drawLeft = margin;
            float drawTop = startY;
            float textLeft = margin + drawingWidth + otstup_betwen_text_and_picture;

            _pdf_picture_dictionaty.DrawImage(canvas, task, drawLeft, drawTop, drawLeft + drawingWidth, drawTop + drawingWidth * 0.8f);

            canvas.DrawText($"Задача №{taskNumber}", textLeft, drawTop + HeaderSize, headerFont, paint);
            float textStartY = drawTop + HeaderSize + 10;
            DrawTextWithWrap(canvas, fullText, textLeft, textStartY, textLeft + textWidth, textFont, paint);
        }
        /// <summary>
        /// Рисует текст с автоматическим переносом строк.
        /// </summary>
        private void DrawTextWithWrap(SKCanvas canvas, string text, float startX, float startY, float maxX, SKFont font, SKPaint paint)
        {
            if (string.IsNullOrEmpty(text)) return;
            // Вычисляем доступную ширину для текста
            float maxWidth = maxX - startX;
            string[] words = text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            float height_of_line = font.Spacing;
            float Y = startY + font.Size;
            StringBuilder currentLine = new StringBuilder();
            float currentLineWidth = 0;
            foreach (var word in words)
            {
                float wordWidth = paint.MeasureText(word);
                float spaceWidth = paint.MeasureText(" ");
                float spaceToAdd = 0;
                if (currentLine.Length > 0) spaceToAdd = spaceWidth;
                // сравниваем ширину строки с доступной шириной
                // если добавление слова выходит за maxWidth, то собранную строку печатаем и переносим
                if (currentLineWidth + spaceToAdd + wordWidth > maxWidth && currentLine.Length > 0)
                {
                    canvas.DrawText(currentLine.ToString(), startX, Y, font, paint);

                    Y += height_of_line;
                    currentLine.Clear();
                    currentLineWidth = 0;
                    spaceToAdd = 0;
                }
                if (spaceToAdd > 0) currentLine.Append(' ');
                currentLine.Append(word);
                currentLineWidth += spaceToAdd + wordWidth;
            }
            if (currentLine.Length > 0) canvas.DrawText(currentLine.ToString(), startX, Y, font, paint);
        }
        /// <summary>
        /// Метод отрисовки страницы с ответами на задачи.
        /// </summary>
        /// <param name="document">Текущий документ с задачами.</param>
        /// <param name="tds">Массив задач.</param>
        private void DrawAnswersPage(SKDocument document, TaskData[] tds)
        {
            if (tds == null || tds.Length == 0) return;

            using var headerFont = new SKFont { Size = HeaderSize, Typeface = SKTypeface.FromFamilyName(TotalFontName, SKFontStyle.Bold) };
            using var textFont   = new SKFont { Size = TextSize,   Typeface = SKTypeface.FromFamilyName(TotalFontName) };
            using var paint      = new SKPaint { Color = SKColors.Black, IsAntialias = true };

            // параметры колонок
            float contentWidth  = width_of_page - 2 * margin;
            float columnWidth   = (contentWidth - (answer_columns - 1) * answer_column_otstup) / answer_columns;
            // сколько строк влезет в колонку
            float answersTop    = margin + HeaderSize + answer_header_to_text_otstup;
            float answersBottom = heigh_of_page - margin;
            int   rowsPerColumn = Math.Max(1, (int)((answersBottom - answersTop) / answer_line_height));
            // текущая страница/колонка/строка
            SKCanvas canvas = document.BeginPage(width_of_page, heigh_of_page);
            canvas.Clear(SKColors.White);
            canvas.DrawText("Ответы", margin, margin + HeaderSize, headerFont, paint);

            int column = 0;
            int row    = 0;
            for (int i = 0; i < tds.Length; i++)
            {
                int taskNumber = i + 1;
                string answerString = $"Задача №{taskNumber}: {string.Join(", ", tds[i].Answer)}";
                // если колонка заполнена -> переход к следующей
                if (row >= rowsPerColumn)
                {
                    column++;
                    row = 0;
                    // если колонки кончились -> новая страница
                    if (column >= answer_columns)
                    {
                        document.EndPage();
                        canvas = document.BeginPage(width_of_page, heigh_of_page);
                        canvas.Clear(SKColors.White);
                        canvas.DrawText("Ответы", margin, margin + HeaderSize, headerFont, paint);
                        column = 0;
                    }
                }
                float x = margin + column * (columnWidth + answer_column_otstup);
                float y = answersTop + row * answer_line_height;
                canvas.DrawText(answerString, x, y, textFont, paint);
                row++;
            }
            document.EndPage();
        }
        #region Вспомогательные методы перегрузки создания многовариантного PDF.
        /// <summary>
        /// Рисует блок ответов одного варианта начиная с Y. Предполагается, что страница уже открыта.
        /// </summary>
        /// <param name="canvas"></param>
        /// <param name="nomer_of_variant"></param>
        /// <param name="tds"></param>
        /// <param name="startY"></param>
        /// <returns>Значение Y, начиная с которого рисуется следующий блок, если он влезает.</returns>
        /// <exception cref="InvalidOperationException"></exception>
        private float DrawAnswersBlock(SKCanvas canvas, int nomer_of_variant, TaskData[] tds, float startY)
        {
            using var headerFont = new SKFont { Size = HeaderSize, Typeface = SKTypeface.FromFamilyName(TotalFontName, SKFontStyle.Bold) };
            using var textFont = new SKFont { Size = TextSize, Typeface = SKTypeface.FromFamilyName(TotalFontName) };
            using var paint = new SKPaint { Color = SKColors.Black, IsAntialias = true };

            float contentWidth = width_of_page - 2 * margin;
            float columnWidth  = (contentWidth - (answer_columns - 1) * answer_column_otstup) / answer_columns;
            // так последний ответ будет в последней колонк. красиво.
            int rows_in_one_column = (tds.Length + answer_columns - 1) / answer_columns;

            // заголовок блока — от startY, а не от margin
            canvas.DrawText($"Вариант №{nomer_of_variant}", margin, startY + HeaderSize, headerFont, paint);
            float answersTop = startY + HeaderSize + answer_header_to_text_otstup;

            for (int i = 0; i < tds.Length; i++)
            {
                int column = i / rows_in_one_column;
                int row = i % rows_in_one_column;

                float x = margin + column * (columnWidth + answer_column_otstup);
                float y = answersTop + row * answer_line_height;

                string answerString = $"Задача №{i + 1}: {string.Join(", ", tds[i].Answer)}";
                canvas.DrawText(answerString, x, y, textFont, paint);
            }
            float blockBottom = answersTop + rows_in_one_column * answer_line_height;
            return blockBottom + answer_block_otstup;
        }
        /// <summary>
        /// Рисует блок ответов одного варианта начиная с Y. Предполагается, что страница уже открыта.
        /// Перегрузка с внешними подписями.
        /// </summary>
        /// <param name="canvas"></param>
        /// <param name="nomer_of_variant"></param>
        /// <param name="tds"></param>
        /// <param name="startY"></param>
        /// <returns>Значение Y, начиная с которого рисуется следующий блок, если он влезает.</returns>
        /// <exception cref="InvalidOperationException"></exception>
        private float DrawAnswersBlock(SKCanvas canvas, int nomer_of_variant, (string, TaskData[]) variant, float startY)
        {
            using var headerFont = new SKFont { Size = HeaderSize, Typeface = SKTypeface.FromFamilyName(TotalFontName, SKFontStyle.Bold) };
            using var textFont = new SKFont { Size = TextSize, Typeface = SKTypeface.FromFamilyName(TotalFontName) };
            using var paint = new SKPaint { Color = SKColors.Black, IsAntialias = true };
            var tds = variant.Item2;
            float contentWidth = width_of_page - 2 * margin;
            float columnWidth  = (contentWidth - (answer_columns - 1) * answer_column_otstup) / answer_columns;
            // так последний ответ будет в последней колонк. красиво.
            int rows_in_one_column = (tds.Length + answer_columns - 1) / answer_columns;

            // заголовок блока — от startY, а не от margin
            canvas.DrawText($"Вариант №{nomer_of_variant}, {variant.Item1}", margin, startY + HeaderSize, headerFont, paint);
            float answersTop = startY + HeaderSize + answer_header_to_text_otstup;

            for (int i = 0; i < tds.Length; i++)
            {
                int column = i / rows_in_one_column;
                int row = i % rows_in_one_column;

                float x = margin + column * (columnWidth + answer_column_otstup);
                float y = answersTop + row * answer_line_height;

                string answerString = $"Задача №{i + 1}: {string.Join(", ", tds[i].Answer)}";
                canvas.DrawText(answerString, x, y, textFont, paint);
            }
            float blockBottom = answersTop + rows_in_one_column * answer_line_height;
            return blockBottom + answer_block_otstup;
        }
        private float CalculateAnswersBlockHeight(TaskData[] tds)
        {
            int rows_in_one_column = (tds.Length + answer_columns - 1) / answer_columns;
            return HeaderSize + answer_header_to_text_otstup + rows_in_one_column * answer_line_height + answer_block_otstup;
        }
        /// <summary>
        /// Рисует все блоки ответов в конце PDF подряд, пока влезают. Не влезает блок целиком — новая страница, блок с начала.
        /// </summary>
        private void DrawAllAnswers(ThePdfOutOfLimitLogic limit_logic, TaskData[][] variants)
        {
            limit_logic.StartNewPage();
            using var headerFont = new SKFont { Size = HeaderSize, Typeface = SKTypeface.FromFamilyName(TotalFontName, SKFontStyle.Bold) };
            using var paint = new SKPaint { Color = SKColors.Black, IsAntialias = true };
            limit_logic.Canvas.DrawText("Ответы", margin, margin + HeaderSize, headerFont, paint);
            limit_logic.Y = margin + HeaderSize + answer_header_to_text_otstup;
            for (int i = 0; i < variants.Length; i++)
            {
                var tds = variants[i];
                if (tds == null || tds.Length == 0) continue;
                int variantNumber = i + 1;
                float blockHeight = CalculateAnswersBlockHeight(tds);
                // не влезает целиком -Ю новая страница, блок с начала
                if (limit_logic.IsPageFull(blockHeight))
                {
                    limit_logic.StartNewPage();
                    limit_logic.Y = margin;
                }
                limit_logic.Y = DrawAnswersBlock(limit_logic.Canvas, variantNumber, tds, limit_logic.Y);
            }
        }
        /// <summary>
        /// Рисует все блоки ответов в конце PDF подряд, пока влезают. Не влезает блок целиком — новая страница, блок с начала.
        /// Перегрузка с внешними подписями.
        /// </summary>
        private void DrawAllAnswers(ThePdfOutOfLimitLogic limit_logic, (string,TaskData[])[] variants)
        {
            limit_logic.StartNewPage();
            using var headerFont = new SKFont { Size = HeaderSize, Typeface = SKTypeface.FromFamilyName(TotalFontName, SKFontStyle.Bold) };
            using var paint = new SKPaint { Color = SKColors.Black, IsAntialias = true };
            limit_logic.Canvas.DrawText("Ответы", margin, margin + HeaderSize, headerFont, paint);
            limit_logic.Y = margin + HeaderSize + answer_header_to_text_otstup;
            for (int i = 0; i < variants.Length; i++)
            {
                var tds = variants[i].Item2;
                if (tds == null || tds.Length == 0) continue;
                int variantNumber = i + 1;
                float blockHeight = CalculateAnswersBlockHeight(tds);
                // не влезает целиком -Ю новая страница, блок с начала
                if (limit_logic.IsPageFull(blockHeight))
                {
                    limit_logic.StartNewPage();
                    limit_logic.Y = margin;
                }
                limit_logic.Y = DrawAnswersBlock(limit_logic.Canvas, variantNumber, variants[i], limit_logic.Y);
            }
        }
        #endregion
        #endregion
    }
}