using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core;
using Core.Content;
using Converter;

namespace Converter.Pdf
{
    public class ThePdfPictureDictionaty
    {
        // Делегат рисунка задачи не зависящего от входных значений.
        public delegate void DrawActionWithoutContext(SKCanvas canvas, float left, float top, float right, float bottom);
        // Делегат рисунка задачи зависящего от входных значений.
        public delegate void DrawActionWithContext(SKCanvas canvas, float left, float top, float right, float bottom, string[] inputData);
        // Словарь, который сопоставляет ID задачи с методом отрисовки без контекста
        private readonly Dictionary<string, DrawActionWithoutContext> _dictionary;
        // Словарь, который сопоставляет ID задачи с методом отрисовки в контексте
        private readonly Dictionary<string, DrawActionWithContext> _contextdictionary;

        public ThePdfPictureDictionaty()
        {
            _dictionary = new Dictionary<string, DrawActionWithoutContext>();
            _contextdictionary = new Dictionary<string, DrawActionWithContext>();

            // ============================================================
            // Блок 1. Планиметрия
            // 1.1 Углы треугольников
            _dictionary["1.1.1"] = DrawTask_1_1_1_and_2_and_1_5_1;  //правильно
            _dictionary["1.1.2"] = DrawTask_1_1_1_and_2_and_1_5_1;  //правильно
            _dictionary["1.1.3"] = DrawTask_1_1_3_and_4;            //правильно
            _dictionary["1.1.4"] = DrawTask_1_1_3_and_4;            //правильно
            _dictionary["1.1.5"] = DrawTask_1_1_5;                  //правильно
            _dictionary["1.1.6"] = DrawTask_1_1_6_and_7;            //правильно
            _dictionary["1.1.7"] = DrawTask_1_1_6_and_7;            //правильно
            _dictionary["1.1.8"] = DrawTask_1_1_8_and_9;            //правильно
            _dictionary["1.1.9"] = DrawTask_1_1_8_and_9;            //правильно
            _dictionary["1.1.10"] = DrawTask_1_1_10;                //правильно
            _dictionary["1.1.11"] = DrawTask_1_1_11_and_12;         //правильно
            _dictionary["1.1.12"] = DrawTask_1_1_11_and_12;         //правильно
            // 1.2 "четырехугольники"
            _dictionary["1.2.1"] = DrawTask_1_2_1;                  //правильно
            _dictionary["1.2.2"] = DrawTask_1_2_2;                  //правильно
            _dictionary["1.2.3"] = DrawTask_1_2_3_and_4;            //правильно
            _dictionary["1.2.4"] = DrawTask_1_2_3_and_4;            //правильно
            _dictionary["1.2.5"] = DrawTask_1_2_5;                  //изменил значения в генераторе
            // 1.3 Площадь и Теорема Пифагора
            _dictionary["1.3.1"] = DrawTask_1_3_1;                  //правильно
            _dictionary["1.3.2"] = DrawTask_1_3_2_and_3;            //правильно
            _dictionary["1.3.3"] = DrawTask_1_3_2_and_3;            //правильно
            _dictionary["1.3.4"] = DrawTask_1_3_4;                  //д.б. правильно за счёт знания о механизме генерации
            _dictionary["1.3.5"] = DrawTask_1_3_5;                  //правильно
            _dictionary["1.3.6"] = DrawTask_1_3_6;                  //правильно
            // 1.4 Подобные треугольники
            _dictionary["1.4.1"] = DrawTask_1_4_1_and_2_and_3;      //правильно
            _dictionary["1.4.2"] = DrawTask_1_4_1_and_2_and_3;      //правильно
            _dictionary["1.4.3"] = DrawTask_1_4_1_and_2_and_3;      //правильно
            _dictionary["1.4.4"] = DrawTask_1_4_4;                  //правильно
            // 1.5 Синус, косинус, тангенс
            _dictionary["1.5.1"] = DrawTask_1_1_1_and_2_and_1_5_1;  //правильно
            _dictionary["1.5.2"] = DrawTask_1_5_for_2_to_6;         //правильно
            _dictionary["1.5.3"] = DrawTask_1_5_for_2_to_6;         //правильно
            _dictionary["1.5.4"] = DrawTask_1_5_for_2_to_6;         //правильно
            _dictionary["1.5.5"] = DrawTask_1_5_for_2_to_6;         //правильно
            _dictionary["1.5.6"] = DrawTask_1_5_for_2_to_6;         //правильно
            _dictionary["1.5.7"] = DrawTask_1_5_7;                  //правильно
            _dictionary["1.5.8"] = DrawTask_1_5_8;                  //правильно
            _dictionary["1.5.9"] = DrawTask_1_5_9;                  //правильно
            _dictionary["1.5.10"] = DrawTask_1_5_10;                //правильно
            // 1.6 Вписанные и центральные углы
            _dictionary["1.6.1"] = DrawStub; // Окружность, центральный и вписанный
            _dictionary["1.6.2"] = DrawStub; // Окружность, центральный и вписанный
            _dictionary["1.6.3"] = DrawStub; // Окружность, диаметры
            _dictionary["1.6.4"] = DrawStub; // Окружность, диаметры
            _dictionary["1.6.5"] = DrawStub; // Окружность, дуга
            _dictionary["1.6.6"] = DrawStub; // Окружность, три точки
            _dictionary["1.6.7"] = DrawStub; // Окружность, касательная
            _dictionary["1.6.8"] = DrawStub; // Окружность, касательная
            _dictionary["1.6.9"] = DrawStub; // Окружность, касательная и секущая
            _dictionary["1.6.10"] = DrawStub; // Окружность, две касательные
            _dictionary["1.6.11"] = DrawStub; // Окружность, вписанный угол
            // 1.7 Вписанная окружность
            _dictionary["1.7.1"] = DrawStub; // Четырехугольник с вписанной окружностью
            _dictionary["1.7.2"] = DrawStub; // Четырехугольник с вписанной окружностью
            _dictionary["1.7.3"] = DrawStub; // Четырехугольник с вписанной окружностью
            _dictionary["1.7.4"] = DrawStub; // Прямоугольная трапеция с окружностью
            _dictionary["1.7.5"] = DrawStub; // Трапеция с окружностью
            // 1.8 Описанная окружность
            _dictionary["1.8.1"] = DrawStub; // Четырехугольник в окружности
            _dictionary["1.8.2"] = DrawStub; // Четырехугольник в окружности
            _dictionary["1.8.3"] = DrawStub; // Четырехугольник в окружности
            _dictionary["1.8.4"] = DrawStub; // Четырехугольник в окружности
            _dictionary["1.8.5"] = DrawStub; // Четырехугольник в окружности
            _dictionary["1.8.6"] = DrawStub; // Четырехугольник в окружности
            // 1.9 Расширенная теорема синусов
            _dictionary["1.9.1"] = DrawStub; // Треугольник с описанной окружностью


            // ============================================================
            // Блок 3. Стереометрия          
            // 3.1 Параллелепипед
            _dictionary["3.1.4"] = DrawStub;
            _dictionary["3.1.8"] = DrawStub;
            foreach (string id in new[] { "3.1.1", "3.1.2", "3.1.3", "3.1.6", "3.1.7", "3.1.10", "3.1.11", "3.1.12" })
                _dictionary[id] = (canvas, left, top, right, bottom) =>
                    BoxTaskIllustration.Draw(canvas, new SKRect(left, top, right, bottom), id);

            foreach (string id in new[] { "3.1.5", "3.1.9" })
                _contextdictionary[id] = (canvas, left, top, right, bottom, inputData) =>
                    BoxTaskIllustration.Draw(canvas, new SKRect(left, top, right, bottom), id, inputData);
            // 3.2 Призма
            for (int number = 1; number <= 10; number++)
            {
                string id = $"3.2.{number}";
                _dictionary[id] = (canvas, left, top, right, bottom) =>
                    PrismTaskIllustration.Draw(canvas, new SKRect(left, top, right, bottom), id);
            }
            // 3.3 Пирамида
            for (int number = 1; number <= 12; number++)
            {
                string id = $"3.3.{number}";
                _dictionary[id] = (canvas, left, top, right, bottom) =>
                    PyramidTaskIllustration.Draw(canvas, new SKRect(left, top, right, bottom), id);
            }
            // 3.4 Конус
            _dictionary["3.4.1"] = DrawStub;
            _dictionary["3.4.2"] = DrawStub;
            _dictionary["3.4.3"] = DrawStub;
            _dictionary["3.4.4"] = DrawStub;
            _dictionary["3.4.5"] = DrawStub;
            _dictionary["3.4.6"] = DrawStub;
            _dictionary["3.4.7"] = DrawStub;
            _dictionary["3.4.8"] = DrawStub;
            _dictionary["3.4.9"] = DrawStub;
            _dictionary["3.4.10"] = DrawStub;
            _dictionary["3.4.11"] = DrawStub;
            _dictionary["3.4.12"] = DrawStub;
            // 3.5 Цилиндр
            _dictionary["3.5.1"] = DrawStub;
            _dictionary["3.5.2"] = DrawStub;
            _dictionary["3.5.3"] = DrawStub;
            _dictionary["3.5.4"] = DrawStub;
            _dictionary["3.5.5"] = DrawStub;
            _dictionary["3.5.6"] = DrawStub;
            _dictionary["3.5.7"] = DrawStub;
            _dictionary["3.5.8"] = DrawStub;
            // 3.6 Шар
            _dictionary["3.6.1"] = DrawStub;
            _dictionary["3.6.2"] = DrawStub;
            _dictionary["3.6.3"] = DrawStub;
            _dictionary["3.6.4"] = DrawStub;
            // 3.7 Вписанный и описанный цилиндр
            _dictionary["3.7.1"] = DrawStub;
            _dictionary["3.7.2"] = DrawStub;
            _dictionary["3.7.3"] = DrawStub;
            _dictionary["3.7.4"] = DrawStub;
            _dictionary["3.7.5"] = DrawStub;
            _dictionary["3.7.6"] = DrawStub;
            _dictionary["3.7.7"] = DrawStub;
            _dictionary["3.7.8"] = DrawStub;
            // 3.8 Вписанная и описанная сфера
            _dictionary["3.8.1"] = DrawStub;
            _dictionary["3.8.2"] = DrawStub;
            _dictionary["3.8.3"] = DrawStub;
            _dictionary["3.8.4"] = DrawStub;
            _dictionary["3.8.5"] = DrawStub;
            _dictionary["3.8.6"] = DrawStub;
            _dictionary["3.8.7"] = DrawStub;
            _dictionary["3.8.8"] = DrawStub;
            _dictionary["3.8.9"] = DrawStub;
            _dictionary["3.8.10"] = DrawStub;
            _dictionary["3.8.11"] = DrawStub;
        }
        /// <summary>
        /// Вызывает нужный метод рисования для указанного ID.
        /// </summary>
        public void DrawImage(SKCanvas canvas, string taskId, float left, float top, float right, float bottom) =>
            DrawImage(canvas, taskId, [], left, top, right, bottom);

