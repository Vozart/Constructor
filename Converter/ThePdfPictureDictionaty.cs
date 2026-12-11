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
            _contextdictionary["1.1.1"] = DrawIsoscelesTask("1.1.1");
            _contextdictionary["1.1.2"] = DrawIsoscelesTask("1.1.2");
            _contextdictionary["1.1.3"] = DrawIsoscelesTask("1.1.3");
            _contextdictionary["1.1.4"] = DrawIsoscelesTask("1.1.4");
            _dictionary["1.1.5"] = DrawTask_1_1_5;                  //правильно
            _dictionary["1.1.6"] = DrawTask_1_1_6_and_7;            //правильно
            _dictionary["1.1.7"] = DrawTask_1_1_6_and_7;            //правильно
            _dictionary["1.1.8"] = DrawTask_1_1_8_and_9;            //правильно
            _dictionary["1.1.9"] = DrawTask_1_1_8_and_9;            //правильно
            _dictionary["1.1.10"] = DrawTask_1_1_10;                //правильно
            _contextdictionary["1.1.11"] = DrawTask_1_1_11_and_12;         //правильно
            _contextdictionary["1.1.12"] = DrawTask_1_1_11_and_12;         //правильно
            // 1.2 "четырехугольники"
            _dictionary["1.2.1"] = DrawTask_1_2_1;                  //правильно
            _contextdictionary["1.2.2"] = DrawTask_1_2_2;
            _dictionary["1.2.3"] = DrawTask_1_2_3_and_4;            //правильно
            _dictionary["1.2.4"] = DrawTask_1_2_3_and_4;            //правильно
            _contextdictionary["1.2.5"] = DrawTask_1_2_5;                  //изменил значения в генераторе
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
            _dictionary["1.5.1"] = DrawTask_1_5_1;  //правильно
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
            _contextdictionary["1.6.1"] = DrawCircleTask("1.6.1");
            _contextdictionary["1.6.2"] = DrawCircleTask("1.6.2");
            _contextdictionary["1.6.3"] = DrawCircleTask("1.6.3");
            _contextdictionary["1.6.4"] = DrawCircleTask("1.6.4");
            _contextdictionary["1.6.5"] = DrawCircleTask("1.6.5");
            _contextdictionary["1.6.6"] = DrawCircleTask("1.6.6");
            _contextdictionary["1.6.7"] = DrawCircleTask("1.6.7");
            _contextdictionary["1.6.8"] = DrawCircleTask("1.6.8");
            _contextdictionary["1.6.9"] = DrawCircleTask("1.6.9");
            _contextdictionary["1.6.10"] = DrawCircleTask("1.6.10");
            _contextdictionary["1.6.11"] = DrawCircleTask("1.6.11");
            // 1.7 Вписанная окружность
            _contextdictionary["1.7.1"] = DrawCircleTask("1.7.1");
            _contextdictionary["1.7.2"] = DrawCircleTask("1.7.2");
            _contextdictionary["1.7.3"] = DrawCircleTask("1.7.3");
            _contextdictionary["1.7.4"] = DrawCircleTask("1.7.4");
            _contextdictionary["1.7.5"] = DrawCircleTask("1.7.5");
            // 1.8 Описанная окружность
            _contextdictionary["1.8.1"] = DrawCircleTask("1.8.1");
            _contextdictionary["1.8.2"] = DrawCircleTask("1.8.2");
            _contextdictionary["1.8.3"] = DrawCircleTask("1.8.3");
            _contextdictionary["1.8.4"] = DrawCircleTask("1.8.4");
            _contextdictionary["1.8.5"] = DrawCircleTask("1.8.5");
            _contextdictionary["1.8.6"] = DrawCircleTask("1.8.6");
            // 1.9 Расширенная теорема синусов
            _contextdictionary["1.9.1"] = DrawCircleTask("1.9.1");

            // ============================================================
            // Блок 3. Стереометрия          
            // 3.1 Параллелепипед
            _dictionary["3.1.1"] = (canvas, left, top, right, bottom) =>
                BoxTaskIllustration.Draw(canvas, new SKRect(left, top, right, bottom), "3.1.1");
            _dictionary["3.1.2"] = (canvas, left, top, right, bottom) =>
                BoxTaskIllustration.Draw(canvas, new SKRect(left, top, right, bottom), "3.1.2");
            _dictionary["3.1.3"] = (canvas, left, top, right, bottom) =>
                BoxTaskIllustration.Draw(canvas, new SKRect(left, top, right, bottom), "3.1.3");
            _contextdictionary["3.1.4"] = DrawPolyhedronTask("3.1.4");
            _contextdictionary["3.1.5"] = (canvas, left, top, right, bottom, inputData) =>
                BoxTaskIllustration.Draw(canvas, new SKRect(left, top, right, bottom), "3.1.5", inputData);
            _dictionary["3.1.6"] = (canvas, left, top, right, bottom) =>
                BoxTaskIllustration.Draw(canvas, new SKRect(left, top, right, bottom), "3.1.6");
            _dictionary["3.1.7"] = (canvas, left, top, right, bottom) =>
                BoxTaskIllustration.Draw(canvas, new SKRect(left, top, right, bottom), "3.1.7");
            _contextdictionary["3.1.8"] = DrawPolyhedronTask("3.1.8");
            _contextdictionary["3.1.9"] = (canvas, left, top, right, bottom, inputData) =>
                BoxTaskIllustration.Draw(canvas, new SKRect(left, top, right, bottom), "3.1.9", inputData);
            _dictionary["3.1.10"] = (canvas, left, top, right, bottom) =>
                BoxTaskIllustration.Draw(canvas, new SKRect(left, top, right, bottom), "3.1.10");
            _dictionary["3.1.11"] = (canvas, left, top, right, bottom) =>
                BoxTaskIllustration.Draw(canvas, new SKRect(left, top, right, bottom), "3.1.11");
            _dictionary["3.1.12"] = (canvas, left, top, right, bottom) =>
                BoxTaskIllustration.Draw(canvas, new SKRect(left, top, right, bottom), "3.1.12");
            // 3.2 Призма
            _dictionary["3.2.1"] = (canvas, left, top, right, bottom) =>
                PrismTaskIllustration.Draw(canvas, new SKRect(left, top, right, bottom), "3.2.1");
            _dictionary["3.2.2"] = (canvas, left, top, right, bottom) =>
                PrismTaskIllustration.Draw(canvas, new SKRect(left, top, right, bottom), "3.2.2");
            _dictionary["3.2.3"] = (canvas, left, top, right, bottom) =>
                PrismTaskIllustration.Draw(canvas, new SKRect(left, top, right, bottom), "3.2.3");
            _dictionary["3.2.4"] = (canvas, left, top, right, bottom) =>
                PrismTaskIllustration.Draw(canvas, new SKRect(left, top, right, bottom), "3.2.4");
            _dictionary["3.2.5"] = (canvas, left, top, right, bottom) =>
                PrismTaskIllustration.Draw(canvas, new SKRect(left, top, right, bottom), "3.2.5");
            _dictionary["3.2.6"] = (canvas, left, top, right, bottom) =>
                PrismTaskIllustration.Draw(canvas, new SKRect(left, top, right, bottom), "3.2.6");
            _dictionary["3.2.7"] = (canvas, left, top, right, bottom) =>
                PrismTaskIllustration.Draw(canvas, new SKRect(left, top, right, bottom), "3.2.7");
            _dictionary["3.2.8"] = (canvas, left, top, right, bottom) =>
                PrismTaskIllustration.Draw(canvas, new SKRect(left, top, right, bottom), "3.2.8");
            _dictionary["3.2.9"] = (canvas, left, top, right, bottom) =>
                PrismTaskIllustration.Draw(canvas, new SKRect(left, top, right, bottom), "3.2.9");
            _dictionary["3.2.10"] = (canvas, left, top, right, bottom) =>
                PrismTaskIllustration.Draw(canvas, new SKRect(left, top, right, bottom), "3.2.10");
            // 3.3 Пирамида
            _dictionary["3.3.1"] = (canvas, left, top, right, bottom) =>
                PyramidTaskIllustration.Draw(canvas, new SKRect(left, top, right, bottom), "3.3.1");
            _dictionary["3.3.2"] = (canvas, left, top, right, bottom) =>
                PyramidTaskIllustration.Draw(canvas, new SKRect(left, top, right, bottom), "3.3.2");
            _dictionary["3.3.3"] = (canvas, left, top, right, bottom) =>
                PyramidTaskIllustration.Draw(canvas, new SKRect(left, top, right, bottom), "3.3.3");
            _dictionary["3.3.4"] = (canvas, left, top, right, bottom) =>
                PyramidTaskIllustration.Draw(canvas, new SKRect(left, top, right, bottom), "3.3.4");
            _dictionary["3.3.5"] = (canvas, left, top, right, bottom) =>
                PyramidTaskIllustration.Draw(canvas, new SKRect(left, top, right, bottom), "3.3.5");
            _dictionary["3.3.6"] = (canvas, left, top, right, bottom) =>
                PyramidTaskIllustration.Draw(canvas, new SKRect(left, top, right, bottom), "3.3.6");
            _dictionary["3.3.7"] = (canvas, left, top, right, bottom) =>
                PyramidTaskIllustration.Draw(canvas, new SKRect(left, top, right, bottom), "3.3.7");
            _dictionary["3.3.8"] = (canvas, left, top, right, bottom) =>
                PyramidTaskIllustration.Draw(canvas, new SKRect(left, top, right, bottom), "3.3.8");
            _dictionary["3.3.9"] = (canvas, left, top, right, bottom) =>
                PyramidTaskIllustration.Draw(canvas, new SKRect(left, top, right, bottom), "3.3.9");
            _dictionary["3.3.10"] = (canvas, left, top, right, bottom) =>
                PyramidTaskIllustration.Draw(canvas, new SKRect(left, top, right, bottom), "3.3.10");
            _dictionary["3.3.11"] = (canvas, left, top, right, bottom) =>
                PyramidTaskIllustration.Draw(canvas, new SKRect(left, top, right, bottom), "3.3.11");
            _dictionary["3.3.12"] = (canvas, left, top, right, bottom) =>
                PyramidTaskIllustration.Draw(canvas, new SKRect(left, top, right, bottom), "3.3.12");
            // 3.4 Конус
            _dictionary["3.4.1"] = (canvas, left, top, right, bottom) =>
                ConeTaskIllustrationHelper.Draw(canvas, new SKRect(left, top, right, bottom), "3.4.1");
            _dictionary["3.4.2"] = (canvas, left, top, right, bottom) =>
                ConeTaskIllustrationHelper.Draw(canvas, new SKRect(left, top, right, bottom), "3.4.2");
            _dictionary["3.4.3"] = (canvas, left, top, right, bottom) =>
                ConeTaskIllustrationHelper.Draw(canvas, new SKRect(left, top, right, bottom), "3.4.3");
            _dictionary["3.4.4"] = (canvas, left, top, right, bottom) =>
                ConeTaskIllustrationHelper.Draw(canvas, new SKRect(left, top, right, bottom), "3.4.4");
            _dictionary["3.4.5"] = (canvas, left, top, right, bottom) =>
                ConeTaskIllustrationHelper.Draw(canvas, new SKRect(left, top, right, bottom), "3.4.5");
            _dictionary["3.4.6"] = (canvas, left, top, right, bottom) =>
                ConeTaskIllustrationHelper.Draw(canvas, new SKRect(left, top, right, bottom), "3.4.6");
            _dictionary["3.4.7"] = (canvas, left, top, right, bottom) =>
                ConeTaskIllustrationHelper.Draw(canvas, new SKRect(left, top, right, bottom), "3.4.7");
            _dictionary["3.4.8"] = (canvas, left, top, right, bottom) =>
                ConeTaskIllustrationHelper.Draw(canvas, new SKRect(left, top, right, bottom), "3.4.8");
            _dictionary["3.4.9"] = (canvas, left, top, right, bottom) =>
                ConeTaskIllustrationHelper.Draw(canvas, new SKRect(left, top, right, bottom), "3.4.9");
            _dictionary["3.4.10"] = (canvas, left, top, right, bottom) =>
                ConeTaskIllustrationHelper.Draw(canvas, new SKRect(left, top, right, bottom), "3.4.10");
            _dictionary["3.4.11"] = (canvas, left, top, right, bottom) =>
                ConeTaskIllustrationHelper.Draw(canvas, new SKRect(left, top, right, bottom), "3.4.11");
            _dictionary["3.4.12"] = (canvas, left, top, right, bottom) =>
                ConeTaskIllustrationHelper.Draw(canvas, new SKRect(left, top, right, bottom), "3.4.12");
            // 3.5 Цилиндр
            _dictionary["3.5.1"] = (canvas, left, top, right, bottom) =>
                CylinderTaskIllustrationHelper.Draw(canvas, new SKRect(left, top, right, bottom), "3.5.1");
            _dictionary["3.5.2"] = (canvas, left, top, right, bottom) =>
                CylinderTaskIllustrationHelper.Draw(canvas, new SKRect(left, top, right, bottom), "3.5.2");
            _dictionary["3.5.3"] = (canvas, left, top, right, bottom) =>
                CylinderTaskIllustrationHelper.Draw(canvas, new SKRect(left, top, right, bottom), "3.5.3");
            _dictionary["3.5.4"] = (canvas, left, top, right, bottom) =>
                CylinderTaskIllustrationHelper.Draw(canvas, new SKRect(left, top, right, bottom), "3.5.4");
            _dictionary["3.5.5"] = (canvas, left, top, right, bottom) =>
                CylinderTaskIllustrationHelper.Draw(canvas, new SKRect(left, top, right, bottom), "3.5.5");
            _dictionary["3.5.6"] = (canvas, left, top, right, bottom) =>
                CylinderTaskIllustrationHelper.Draw(canvas, new SKRect(left, top, right, bottom), "3.5.6");
            _dictionary["3.5.7"] = (canvas, left, top, right, bottom) =>
                CylinderTaskIllustrationHelper.Draw(canvas, new SKRect(left, top, right, bottom), "3.5.7");
            _dictionary["3.5.8"] = (canvas, left, top, right, bottom) =>
                CylinderTaskIllustrationHelper.Draw(canvas, new SKRect(left, top, right, bottom), "3.5.8");
            // 3.6 Шар
            _dictionary["3.6.1"] = (canvas, left, top, right, bottom) =>
                SphereTaskIllustration.Draw(canvas, new SKRect(left, top, right, bottom), "3.6.1");
            _dictionary["3.6.2"] = (canvas, left, top, right, bottom) =>
                SphereTaskIllustration.Draw(canvas, new SKRect(left, top, right, bottom), "3.6.2");
            _dictionary["3.6.3"] = (canvas, left, top, right, bottom) =>
                SphereTaskIllustration.Draw(canvas, new SKRect(left, top, right, bottom), "3.6.3");
            _dictionary["3.6.4"] = (canvas, left, top, right, bottom) =>
                SphereTaskIllustration.Draw(canvas, new SKRect(left, top, right, bottom), "3.6.4");
            // 3.7 Вписанный и описанный цилиндр
            _dictionary["3.7.1"] = DrawTask_3_7_for_1_and_2;        //правильно
            _dictionary["3.7.2"] = DrawTask_3_7_for_1_and_2;        //правильно
            _dictionary["3.7.3"] = DrawTask_3_7_3;                  //правильно
            _dictionary["3.7.4"] = (canvas, left, top, right, bottom) =>
                CylinderTaskIllustrationHelper.Draw(canvas, new SKRect(left, top, right, bottom), "3.7.4");
            _dictionary["3.7.5"] = DrawTask_3_7_for_5_and_6;         //правильно
            _dictionary["3.7.6"] = DrawTask_3_7_for_5_and_6;         //правильно
            _dictionary["3.7.7"] = DrawTask_3_7_for_7_and_8;         //правильно
            _dictionary["3.7.8"] = DrawTask_3_7_for_7_and_8;         //правильно
            // 3.8 Вписанная и описанная сфера
            _dictionary["3.8.1"] = (canvas, left, top, right, bottom) =>
                SphereTaskIllustration.Draw(canvas, new SKRect(left, top, right, bottom), "3.8.1");
            _dictionary["3.8.2"] = (canvas, left, top, right, bottom) =>
                SphereTaskIllustration.Draw(canvas, new SKRect(left, top, right, bottom), "3.8.2");
            _dictionary["3.8.3"] = (canvas, left, top, right, bottom) =>
                SphereTaskIllustration.Draw(canvas, new SKRect(left, top, right, bottom), "3.8.3");
            _dictionary["3.8.4"] = DrawTask_3_8_for_4_to_7;         //правильно
            _dictionary["3.8.5"] = DrawTask_3_8_for_4_to_7;         //правильно
            _dictionary["3.8.6"] = DrawTask_3_8_for_4_to_7;         //правильно
            _dictionary["3.8.7"] = DrawTask_3_8_for_4_to_7;         //правильно
            _dictionary["3.8.8"] = DrawTask_3_8_for_8_to_11;        //правильно
            _dictionary["3.8.9"] = DrawTask_3_8_for_8_to_11;        //правильно
            _dictionary["3.8.10"] = DrawTask_3_8_for_8_to_11;       //правильно
            _dictionary["3.8.11"] = DrawTask_3_8_for_8_to_11;       //правильно
        }
        private DrawActionWithContext DrawCircleTask(string taskId) =>
            (canvas, left, top, right, bottom, inputData) =>
            {
                if (inputData.Length == 0)
                    DrawStub(canvas, left, top, right, bottom);
                else
                    CircleIllustration.Draw(canvas, new SKRect(left, top, right, bottom),
                        new TaskData { ID = taskId, InputData = inputData });
            };

        private DrawActionWithContext DrawPolyhedronTask(string taskId) =>
            (canvas, left, top, right, bottom, inputData) =>
            {
                if (inputData.Length == 0)
                    DrawStub(canvas, left, top, right, bottom);
                else
                    PolyhedronIllustration.Draw(canvas, new SKRect(left, top, right, bottom),
                        new TaskData { ID = taskId, InputData = inputData });
            };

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
        private void DrawTask_1_5_1(SKCanvas canvas, float left, float top, float right, float bottom)     
        {
            using var helper = new TriangleHelper();
            using var markers = new AnglesMarkersHelper();
            helper.RavnobedrennyWithExternalAngle(canvas, left, top, right, bottom, markers: markers);
        }  
        private DrawActionWithContext DrawIsoscelesTask(string taskId) =>
            (canvas, left, top, right, bottom, inputData) =>
            {
                float given = inputData.Length > 0 && int.TryParse(inputData[0], out int value)
                    ? value
                    : taskId == "1.1.3" ? 120 : 60;
                float apexAngle = taskId switch
                {
                    "1.1.1" => 180 - 2 * given,
                    "1.1.3" => 2 * given - 180,
                    _ => given
                };
                DrawIsoscelesTriangle(canvas, left, top, right, bottom, apexAngle,
                    extendBase: taskId is "1.1.3" or "1.1.4");
            };

        private static void DrawIsoscelesTriangle(SKCanvas canvas, float left, float top, float right, float bottom,
            float apexAngle, bool extendBase = false)
        {
            using var helper = new TriangleHelper();
            using var markers = new AnglesMarkersHelper();
            var area = helper.GetArea(left, top, right, bottom);
            if (!area.IsValid) return;

            float tangent = MathF.Tan(apexAngle * MathF.PI / 360);
            float halfBase = MathF.Min(area.W / (extendBase ? 2.5f : 2), area.H * tangent);
            float height = halfBase / tangent;
            float extension = extendBase ? halfBase / 2 : 0;
            float x = (area.Left + area.Right - extension) / 2;
            float y = (area.Top + area.Bottom + height) / 2;
            var A = new SKPoint(x - halfBase, y);
            var B = new SKPoint(x + halfBase, y);
            var C = new SKPoint(x, y - height);

            if (extendBase)
                helper.DrawTriangleWithLabelBelowB(canvas, A, B, C);
            else
                helper.DrawFigure(canvas, A, B, C);
            markers.DrawSegmentTicks(canvas, A, C);
            markers.DrawSegmentTicks(canvas, B, C);
            if (extendBase)
            {
                var D = new SKPoint(B.X + extension, y);
                canvas.DrawLine(B, D, helper._strokePaint);
                helper.DrawVertexLabel(canvas, D, "D", helper.GetCentroid([A, B, C]));
            }
        }
        private void DrawTask_1_1_5(SKCanvas canvas, float left, float top, float right, float bottom)     
        {
            using var helper = new TriangleHelper();
            using var markers = new AnglesMarkersHelper();
            SKPoint[]? pt = helper.Pryamougolny(canvas, left, top, right, bottom, markers);
            SKPoint[] from_C_orientation = { pt[2], pt[0], pt[1] };
            helper.DrawMedian(canvas, from_C_orientation, "D");
        } 
        private void DrawTask_1_1_6_and_7(SKCanvas canvas, float left, float top, float right, float bottom)     
        {
            using var helper = new TriangleHelper();
            using var markers = new AnglesMarkersHelper();
            SKPoint[]? pt = helper.Pryamougolny(canvas, left, top, right, bottom, markers);
            SKPoint[] from_C_orientation = { pt[2], pt[0], pt[1] };
            helper.DrawBisector(canvas, from_C_orientation, "D");
            SKPoint D = helper.BisectorIntersection(pt[2], pt[0], pt[1]);
            markers.DrawAngleArc(canvas, pt[2], pt[0], D, radius: 12);
            markers.DrawAngleArc(canvas, pt[2], D, pt[1], radius: 17);
            helper.DrawMedian(canvas, from_C_orientation, "M");
        }
        private void DrawTask_1_1_8_and_9(SKCanvas canvas, float left, float top, float right, float bottom)     
        {
            using var helper = new TriangleHelper();
            using var markers = new AnglesMarkersHelper();
            SKPoint[]? pt = helper.Pryamougolny(canvas, left, top, right, bottom, markers);
            SKPoint[] from_C_orientation = { pt[2], pt[0], pt[1] };
            helper.DrawBisector(canvas, from_C_orientation, "D");
            SKPoint D = helper.BisectorIntersection(pt[2], pt[0], pt[1]);
            markers.DrawAngleArc(canvas, pt[2], pt[0], D, radius: 12);
            markers.DrawAngleArc(canvas, pt[2], D, pt[1], radius: 17);
            helper.DrawHeight(canvas, from_C_orientation, "H", markers: markers);
        }
        private void DrawTask_1_1_10(SKCanvas canvas, float left, float top, float right, float bottom)     
        {
            using var helper = new TriangleHelper();
            using var markers = new AnglesMarkersHelper();
            SKPoint[]? pt = helper.Pryamougolny(canvas, left, top, right, bottom, markers);
            SKPoint[] from_C_orientation = { pt[2], pt[0], pt[1] };
            helper.DrawMedian(canvas, from_C_orientation, "M");
            helper.DrawHeight(canvas, from_C_orientation, "H", markers: markers);
        }
        private void DrawTask_1_1_11_and_12(SKCanvas canvas, float left, float top, float right, float bottom,
            string[] inputData)
        {
            using var helper = new TriangleHelper();
            using var markers = new AnglesMarkersHelper();
            var area = helper.GetArea(left, top, right, bottom);
            if (!area.IsValid) return;

            const float radians = MathF.PI / 180;
            float angleC = inputData.Length >= 2 ? (float)Parser.ParseTrig(inputData[0]) : 60;
            float angleA = inputData.Length >= 2 ? 2 * (float)Parser.ParseTrig(inputData[1]) : 60;
            float angleB = 180 - angleC - angleA;
            float ac = MathF.Sin(angleB * radians) / MathF.Sin(angleA * radians);
            var apex = new SKPoint(ac * MathF.Cos(angleC * radians), -ac * MathF.Sin(angleC * radians));
            float minX = MathF.Min(0, apex.X);
            float maxX = MathF.Max(1, apex.X);
            float scale = MathF.Min(area.W / (maxX - minX), area.H / -apex.Y);
            var C = new SKPoint((area.Left + area.Right - (minX + maxX) * scale) / 2,
                (area.Top + area.Bottom - apex.Y * scale) / 2);
            var A = new SKPoint(C.X + apex.X * scale, C.Y + apex.Y * scale);
            var B = new SKPoint(C.X + scale, C.Y);
            helper.DrawFigure(canvas, A, B, C);
            helper.DrawBisector(canvas, [A, B, C], "D");
            SKPoint D = helper.BisectorIntersection(A, B, C);
            float arcRadius = MathF.Min(12, (D - A).Length * 0.45f);
            markers.DrawAngleArc(canvas, A, B, D, radius: arcRadius);
            markers.DrawAngleArc(canvas, A, D, C, radius: arcRadius * 1.4f);
        }
        private void DrawTask_1_2_1(SKCanvas canvas, float left, float top, float right, float bottom)
        {
            using var helper = new TriangleHelper();
            using var markers = new AnglesMarkersHelper();
            SKPoint[]? pts = helper.Ostrougolny(canvas, left, top, right, bottom);
            SKPoint A = pts[0], B = pts[1], C = pts[2];
            SKPoint[] fromB = { B, A, C };
            helper.DrawHeight(canvas, fromB, "D", markers: markers);
            SKPoint[] fromC = { C, A, B };
            helper.DrawHeight(canvas, fromC, "E", markers: markers);
            SKPoint D = helper.ProjectPointOnLine(B, A, C);
            SKPoint E = helper.ProjectPointOnLine(C, A, B);
            SKPoint? O = helper.GetLinesIntersection(B, D, C, E);
            if (O is { } center)
            {
                markers.DrawAngleArc(canvas, center, D, E, radius: MathF.Min(10, MathF.Min((D - center).Length, (E - center).Length) * 0.7f));
                helper.DrawIntersectionPoint(canvas, center, "O", offsetX: -5f, offsetY: -10f);
            }
        }
        private void DrawTask_1_2_2(SKCanvas canvas, float left, float top, float right, float bottom, string[] inputData)
        {
            using var helper = new TriangleHelper();
            using var markers = new AnglesMarkersHelper();
            var area = helper.GetArea(left, top, right, bottom);
            if (!area.IsValid) return;

            float degrees = inputData.Length > 0 && int.TryParse(inputData[0], out int givenAngle)
                && givenAngle is > 0 and < 180 ? givenAngle : 65;
            float radians = degrees * MathF.PI / 180;
            var apex = new SKPoint(0.78f * MathF.Cos(radians), -0.78f * MathF.Sin(radians));
            float minX = MathF.Min(0, apex.X);
            float scale = MathF.Min(area.W / (1 - minX), area.H / -apex.Y);
            var C = new SKPoint((area.Left + area.Right - (1 + minX) * scale) / 2,
                (area.Top + area.Bottom - apex.Y * scale) / 2);
            var A = new SKPoint(C.X + apex.X * scale, C.Y + apex.Y * scale);
            var B = new SKPoint(C.X + scale, C.Y);
            helper.DrawFigure(canvas, A, B, C);
            SKPoint[] fromA = { A, B, C };
            helper.DrawBisector(canvas, fromA, "D");
            SKPoint[] fromB = { B, A, C };
            helper.DrawBisector(canvas, fromB, "E");
            SKPoint D = helper.BisectorIntersection(A, B, C);
            SKPoint E = helper.BisectorIntersection(B, A, C);
            SKPoint? O = helper.GetLinesIntersection(A, D, B, E);
            markers.DrawAngleArc(canvas, A, B, D, arcCount: 2, radius: 10, spacing: 3);
            markers.DrawAngleArc(canvas, A, D, C, arcCount: 2, radius: 17, spacing: 3);
            markers.DrawAngleArc(canvas, B, A, E, arcCount: 3, radius: 10, spacing: 3);
            markers.DrawAngleArc(canvas, B, E, C, arcCount: 3, radius: 20, spacing: 3);
            if (O is { } center)
            {
                markers.DrawAngleArc(canvas, center, A, B, radius: 8);
                helper.DrawIntersectionPoint(canvas, center, "O", offsetX: 2, offsetY: -12);
            }
        }
        private void DrawTask_1_2_3_and_4(SKCanvas canvas, float left, float top, float right, float bottom)
        {
            using var helper = new FourAngleHelper();
            helper.Parallelogram(canvas, left, top, right, bottom);
        }
        private void DrawTask_1_2_5(SKCanvas canvas, float left, float top, float right, float bottom,
            string[] inputData)
        {
            using var helper = new FourAngleHelper();
            using var markers = new AnglesMarkersHelper();
            var area = helper.GetArea(left, top, right, bottom);
            if (!area.IsValid) return;

            float angleA = inputData.Length > 0 ? (float)Parser.ParseTrig(inputData[0]) : 60;
            float tangent = MathF.Tan(angleA * MathF.PI / 360);
            float halfHeight = MathF.Min(area.H / 2, area.W / (2 * tangent));
            float halfWidth = halfHeight * tangent;
            float x = (area.Left + area.Right) / 2;
            float y = (area.Top + area.Bottom) / 2;
            var A = new SKPoint(x, y - halfHeight);
            var B = new SKPoint(x + halfWidth, y);
            var C = new SKPoint(x, y + halfHeight);
            var D = new SKPoint(x - halfWidth, y);

            helper.DrawFigure(canvas, A, B, C, D);
            canvas.DrawLine(B, D, helper._strokePaint);
            markers.DrawAngleArc(canvas, D, B, C, radius: MathF.Min(12, halfWidth));
        }
        private void DrawTask_1_3_1(SKCanvas canvas, float left, float top, float right, float bottom)
        {
            using var helper = new FourAngleHelper();
            using var markers = new AnglesMarkersHelper();
            SKPoint[]? r = helper.Parallelogram(canvas, left, top, right, bottom);
            helper.Draw_two_heights_for_parallelogram(canvas, r, vertexIndex: 1, sideStartIndex: 3, markers: markers);
            helper.Draw_two_heights_for_parallelogram(canvas, r, vertexIndex: 1, sideStartIndex: 2, markers: markers);
        }
        private void DrawTask_1_3_2_and_3(SKCanvas canvas, float left, float top, float right, float bottom)
        {
            using var helper = new FourAngleHelper();
            using var markers = new AnglesMarkersHelper();
            SKPoint[]? r = helper.Parallelogram(canvas, left, top, right, bottom);
            helper.Draw_to_midlle_another_side_for_parallelogram(canvas, r, vertexIndex: 0, sideStartIndex: 2, "F", markers: markers);
        }
        private void DrawTask_1_3_4(SKCanvas canvas, float left, float top, float right, float bottom)
        {
            using var helper = new TriangleHelper();
            using var markers = new AnglesMarkersHelper();
            SKPoint[]? pts = helper.Ostrougolny(canvas, left, top, right, bottom);
            SKPoint A = pts[0], B = pts[1], C = pts[2];
            SKPoint[] fromA = { A, B, C };
            helper.DrawHeight(canvas, fromA, "H₁", markers: markers);
            SKPoint[] fromB = { B, A, C };
            helper.DrawHeight(canvas, fromB, "H₂", markers: markers);
        }
        private void DrawTask_1_3_5(SKCanvas canvas, float left, float top, float right, float bottom) =>
            DrawIsoscelesTriangle(canvas, left, top, right, bottom, 30);
        private void DrawTask_1_3_6(SKCanvas canvas, float left, float top, float right, float bottom)
        {
            using var helper = new TriangleHelper();
            using var markers = new AnglesMarkersHelper();
            SKPoint[]? pts = helper.Ravnostoronny(canvas, left, top, right, bottom);
            SKPoint[] fromC = { pts[2], pts[0], pts[1] };
            helper.DrawHeight(canvas, fromC, "H", markers: markers);
        }
        private void DrawTask_1_4_1_and_2_and_3(SKCanvas canvas, float left, float top, float right, float bottom)     
        {
            using var helper = new TriangleHelper();
            using var markers = new AnglesMarkersHelper();
            var area = helper.GetArea(left, top, right, bottom);
            if (!area.IsValid) return;

            var A = new SKPoint(area.Left, area.Bottom);
            var B = new SKPoint(area.Right, area.Bottom);
            var C = new SKPoint(area.Left + area.W * 0.65f, area.Top);
            helper.DrawFigure(canvas, A, B, C);
            helper.DrawMidline(canvas, [A, B, C], parallelSideIndex: 2, "D", "E", markers);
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
            using var markers = new AnglesMarkersHelper();
            SKPoint[]? pts = helper.Pryamougolny(canvas, left, top, right, bottom, markers);
        }
        public void DrawTask_1_5_7(SKCanvas canvas, float left, float top, float right, float bottom)     
        {
            using var helper = new TriangleHelper();
            using var markers = new AnglesMarkersHelper();
            SKPoint[]? pts = helper.RavnobedrennyWithExternalAngle(canvas, left, top, right, bottom, markers: markers);
            SKPoint[] fromC = { pts[2], pts[0], pts[1] };
            helper.DrawHeight(canvas, fromC, "H", markers: markers);
        }
        private void DrawTask_1_5_8(SKCanvas canvas, float left, float top, float right, float bottom)
        {
            using var helper = new TriangleHelper();
            using var markers = new AnglesMarkersHelper();
            SKPoint[]? pts = helper.RavnobedrennyWithExternalAngle(canvas, left, top, right, bottom, markers: markers);
            SKPoint[] fromA = { pts[0], pts[1], pts[2] };
            helper.DrawHeight(canvas, fromA, "H", markers: markers);
        }
        private void DrawTask_1_5_9(SKCanvas canvas, float left, float top, float right, float bottom)
        {
            using var helper = new TriangleHelper();
            using var markers = new AnglesMarkersHelper();
            SKPoint[]? pts = helper.RavnobedrennyWithExternalAngle(canvas, left, top, right, bottom, markers: markers);
            helper.DrawHeight(canvas, pts, "H", markers: markers);
        }
        private void DrawTask_1_5_10(SKCanvas canvas, float left, float top, float right, float bottom)
        {
            using var helper = new TriangleHelper();
            using var markers = new AnglesMarkersHelper();
            SKPoint[]? pts = helper.RavnobedrennyWithExternalAngle(canvas, left, top, right, bottom, markers: markers);
            SKPoint[] fromB = { pts[1], pts[0], pts[2] };
            helper.DrawHeight(canvas, fromB, "H", markers: markers);
        }  
        private void DrawTask_3_7_for_1_and_2(SKCanvas canvas, float left, float top, float right, float bottom)
        {
            using var helper = new OneFigureInAnotherHelper();
            helper.DrawCylindrInBox(canvas, left, top, right, bottom, 0.13f, heightEqualsRadius: true);
        }
        private void DrawTask_3_7_3(SKCanvas canvas, float left, float top, float right, float bottom)
        {
            using var helper = new OneFigureInAnotherHelper();
            helper.DrawCylindrInBox(canvas, left, top, right, bottom, 0.13f);
        }
        private void DrawTask_3_7_for_5_and_6(SKCanvas canvas, float left, float top, float right, float bottom)
        {
            using var helper = new OneFigureInAnotherHelper();
            helper.DrawCylindrInConus(canvas, left, top, right, bottom);
        }
        private void DrawTask_3_7_for_7_and_8(SKCanvas canvas, float left, float top, float right, float bottom)
        {
            using var helper = new OneFigureInAnotherHelper();
            helper.DrawCylindrInConus(canvas, left, top, right, bottom, heightToRadius: 1f);
        }
        private void DrawTask_3_8_for_4_to_7(SKCanvas canvas, float left, float top, float right, float bottom)
        {
            using var helper = new OneFigureInAnotherHelper();
            helper.DrawCylindrInSphera(canvas, left, top, right, bottom);
        }
        private void DrawTask_3_8_for_8_to_11(SKCanvas canvas, float left, float top, float right, float bottom)
        {
            using var helper = new OneFigureInAnotherHelper();
            helper.DrawSpheraInConus(canvas, left, top, right, bottom);
        }
    }
}