        public void DrawImage(SKCanvas canvas, TaskData task, float left, float top, float right, float bottom) =>
            DrawImage(canvas, task.ID, task.InputData, left, top, right, bottom);

        private void DrawImage(SKCanvas canvas, string taskId, string[] inputData, float left, float top, float right, float bottom)
        {
            try
            {
                if (_dictionary.TryGetValue(taskId, out var drawAction))
                    drawAction(canvas, left, top, right, bottom);
                else if (_contextdictionary.TryGetValue(taskId, out var drawWithContext))
                    drawWithContext(canvas, left, top, right, bottom, inputData);
                else
                    DrawStub(canvas, left, top, right, bottom);
            }
            catch (Exception ex)
            {  
                Console.WriteLine($"Ошибка при отрисовке задачи {taskId}: {ex.Message}");
                DrawStub(canvas, left, top, right, bottom); // Если при отрисовке произошла ошибка всё равно рисуем заглушку
            }
        }
        /// <summary>
        /// Метод-заглушка для ещё не реализованных задач. Нарисует серую рамку с крестом внутри.
        /// </summary>
        private void DrawStub(SKCanvas canvas, float left, float top, float right, float bottom)
        {
            using var paint = new SKPaint { Color = SKColors.LightGray, Style = SKPaintStyle.Stroke, StrokeWidth = 1 };
            canvas.DrawRect(left, top, right - left, bottom - top, paint);
            canvas.DrawLine(left, top, right, bottom, paint);
            canvas.DrawLine(right, top, left, bottom, paint);
        }
        // =========================================================
        // Методы отрисовки конкретных задач.
        private void DrawTask_1_1_1_and_2_and_1_5_1(SKCanvas canvas, float left, float top, float right, float bottom)     
        {
            using var helper = new TriangleHelper();
            helper.RavnobedrennyWithExternalAngle(canvas, left, top, right, bottom);
        }  
        private void DrawTask_1_1_3_and_4(SKCanvas canvas, float left, float top, float right, float bottom)     
        {
            using var helper = new TriangleHelper();
            helper.RavnobedrennyWithExternalAngle(canvas, left, top, right, bottom, true);
        } 
        private void DrawTask_1_1_5(SKCanvas canvas, float left, float top, float right, float bottom)     
        {
            using var helper = new TriangleHelper();
            SKPoint[]? pt = helper.Pryamougolny(canvas, left, top, right, bottom);
            SKPoint[] from_C_orientation = { pt[2], pt[0], pt[1] };
            helper.DrawMedian(canvas, from_C_orientation, "D");
        } 
        private void DrawTask_1_1_6_and_7(SKCanvas canvas, float left, float top, float right, float bottom)     
        {
            using var helper = new TriangleHelper();
            SKPoint[]? pt = helper.Pryamougolny(canvas, left, top, right, bottom);
            SKPoint[] from_C_orientation = { pt[2], pt[0], pt[1] };
            helper.DrawBisector(canvas, from_C_orientation, "D");
            helper.DrawMedian(canvas, from_C_orientation, "M");
        }
        private void DrawTask_1_1_8_and_9(SKCanvas canvas, float left, float top, float right, float bottom)     
        {
            using var helper = new TriangleHelper();
            SKPoint[]? pt = helper.Pryamougolny(canvas, left, top, right, bottom);
            SKPoint[] from_C_orientation = { pt[2], pt[0], pt[1] };
            helper.DrawBisector(canvas, from_C_orientation, "D");
            helper.DrawHeight(canvas, from_C_orientation, "H");
        }
        private void DrawTask_1_1_10(SKCanvas canvas, float left, float top, float right, float bottom)     
        {
            using var helper = new TriangleHelper();
            SKPoint[]? pt = helper.Pryamougolny(canvas, left, top, right, bottom);
            SKPoint[] from_C_orientation = { pt[2], pt[0], pt[1] };
            helper.DrawMedian(canvas, from_C_orientation, "M");
            helper.DrawHeight(canvas, from_C_orientation, "H");
        }
        private void DrawTask_1_1_11_and_12(SKCanvas canvas, float left, float top, float right, float bottom)     
        {
            using var helper = new TriangleHelper();
            SKPoint[]? pt = helper.Ostrougolny(canvas, left, top, right, bottom);
            helper.DrawBisector(canvas, pt, "D");
        }
        private void DrawTask_1_2_1(SKCanvas canvas, float left, float top, float right, float bottom)
        {
            using var helper = new TriangleHelper();
            SKPoint[]? pts = helper.Ostrougolny(canvas, left, top, right, bottom);
            SKPoint A = pts[0], B = pts[1], C = pts[2];
            SKPoint[] fromB = { B, A, C };
            helper.DrawHeight(canvas, fromB, "D");
            SKPoint[] fromC = { C, A, B };
            helper.DrawHeight(canvas, fromC, "E");
            SKPoint D = helper.ProjectPointOnLine(B, A, C);
            SKPoint E = helper.ProjectPointOnLine(C, A, B);
            SKPoint? O = helper.GetLinesIntersection(B, D, C, E);
            if (O.HasValue) helper.DrawIntersectionPoint(canvas, O.Value, "O", offsetX: -5f, offsetY: -10f);
        }
        private void DrawTask_1_2_2(SKCanvas canvas, float left, float top, float right, float bottom)
        {
            using var helper = new TriangleHelper();
            SKPoint[]? pts = helper.Ostrougolny(canvas, left, top, right, bottom);
            SKPoint A = pts[0], B = pts[1], C = pts[2];
            SKPoint[] fromA = { A, B, C };
            helper.DrawBisector(canvas, fromA, "D");
            SKPoint[] fromB = { B, A, C };
            helper.DrawBisector(canvas, fromB, "E");
            SKPoint D = helper.BisectorIntersection(A, B, C);
            SKPoint E = helper.BisectorIntersection(B, A, C);
            SKPoint? O = helper.GetLinesIntersection(A, D, B, E);
            if (O.HasValue) helper.DrawIntersectionPoint(canvas, O.Value, "O", offsetX: 10f, offsetY: -10f);
        }
        private void DrawTask_1_2_3_and_4(SKCanvas canvas, float left, float top, float right, float bottom)
        {
            using var helper = new FourAngleHelper();
            helper.Parallelogram(canvas, left, top, right, bottom);
        }
        private void DrawTask_1_2_5(SKCanvas canvas, float left, float top, float right, float bottom)
        {
            using var helper = new FourAngleHelper();
            SKPoint[]? r = helper.Rhomb(canvas, left, top, right, bottom);
            // это диагональ
            canvas.DrawLine(r[1], r[3], helper._strokePaint);
        }
        private void DrawTask_1_3_1(SKCanvas canvas, float left, float top, float right, float bottom)
        {
            using var helper = new FourAngleHelper();
            SKPoint[]? r = helper.Parallelogram(canvas, left, top, right, bottom);
            helper.Draw_two_heights_for_parallelogram(canvas, r, vertexIndex: 1, sideStartIndex: 3);
            helper.Draw_two_heights_for_parallelogram(canvas, r, vertexIndex: 1, sideStartIndex: 2);
        }
        private void DrawTask_1_3_2_and_3(SKCanvas canvas, float left, float top, float right, float bottom)
        {
            using var helper = new FourAngleHelper();
            SKPoint[]? r = helper.Parallelogram(canvas, left, top, right, bottom);
            helper.Draw_to_midlle_another_side_for_parallelogram(canvas, r, vertexIndex: 0, sideStartIndex: 2, "F");
        }
        private void DrawTask_1_3_4(SKCanvas canvas, float left, float top, float right, float bottom)
        {
            using var helper = new TriangleHelper();
            SKPoint[]? pts = helper.Ostrougolny(canvas, left, top, right, bottom);
            SKPoint A = pts[0], B = pts[1], C = pts[2];
            SKPoint[] fromA = { A, B, C };
            helper.DrawHeight(canvas, fromA, "H₁");
            SKPoint[] fromB = { B, A, C };
            helper.DrawHeight(canvas, fromB, "H₂");
        }
        private void DrawTask_1_3_5(SKCanvas canvas, float left, float top, float right, float bottom)
        {
            using var helper = new TriangleHelper();
            helper.RavnobedrennyWithExternalAngle(canvas, left, top, right, bottom);
        }
        private void DrawTask_1_3_6(SKCanvas canvas, float left, float top, float right, float bottom)
        {
            using var helper = new TriangleHelper();
            SKPoint[]? pts = helper.Ravnostoronny(canvas, left, top, right, bottom);
            SKPoint[] fromC = { pts[2], pts[0], pts[1] };
            helper.DrawHeight(canvas, fromC, "H");
        }
        private void DrawTask_1_4_1_and_2_and_3(SKCanvas canvas, float left, float top, float right, float bottom)     
        {
            using var helper = new TriangleHelper();
            SKPoint[]? pt = helper.Ostrougolny(canvas, left, top, right, bottom);
            helper.DrawBisector(canvas, pt, "D");
        }
        private void DrawTask_1_4_4(SKCanvas canvas, float left, float top, float right, float bottom)     
        {
            using var helper = new FourAngleHelper();
            SKPoint[]? pts = helper.Trapezia(canvas, left, top, right, bottom);
            helper.Draw_diagonal_and_midline_for_trapezia(canvas, pts, 0); // индекс 0 означает диагональ из A:низ-лево в C:верх-право
        }
        public void DrawTask_1_5_for_2_to_6(SKCanvas canvas, float left, float top, float right, float bottom)     
        {
            using var helper = new TriangleHelper();
            SKPoint[]? pts = helper.Pryamougolny(canvas, left, top, right, bottom);
        }
        public void DrawTask_1_5_7(SKCanvas canvas, float left, float top, float right, float bottom)     
        {
            using var helper = new TriangleHelper();
            SKPoint[]? pts = helper.RavnobedrennyWithExternalAngle(canvas, left, top, right, bottom);
            SKPoint[] fromC = { pts[2], pts[0], pts[1] };
            helper.DrawHeight(canvas, fromC, "H");
        }
        private void DrawTask_1_5_8(SKCanvas canvas, float left, float top, float right, float bottom)
        {
            using var helper = new TriangleHelper();
            SKPoint[]? pts = helper.RavnobedrennyWithExternalAngle(canvas, left, top, right, bottom);
            SKPoint[] fromA = { pts[0], pts[1], pts[2] };
            helper.DrawHeight(canvas, fromA, "H");
        }
        private void DrawTask_1_5_9(SKCanvas canvas, float left, float top, float right, float bottom)
        {
            using var helper = new TriangleHelper();
            SKPoint[]? pts = helper.RavnobedrennyWithExternalAngle(canvas, left, top, right, bottom);
            helper.DrawHeight(canvas, pts, "H");
        }
        private void DrawTask_1_5_10(SKCanvas canvas, float left, float top, float right, float bottom)
        {
            using var helper = new TriangleHelper();
            SKPoint[]? pts = helper.RavnobedrennyWithExternalAngle(canvas, left, top, right, bottom);
            SKPoint[] fromB = { pts[1], pts[0], pts[2] };
            helper.DrawHeight(canvas, fromB, "H");
        }  

    }
}