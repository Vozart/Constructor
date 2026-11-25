using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SkiaSharp;
using System.Diagnostics;

namespace Converter
{
    internal class Program
    {
<<<<<<< HEAD
        TriangleHelperTester();
        TriangleWithSomeoneElseHelperTester();
        TriangleTypesAllBonuses();
        TestIntersections();
        RBWithWneshTester();
        TestMidlines();
        FourAngleTester();
        string[] filesToOpen = new[]
=======
        public enum LineType { Median, Bisector, Height }
        static void Main(string[] args)
>>>>>>> 99eac1237df970815141a99bc8ef319e5d917146
        {
            TriangleHelperTester();
            TriangleWithSomeoneElseHelperTester();
            TriangleTypesAllBonuses();
            TestIntersections();
            RBWithWneshTester();
            TestMidlines();
            AnglesMarkersTester();
            AnglesBetweenLinesTester();
            string[] filesToOpen = new[]
            {
            "ski_triangles.pdf",
            "ski_triangles_wse.pdf",
            "ski_triangles_all.pdf",
            "ski_intersections_test.pdf",
            "ski_rb_external_angles.pdf",
            "ski_midlines_test.pdf",
<<<<<<< HEAD
            "ski_four_angles_test.pdf"
        };
        foreach (var file in filesToOpen) Process.Start(new ProcessStartInfo(file) { UseShellExecute = true });
    }
    public static void FourAngleTester()
{
    // размер страницы A4 в пунктах
    const float pageWidth = 595;
    const float pageHeight = 842;
    // отступы от краёв страницы и промежуток между ячейками
    const float margin = 50;
    const float gap = 50;
    // границы полезной площади
    float areaLeft = margin;
    float areaTop = margin;
    float areaRight = pageWidth - margin;
    float areaBottom = pageHeight - margin;
    // сетка 2 столбца, 2 строки
    float cellW = (areaRight - areaLeft - gap) / 2f;
    float cellH = (areaBottom - areaTop - gap) / 2f;
    // левые и правые границы столбцов
    float col1Left = areaLeft;
    float col1Right = col1Left + cellW;
    float col2Left = col1Right + gap;
    float col2Right = areaRight;
    // верхние и нижние границы строк
    float row1Top = areaTop;
    float row1Bottom = row1Top + cellH;
    float row2Top = row1Bottom + gap;
    float row2Bottom = areaBottom;

    using (var document = SKDocument.CreatePdf("ski_four_angles_test.pdf"))
    {
        // Параллелограмм с высотами и точкой F, и обычный Ромб
        using (var canvas = document.BeginPage(pageWidth, pageHeight))
        {
            canvas.Clear(SKColors.White);
            using (var helper = new FourAngleHelper())
            {
                // 1. Параллелограмм (Высоты и точка F)
                SKPoint[]? ptsPar = helper.Parallelogram(canvas, col1Left, row1Top, col1Right, row1Bottom);
                if (ptsPar != null)
                {
                    // Задача 1.3.2: Отрезок к середине стороны CD (индекс 2). Отрезок из A (индекс 0).
                    helper.Draw_to_midlle_another_side_for_parallelogram(canvas, ptsPar, vertexIndex: 0, sideStartIndex: 2, "F");

                    // Задача 1.3.1: Опускаем высоту из B (индекс 1) на AD (индекс 3) и на CD (индекс 2).
                    helper.Draw_two_heights_for_parallelogram(canvas, ptsPar, vertexIndex: 1, sideStartIndex: 3);
                    helper.Draw_two_heights_for_parallelogram(canvas, ptsPar, vertexIndex: 1, sideStartIndex: 2);
                }
                // 2. Ромб (просто фигура)
                SKPoint[]? ptsRhomb = helper.Rhomb(canvas, col2Left, row1Top, col2Right, row1Bottom);
                if (ptsRhomb != null)
                {
                    // Если нужны диагонали, можно раскомментировать:
                    // helper.DrawDiagonals(canvas, ptsRhomb, "O");
                }
                // 3. Трапеция (базовая фигура)
                helper.Trapezia(canvas, col1Left, row2Top, col1Right, row2Bottom);
            }
            document.EndPage();
        }
        //  Специфический тест трапеции (диагональ и средняя линия)
        using (var canvas = document.BeginPage(pageWidth, pageHeight))
        {
            canvas.Clear(SKColors.White);
            using (var helper = new FourAngleHelper())
            {
                // Трапеция для задачи 1.4.4
                SKPoint[]? ptsTrap = helper.Trapezia(canvas, margin, margin, pageWidth - margin, pageHeight / 2);
                if (ptsTrap != null)
                {
                    // Проводим диагональ из левой нижней вершины (индекс 3)
                    // и автоматически строим среднюю линию с пересечением "O"
                    helper.Draw_diagonal_and_midline_for_trapezia(canvas, ptsTrap, diagStartIndex: 3, "O");
                }
            }
            document.EndPage();
        }
        document.Close();
    }
}
    public static void TestMidlines()
{
    const float pageWidth = 595;
    const float pageHeight = 842;
    const float margin = 50;
    const float gap = 50;
    float areaLeft = margin;
    float areaTop = margin;
    float areaRight = pageWidth - margin;
    float areaBottom = pageHeight - margin;
    // Сетка 2 столбца, 2 строки
    float cellW = (areaRight - areaLeft - gap) / 2f;
    float cellH = (areaBottom - areaTop - gap) / 2f;
    float col1Left = areaLeft;
    float col1Right = col1Left + cellW;
    float col2Left = col1Right + gap;
    float col2Right = areaRight;
    float row1Top = areaTop;
    float row1Bottom = row1Top + cellH;
    float row2Top = row1Bottom + gap;
    float row2Bottom = areaBottom;
    using (var document = SKDocument.CreatePdf("ski_midlines_test.pdf"))
    {
        // СТРАНИЦА 1: Равносторонний и Прямоугольный
        using (var canvas = document.BeginPage(pageWidth, pageHeight))
        {
            canvas.Clear(SKColors.White);
            using (var helper = new TriangleHelper())
            {
                // === 1. Равносторонний ===
                SKPoint[]? pts1 = helper.Ravnostoronny(canvas, col1Left, row1Top, col1Right, row1Bottom);
                if (pts1 != null)
                {
                    // Средняя линия параллельна AB
                    helper.DrawMidline(canvas, pts1, 2, "D1", "E1");
                    // Средняя линия параллельна BC
                    helper.DrawMidline(canvas, pts1, 0, "D2", "E2");
                    // Средняя линия параллельна AC
                    helper.DrawMidline(canvas, pts1, 1, "D3", "E3");
                }
                // === 2. Прямоугольный ===
                SKPoint[]? pts2 = helper.Pryamougolny(canvas, col2Left, row1Top, col2Right, row1Bottom);
                if (pts2 != null)
                {
                    // В Pryamougolny: A=верх-лево, B=низ-право, C=низ-лево (прямой угол в C)
                    // Параллельна гипотенузе AB (индекс 2)
                    helper.DrawMidline(canvas, pts2, 2, "D1", "E1");
                    // Параллельна катету BC (индекс 0)
                    helper.DrawMidline(canvas, pts2, 0, "D2", "E2");
                    // Параллельна катету AC (индекс 1)
                    helper.DrawMidline(canvas, pts2, 1, "D3", "E3");
                }
            }
            document.EndPage();
=======
            "ski_angles_markers.pdf",
            "ski_angles_between_lines.pdf",
        };
            foreach (var file in filesToOpen) Process.Start(new ProcessStartInfo(file) { UseShellExecute = true });
>>>>>>> 99eac1237df970815141a99bc8ef319e5d917146
        }
        public static void TestMidlines()
        {
            const float pageWidth = 595;
            const float pageHeight = 842;
            const float margin = 50;
            const float gap = 50;
            float areaLeft = margin;
            float areaTop = margin;
            float areaRight = pageWidth - margin;
            float areaBottom = pageHeight - margin;
            // Сетка 2 столбца, 2 строки
            float cellW = (areaRight - areaLeft - gap) / 2f;
            float cellH = (areaBottom - areaTop - gap) / 2f;
            float col1Left = areaLeft;
            float col1Right = col1Left + cellW;
            float col2Left = col1Right + gap;
            float col2Right = areaRight;
            float row1Top = areaTop;
            float row1Bottom = row1Top + cellH;
            float row2Top = row1Bottom + gap;
            float row2Bottom = areaBottom;
            using (var document = SKDocument.CreatePdf("ski_midlines_test.pdf"))
            {
<<<<<<< HEAD
                // === 3. Остроугольный ===
                SKPoint[]? pts3 = helper.Ostrougolny(canvas, col1Left, row2Top, col1Right, row2Bottom);
                if (pts3 != null)
=======
                // СТРАНИЦА 1: Равносторонний и Прямоугольный
                using (var canvas = document.BeginPage(pageWidth, pageHeight))
>>>>>>> 99eac1237df970815141a99bc8ef319e5d917146
                {
                    canvas.Clear(SKColors.White);
                    using (var helper = new TriangleHelper())
                    {
                        // === 1. Равносторонний ===
                        SKPoint[] pts1 = helper.Ravnostoronny(canvas, col1Left, row1Top, col1Right, row1Bottom);
                        if (pts1 != null)
                        {
                            // Средняя линия параллельна AB
                            helper.DrawMidline(canvas, pts1, 2, "D1", "E1");
                            // Средняя линия параллельна BC
                            helper.DrawMidline(canvas, pts1, 0, "D2", "E2");
                            // Средняя линия параллельна AC
                            helper.DrawMidline(canvas, pts1, 1, "D3", "E3");
                        }
                        // === 2. Прямоугольный ===
                        SKPoint[] pts2 = helper.Pryamougolny(canvas, col2Left, row1Top, col2Right, row1Bottom);
                        if (pts2 != null)
                        {
                            // В Pryamougolny: A=верх-лево, B=низ-право, C=низ-лево (прямой угол в C)
                            // Параллельна гипотенузе AB (индекс 2)
                            helper.DrawMidline(canvas, pts2, 2, "D1", "E1");
                            // Параллельна катету BC (индекс 0)
                            helper.DrawMidline(canvas, pts2, 0, "D2", "E2");
                            // Параллельна катету AC (индекс 1)
                            helper.DrawMidline(canvas, pts2, 1, "D3", "E3");
                        }
                    }
                    document.EndPage();
                }
<<<<<<< HEAD
                // === 4. Тупоугольный ===
                SKPoint[]? pts4 = helper.Tupougolny(canvas, col2Left, row2Top, col2Right, row2Bottom);
                if (pts4 != null)
=======
                // СТРАНИЦА 2: Остроугольный и Тупоугольный
                using (var canvas = document.BeginPage(pageWidth, pageHeight))
>>>>>>> 99eac1237df970815141a99bc8ef319e5d917146
                {
                    canvas.Clear(SKColors.White);
                    using (var helper = new TriangleHelper())
                    {
                        // === 3. Остроугольный ===
                        SKPoint[] pts3 = helper.Ostrougolny(canvas, col1Left, row2Top, col1Right, row2Bottom);
                        if (pts3 != null)
                        {
                            helper.DrawMidline(canvas, pts3, 2, "D1", "E1");
                            helper.DrawMidline(canvas, pts3, 0, "D2", "E2");
                            helper.DrawMidline(canvas, pts3, 1, "D3", "E3");
                        }
                        // === 4. Тупоугольный ===
                        SKPoint[] pts4 = helper.Tupougolny(canvas, col2Left, row2Top, col2Right, row2Bottom);
                        if (pts4 != null)
                        {
                            helper.DrawMidline(canvas, pts4, 2, "D1", "E1");
                            helper.DrawMidline(canvas, pts4, 0, "D2", "E2");
                            helper.DrawMidline(canvas, pts4, 1, "D3", "E3");
                        }
                    }
                    document.EndPage();
                }
                document.Close();
            }
        }
        public static void TestIntersections()
        {
            const float pageWidth = 595;
            const float pageHeight = 842;
            const float margin = 40;
            const float gap = 40;
            // Сетка 1 столбец, 3 строки
            float cellW = pageWidth - 2 * margin;
            float cellH = (pageHeight - 2 * margin - 2 * gap) / 3f;
            var combinations = new[] {
            (LineType.Median, LineType.Median, "Медиана + Медиана"),
            (LineType.Median, LineType.Bisector, "Медиана + Биссектриса"),
            (LineType.Median, LineType.Height, "Медиана + Высота"),
            (LineType.Bisector, LineType.Bisector, "Биссектриса + Биссектриса"),
            (LineType.Bisector, LineType.Height, "Биссектриса + Высота"),
            (LineType.Height, LineType.Height, "Высота + Высота")
        };
            var vertexPairs = new[] {
            (0, 1, "A и B"),
            (0, 2, "A и C"),
            (1, 2, "B и C")
        };
            using (var document = SKDocument.CreatePdf("ski_intersections_test.pdf"))
            {
                using (var helper = new TriangleHelper())
                {
                    foreach (var combo in combinations)
                    {
                        using (var canvas = document.BeginPage(pageWidth, pageHeight))
                        {
                            canvas.Clear(SKColors.White);

<<<<<<< HEAD
                            float top = margin + i * (cellH + gap);
                            float bottom = top + cellH;

                            // 1. Рисуем остроугольный треугольник
                            //SKPoint[]? pts = helper.Ostrougolny(canvas, margin, top, margin + cellW, bottom);
                            SKPoint[]? pts = helper.Ostrougolny(canvas, margin, top, margin + cellW, bottom);
                            if (pts == null) continue;

                            // Заголовок
                            string title = $"Линии из вершин: {pairName}";
                            canvas.DrawText(title, margin, top - 10, helper._font, helper._textPaint);

                            // 2. Рисуем первую линию
                            SKPoint foot1 = DrawLineByType(helper, canvas, pts, v1, combo.Item1, "1");

                            // 3. Рисуем вторую линию
                            SKPoint foot2 = DrawLineByType(helper, canvas, pts, v2, combo.Item2, "2");

                            // 4. Ищем пересечение
                            SKPoint? intersection = helper.GetLinesIntersection(pts[v1], foot1, pts[v2], foot2);

                            if (intersection.HasValue)
=======
                            for (int i = 0; i < vertexPairs.Length; i++)
>>>>>>> 99eac1237df970815141a99bc8ef319e5d917146
                            {
                                var (v1, v2, pairName) = vertexPairs[i];

                                float top = margin + i * (cellH + gap);
                                float bottom = top + cellH;

                                // 1. Рисуем остроугольный треугольник
                                //SKPoint[]? pts = helper.Ostrougolny(canvas, margin, top, margin + cellW, bottom);
                                SKPoint[] pts = helper.Ostrougolny(canvas, margin, top, margin + cellW, bottom);
                                if (pts == null) continue;

                                // Заголовок
                                string title = $"Линии из вершин: {pairName}";
                                canvas.DrawText(title, margin, top - 10, helper._font, helper._textPaint);

                                // 2. Рисуем первую линию
                                SKPoint foot1 = DrawLineByType(helper, canvas, pts, v1, combo.Item1, "1");

                                // 3. Рисуем вторую линию
                                SKPoint foot2 = DrawLineByType(helper, canvas, pts, v2, combo.Item2, "2");

                                // 4. Ищем пересечение
                                SKPoint? intersection = helper.GetLinesIntersection(pts[v1], foot1, pts[v2], foot2);

                                if (intersection.HasValue)
                                {
                                    // 5. Подписываем точку пересечения
                                    helper.DrawIntersectionPoint(canvas, intersection.Value, "O", offsetX: 10f, offsetY: -10f);
                                }
                            }
                            document.EndPage();
                        }
                    }
                }
                document.Close();
            }
        }
        // Вспомогательный метод для TestIntersections
        private static SKPoint DrawLineByType(TriangleHelper helper, SKCanvas canvas, SKPoint[] triangle, int vertexIndex, LineType type, string label)
        {
            // Переставляем точки так, чтобы нужная вершина была первой
            SKPoint[] rotated = new SKPoint[3];
            rotated[0] = triangle[vertexIndex];
            rotated[1] = triangle[(vertexIndex + 1) % 3];
            rotated[2] = triangle[(vertexIndex + 2) % 3];

            SKPoint foot;
            switch (type)
            {
                case LineType.Median:
                    foot = new SKPoint((rotated[1].X + rotated[2].X) / 2f, (rotated[1].Y + rotated[2].Y) / 2f);
                    break;
                case LineType.Bisector:
                    foot = helper.BisectorIntersection(rotated[0], rotated[1], rotated[2]);
                    break;
                case LineType.Height:
                    foot = helper.ProjectPointOnLine(rotated[0], rotated[1], rotated[2]);
                    break;
                default:
                    throw new ArgumentException("Неизвестный тип линии");
            }

            // Вызываем публичный метод отрисовки
            helper.DrawAuxiliaryLine(canvas, rotated[0], foot, label);

            return foot;
        }
        public static void RBWithWneshTester()
        {
            // размер страницы A4 в пунктах
            const float pageWidth = 595;
            const float pageHeight = 842;
            // отступы от краёв страницы и промежуток между ячейками
            const float margin = 50;
            const float gap = 50;
            // границы полезной площади
            float areaLeft = margin;
            float areaTop = margin;
            float areaRight = pageWidth - margin;
            float areaBottom = pageHeight - margin;
            // ширина и высота одной ячейки (2 столбца, 2 строки)
            float cellW = (areaRight - areaLeft - gap) / 2f;
            float cellH = (areaBottom - areaTop - gap) / 2f;
            // левые и правые границы столбцов
            float col1Left = areaLeft;
            float col1Right = col1Left + cellW;
            float col2Left = col1Right + gap;
            float col2Right = areaRight;
            // верхние и нижние границы строк
            float row1Top = areaTop;
            float row1Bottom = row1Top + cellH;
            float row2Top = row1Bottom + gap;
            float row2Bottom = areaBottom;

            using (var document = SKDocument.CreatePdf("ski_rb_external_angles.pdf"))
            {
                using (var canvas = document.BeginPage(pageWidth, pageHeight))
                {
                    canvas.Clear(SKColors.White);
                    using (var helper = new TriangleHelper())
                    {
                        // === 1. Стандартная квадратная область ===
                        // Левый столбец (без угла)
                        helper.RavnobedrennyWithExternalAngle(canvas, col1Left, row1Top, col1Right, row1Bottom, drawExternalAngle: false);
                        // Правый столбец (с углом)
                        helper.RavnobedrennyWithExternalAngle(canvas, col2Left, row1Top, col2Right, row1Bottom, drawExternalAngle: true);
                        // === 2. Широкая область (маленькая высота) ===
                        float wideH = cellH / 2f;
                        // Левый столбец (без угла)
                        helper.RavnobedrennyWithExternalAngle(canvas, col1Left, row1Bottom - wideH, col1Right, row1Bottom, drawExternalAngle: false);
                        // Правый столбец (с углом)
                        helper.RavnobedrennyWithExternalAngle(canvas, col2Left, row1Bottom - wideH, col2Right, row1Bottom, drawExternalAngle: true);
                        // === 3. Узкая и высокая область ===
                        float narrowW = cellW / 2f;
                        // Левый столбец (без угла)
                        helper.RavnobedrennyWithExternalAngle(canvas, col1Left, row2Top, col1Left + narrowW, row2Bottom, drawExternalAngle: false);
                        // Правый столбец (с углом)
                        helper.RavnobedrennyWithExternalAngle(canvas, col2Left, row2Top, col2Left + narrowW, row2Bottom, drawExternalAngle: true);
                        // === 4. Маленькая область (проверка минимальных размеров) ===
                        float smallW = cellW / 2f;
                        float smallH = cellH / 2f;
                        // Левый столбец (без угла)
                        helper.RavnobedrennyWithExternalAngle(canvas, col1Right - smallW, row2Bottom - smallH, col1Right, row2Bottom, drawExternalAngle: false);
                        // Правый столбец (с углом)
                        helper.RavnobedrennyWithExternalAngle(canvas, col2Right - smallW, row2Bottom - smallH, col2Right, row2Bottom, drawExternalAngle: true);
                    }
                    document.EndPage();
                }
                document.Close();
            }
        }
        public static void TriangleHelperTester()
        {
            // размер страницы A4 в пунктах
            const float pageWidth = 595;
            const float pageHeight = 842;

            // отступы от краёв страницы и промежуток между ячейками
            const float margin = 50;
            const float gap = 50;

            // границы полезной площади
            float areaLeft = margin;
            float areaTop = margin;
            float areaRight = pageWidth - margin;
            float areaBottom = pageHeight - margin;

            // ширина и высота одной ячейки (2 столбца, 2 строки)
            float cellW = (areaRight - areaLeft - gap) / 2f;
            float cellH = (areaBottom - areaTop - gap) / 2f;

            // левые и правые границы столбцов
            float col1Left = areaLeft;
            float col1Right = col1Left + cellW;
            float col2Left = col1Right + gap;
            float col2Right = areaRight;

            // верхние и нижние границы строк
            float row1Top = areaTop;
            float row1Bottom = row1Top + cellH;
            float row2Top = row1Bottom + gap;
            float row2Bottom = areaBottom;

            using (var document = SKDocument.CreatePdf("ski_triangles.pdf"))
            {
                using (var canvas = document.BeginPage(pageWidth, pageHeight))
                {
                    canvas.Clear(SKColors.White);

                    using (var helper = new TriangleHelper())
                    {
                        // 1-я строка, 1-й столбец
                        helper.Ravnostoronny(canvas,
                            col1Left, row1Top, col1Right, row1Bottom);

                        // 1-я строка, 2-й столбец
                        helper.Pryamougolny(canvas,
                            col2Left, row1Top, col2Right, row1Bottom);

                        // 2-я строка, 1-й столбец
                        helper.Ostrougolny(canvas,
                            col1Left, row2Top, col1Right, row2Bottom);

                        // 2-я строка, 2-й столбец
                        helper.Tupougolny(canvas,
                            col2Left, row2Top, col2Right, row2Bottom);
                    }

                    document.EndPage();
                }
                document.Close();
            }
        }
        public static void TriangleWithSomeoneElseHelperTester()
        {
            // размер страницы A4 в пунктах
            const float pageWidth = 595;
            const float pageHeight = 842;

            // отступы от краёв страницы и промежуток между ячейками
            const float margin = 50;
            const float gap = 50;

            // границы полезной площади
            float areaLeft = margin;
            float areaTop = margin;
            float areaRight = pageWidth - margin;
            float areaBottom = pageHeight - margin;

            // ширина и высота одной ячейки (2 столбца, 2 строки)
            float cellW = (areaRight - areaLeft - gap) / 2f;
            float cellH = (areaBottom - areaTop - gap) / 2f;

            // левые и правые границы столбцов
            float col1Left = areaLeft;
            float col1Right = col1Left + cellW;
            float col2Left = col1Right + gap;
            float col2Right = areaRight;

            // верхние и нижние границы строк
            float row1Top = areaTop;
            float row1Bottom = row1Top + cellH;
            float row2Top = row1Bottom + gap;
            float row2Bottom = areaBottom;

            using (var document = SKDocument.CreatePdf("ski_triangles_wse.pdf"))
            {
                using (var canvas = document.BeginPage(pageWidth, pageHeight))
                {
                    canvas.Clear(SKColors.White);

                    using (var helper = new TriangleHelper())
                    {
                        // === 1-я строка, 1-й столбец: одна высота ===
                        {
                            SKPoint[] pts = helper.Ostrougolny(canvas, col1Left, row1Top, col1Right, row1Bottom);
                            if (pts != null)
                            {
                                // pts = [A, B, C]; высота из A к BC
                                helper.DrawHeight(canvas, pts, "H");
                            }
                        }
                        // === 1-я строка, 2-й столбец: две высоты ===
                        {
                            SKPoint[] pts = helper.Ostrougolny(canvas, col2Left, row1Top, col2Right, row1Bottom);
                            if (pts != null)
                            {
                                // Высота из A к BC
                                helper.DrawHeight(canvas, pts, "H");
                                // Высота из B к AC: переставляем точки
                                // так, чтобы на первом месте оказалась B.
                                SKPoint[] fromB = { pts[1], pts[2], pts[0] };
                                helper.DrawHeight(canvas, fromB, "K");
                            }
                        }
                        // === 2-я строка, 1-й столбец: одна биссектриса ===
                        {
                            SKPoint[] pts = helper.Ostrougolny(canvas, col1Left, row2Top, col1Right, row2Bottom);
                            if (pts != null)
                            {
                                helper.DrawBisector(canvas, pts, "L");
                            }
                        }
                        // === 2-я строка, 2-й столбец: две биссектрисы ===
                        {
                            SKPoint[] pts = helper.Ostrougolny(canvas, col2Left, row2Top, col2Right, row2Bottom);
                            if (pts != null)
                            {
                                // Биссектриса из A к BC
                                helper.DrawBisector(canvas, pts, "L");
                                // Биссектриса из C к AB: ставим C на первое место.
                                SKPoint[] fromC = { pts[2], pts[0], pts[1] };
                                helper.DrawBisector(canvas, fromC, "M");
                            }
                        }
                    }
                    document.EndPage();
                }
                document.Close();
            }
        }
        public static void TriangleTypesAllBonuses()
        {
            // размер страницы A4 в пунктах
            const float pageWidth = 595;
            const float pageHeight = 842;

            // отступы от краёв страницы и промежуток между ячейками
            const float margin = 50;
            const float gap = 50;

            // границы полезной площади
            float areaLeft = margin;
            float areaTop = margin;
            float areaRight = pageWidth - margin;
            float areaBottom = pageHeight - margin;

            // ширина и высота одной ячейки (2 столбца, 2 строки)
            float cellW = (areaRight - areaLeft - gap) / 2f;
            float cellH = (areaBottom - areaTop - gap) / 2f;

            // левые и правые границы столбцов
            float col1Left = areaLeft;
            float col1Right = col1Left + cellW;
            float col2Left = col1Right + gap;
            float col2Right = areaRight;

            // верхние и нижние границы строк
            float row1Top = areaTop;
            float row1Bottom = row1Top + cellH;
            float row2Top = row1Bottom + gap;
            float row2Bottom = areaBottom;

            using (var document = SKDocument.CreatePdf("ski_triangles_all.pdf"))
            {
                using (var canvas = document.BeginPage(pageWidth, pageHeight))
                {
                    canvas.Clear(SKColors.White);

                    using (var helper = new TriangleHelper())
                    {
                        // === 1-я строка, 1-й столбец: одна высота ===
                        {
                            SKPoint[] pts1 = helper.Ostrougolny(canvas, col1Left, row1Top, col1Right, row1Bottom);
                            if (pts1 != null)
                            {
                                SKPoint[] pts = { pts1[2], pts1[1], pts1[0] };
                                helper.DrawHeight(canvas, pts, "H");
                                helper.DrawBisector(canvas, pts, "B");
                                helper.DrawMedian(canvas, pts, "M");
                            }
                        }
                        // === 1-я строка, 2-й столбец: две высоты ===
                        {
                            SKPoint[] pts1 = helper.Pryamougolny(canvas, col2Left, row1Top, col2Right, row1Bottom);
                            if (pts1 != null)
                            {
                                SKPoint[] pts = { pts1[2], pts1[1], pts1[0] };
                                helper.DrawHeight(canvas, pts, "H");
                                helper.DrawBisector(canvas, pts, "B");
                                helper.DrawMedian(canvas, pts, "M");
                            }
                        }
                        // === 2-я строка, 1-й столбец: одна биссектриса ===
                        {
                            SKPoint[] pts1 = helper.Tupougolny(canvas, col1Left, row2Top, col1Right, row2Bottom);
                            if (pts1 != null)
                            {
                                SKPoint[] pts = { pts1[1], pts1[2], pts1[0] };
                                helper.DrawHeight(canvas, pts, "H");
                                helper.DrawBisector(canvas, pts, "B");
                                helper.DrawMedian(canvas, pts, "M");
                            }
                        }
                        // === 2-я строка, 2-й столбец: две биссектрисы ===
                        {
                            SKPoint[] pts1 = helper.Ravnostoronny(canvas, col2Left, row2Top, col2Right, row2Bottom);
                            if (pts1 != null)
                            {
                                SKPoint[] pts = { pts1[2], pts1[1], pts1[0] };
                                helper.DrawHeight(canvas, pts, "H");
                                helper.DrawBisector(canvas, pts, "B");
                                helper.DrawMedian(canvas, pts, "M");
                            }
                        }
                    }
                    document.EndPage();
                }
                document.Close();
            }
        }

        /// <summary>
        /// Отдельный тест только для меток углов: маленькие треугольники всех видов,
        /// </summary>
        public static void AnglesMarkersTester()
        {
            const float pageWidth = 595;
            const float pageHeight = 842;
            const float margin = 40;
            const float gap = 30;

            float areaLeft = margin;
            float areaTop = margin;
            float areaRight = pageWidth - margin;
            float areaBottom = pageHeight - margin;

            // Сетка 3 столбца × 2 строки — 6 маленьких ячеек под все виды треугольников
            int cols = 3;
            int rows = 2;
            float cellW = (areaRight - areaLeft - (cols - 1) * gap) / cols;
            float cellH = (areaBottom - areaTop - (rows - 1) * gap) / rows;

            using (var document = SKDocument.CreatePdf("ski_angles_markers.pdf"))
            {
                using (var canvas = document.BeginPage(pageWidth, pageHeight))
                {
                    canvas.Clear(SKColors.White);

                    using (var helper = new TriangleHelper())
                    using (var angles = new AnglesMarkersHelper())
                    {
                        // Вспомогательная функция: координаты ячейки по (col, row)
                        (float left, float top, float right, float bottom) Cell(int col, int row)
                        {
                            float l = areaLeft + col * (cellW + gap);
                            float t = areaTop + row * (cellH + gap);
                            return (l, t, l + cellW, t + cellH);
                        }

                        // ===== 1. Равносторонний: все три угла по одной дуге =====
                        {
                            var c = Cell(0, 0);
                            SKPoint[] pts = helper.Ravnostoronny(canvas, c.left, c.top, c.right, c.bottom);
                            if (pts != null)
                            {
                                angles.DrawAngleArc(canvas, pts[0], pts[1], pts[2], arcCount: 1, radius: 14f);
                                angles.DrawAngleArc(canvas, pts[1], pts[0], pts[2], arcCount: 1, radius: 14f);
                                angles.DrawAngleArc(canvas, pts[2], pts[0], pts[1], arcCount: 1, radius: 14f);
                            }
                        }

                        // ===== 2. Прямоугольный: прямой угол + острые дугами 1 и 2 =====
                        {
                            var c = Cell(1, 0);
                            SKPoint[] pts = helper.Pryamougolny(canvas, c.left, c.top, c.right, c.bottom);
                            if (pts != null)
                            {
                                // pts = [A, B, C], прямой угол в C = pts[2]
                                angles.DrawRightAngleMark(canvas, pts[2], pts[0], pts[1], size: 8f);
                                angles.DrawAngleArc(canvas, pts[0], pts[1], pts[2], arcCount: 1, radius: 16f);
                                angles.DrawAngleArc(canvas, pts[1], pts[0], pts[2], arcCount: 2, radius: 16f);
                            }
                        }

                        // ===== 3. Остроугольный: углы 1, 2, 3 =====
                        {
                            var c = Cell(2, 0);
                            SKPoint[] pts = helper.Ostrougolny(canvas, c.left, c.top, c.right, c.bottom);
                            if (pts != null)
                            {
                                angles.DrawAngleArc(canvas, pts[0], pts[1], pts[2], arcCount: 1, radius: 14f);
                                angles.DrawAngleArc(canvas, pts[1], pts[0], pts[2], arcCount: 2, radius: 14f);
                                angles.DrawAngleArc(canvas, pts[2], pts[0], pts[1], arcCount: 3, radius: 14f);
                            }
                        }

                        // ===== 4. Тупоугольный: острые 1 и 2, тупой 3 =====
                        {
                            var c = Cell(0, 1);
                            SKPoint[] pts = helper.Tupougolny(canvas, c.left, c.top, c.right, c.bottom);
                            if (pts != null)
                            {
                                // pts = [A, B, C], тупой угол при B = pts[1]
                                angles.DrawAngleArc(canvas, pts[0], pts[1], pts[2], arcCount: 1, radius: 14f);
                                angles.DrawAngleArc(canvas, pts[1], pts[0], pts[2], arcCount: 3, radius: 14f);
                                angles.DrawAngleArc(canvas, pts[2], pts[0], pts[1], arcCount: 2, radius: 14f);
                            }
                        }

                        // ===== 5. Равнобедренный с внешним углом: внешний угол при B =====
                        {
                            var c = Cell(1, 1);
                            // Рисуем сам треугольник + внешний угол (D)
                            helper.RavnobedrennyWithExternalAngle(canvas, c.left, c.top, c.right, c.bottom, drawExternalAngle: true);

                            // Повторяем геометрию, чтобы получить B и D для дуги внешнего угла
                            ImageHelper.Area area = helper.GetArea(c.left, c.top, c.right, c.bottom);
                            if (area.IsValid)
                            {
                                float cx = area.Left + area.W * 0.4f;
                                SKPoint C = new SKPoint(cx, area.Top);
                                float halfBase = area.W * 0.3f;
                                SKPoint A = new SKPoint(cx - halfBase, area.Bottom);
                                SKPoint B = new SKPoint(cx + halfBase, area.Bottom);
                                float dx = B.X - A.X;
                                float dy = B.Y - A.Y;
                                float len = (float)Math.Sqrt(dx * dx + dy * dy);
                                if (len > 0.001f)
                                {
                                    float ext = len * 0.4f;
                                    SKPoint D = new SKPoint(B.X + (dx / len) * ext, B.Y + (dy / len) * ext);
                                    // Внешний угол CBD: вершина B, стороны на C и D
                                    angles.DrawAngleArc(canvas, B, C, D, arcCount: 1, radius: 14f);
                                }
                            }
                        }

                        // ===== 6. Прямоугольный с высотой из прямого угла =====
                        // (проверка прямого угла в основании высоты + прямой угол при C)
                        {
                            var c = Cell(2, 1);
                            SKPoint[] pts = helper.Pryamougolny(canvas, c.left, c.top, c.right, c.bottom);
                            if (pts != null)
                            {
                                // pts = [A, B, C], прямой угол в C = pts[2]
                                // Высота из C на гипотенузу AB
                                SKPoint footH = helper.ProjectPointOnLine(pts[2], pts[0], pts[1]);
                                helper.DrawAuxiliaryLine(canvas, pts[2], footH, "H");

                                // Прямой угол при C
                                angles.DrawRightAngleMark(canvas, pts[2], pts[0], pts[1], size: 8f);
                                // Прямой угол в основании высоты H
                                angles.DrawRightAngleMark(canvas, footH, pts[0], pts[1], size: 8f);
                                // Острые углы A и B дугами
                                angles.DrawAngleArc(canvas, pts[0], pts[1], pts[2], arcCount: 1, radius: 16f);
                                angles.DrawAngleArc(canvas, pts[1], pts[0], pts[2], arcCount: 2, radius: 16f);
                            }
                        }
                    }

                    document.EndPage();
                }
                document.Close();
            }
        }
        /// <summary>
        /// Тест углов между линиями.
        /// Все виды треугольников; для равностороннего — линии из разных вершин
        /// с точкой пересечения и дугой между ними; для прямоугольного высота
        /// берётся из прямого угла (без вырожденных совпадений с катетом).
        /// </summary>
        public static void AnglesBetweenLinesTester()
        {
            const float pageWidth = 595;
            const float pageHeight = 842;
            const float margin = 30;
            const float gap = 20;

            float areaLeft = margin;
            float areaTop = margin;
            float areaRight = pageWidth - margin;
            float areaBottom = pageHeight - margin;

            // Сетка 3 столбца × 3 строки = 9 ячеек
            int cols = 3;
            int rows = 3;
            float cellW = (areaRight - areaLeft - (cols - 1) * gap) / cols;
            float cellH = (areaBottom - areaTop - (rows - 1) * gap) / rows;

            using (var document = SKDocument.CreatePdf("ski_angles_between_lines.pdf"))
            {
                using (var canvas = document.BeginPage(pageWidth, pageHeight))
                {
                    canvas.Clear(SKColors.White);

                    using (var helper = new TriangleHelper())
                    using (var angles = new AnglesMarkersHelper())
                    {
<<<<<<< HEAD
                        SKPoint[]? pts = helper.Ostrougolny(canvas, col1Left, row1Top, col1Right, row1Bottom);
                        if (pts != null)
                        {
                            // pts = [A, B, C]; высота из A к BC
                            helper.DrawHeight(canvas, pts, "H");
                        }
                    }
                    // === 1-я строка, 2-й столбец: две высоты ===
                    {
                        SKPoint[]? pts = helper.Ostrougolny(canvas, col2Left, row1Top, col2Right, row1Bottom);
                        if (pts != null)
                        {
                            // Высота из A к BC
                            helper.DrawHeight(canvas, pts, "H");
                            // Высота из B к AC: переставляем точки
                            // так, чтобы на первом месте оказалась B.
                            SKPoint[] fromB = { pts[1], pts[2], pts[0] };
                            helper.DrawHeight(canvas, fromB, "K");
                        }
                    }
                    // === 2-я строка, 1-й столбец: одна биссектриса ===
                    {
                        SKPoint[]? pts = helper.Ostrougolny(canvas, col1Left, row2Top, col1Right, row2Bottom);
                        if (pts != null)
                        {
                            helper.DrawBisector(canvas, pts, "L");
                        }
                    }
                    // === 2-я строка, 2-й столбец: две биссектрисы ===
                    {
                        SKPoint[]? pts = helper.Ostrougolny(canvas, col2Left, row2Top, col2Right, row2Bottom);
                        if (pts != null)
                        {
                            // Биссектриса из A к BC
                            helper.DrawBisector(canvas, pts, "L");
                            // Биссектриса из C к AB: ставим C на первое место.
                            SKPoint[] fromC = { pts[2], pts[0], pts[1] };
                            helper.DrawBisector(canvas, fromC, "M");
=======
                        (float left, float top, float right, float bottom) Cell(int col, int row)
                        {
                            float l = areaLeft + col * (cellW + gap);
                            float t = areaTop + row * (cellH + gap);
                            return (l, t, l + cellW, t + cellH);
                        }

                        // Точка пересечения двух прямых (бесконечных).
                        SKPoint? LinesIntersection(SKPoint a1, SKPoint a2, SKPoint b1, SKPoint b2)
                        {
                            float d = (a1.X - a2.X) * (b1.Y - b2.Y) - (a1.Y - a2.Y) * (b1.X - b2.X);
                            if (Math.Abs(d) < 0.0001f) return null;
                            float t = ((a1.X - b1.X) * (b1.Y - b2.Y) - (a1.Y - b1.Y) * (b1.X - b2.X)) / d;
                            return new SKPoint(a1.X + t * (a2.X - a1.X), a1.Y + t * (a2.Y - a1.Y));
                        }

                        // ---------------------------------------------------------------
                        // Случай A: две линии из ОДНОЙ вершины + дуга между ними
                        // Используется, когда линии не вырождаются (не совпадают)
                        // ---------------------------------------------------------------
                        void DrawPairFromVertex(
                            SKPoint[] tri, int vertexIndex,
                            LineType type1, LineType type2,
                            string label1, string label2,
                            float arcRadius)
                        {
                            SKPoint[] rotated = { tri[vertexIndex], tri[(vertexIndex + 1) % 3], tri[(vertexIndex + 2) % 3] };
                            SKPoint V = rotated[0];
                            SKPoint P = rotated[1];
                            SKPoint Q = rotated[2];

                            SKPoint Foot(LineType t)
                            {
                                switch (t)
                                {
                                    case LineType.Median:
                                        return new SKPoint((P.X + Q.X) / 2f, (P.Y + Q.Y) / 2f);
                                    case LineType.Bisector:
                                        return helper.BisectorIntersection(V, P, Q);
                                    case LineType.Height:
                                        return helper.ProjectPointOnLine(V, P, Q);
                                    default:
                                        throw new ArgumentException("Неизвестный тип линии");
                                }
                            }

                            SKPoint f1 = Foot(type1);
                            SKPoint f2 = Foot(type2);

                            helper.DrawAuxiliaryLine(canvas, V, f1, label1);
                            helper.DrawAuxiliaryLine(canvas, V, f2, label2);

                            angles.DrawAngleArc(canvas, V, f1, f2, arcCount: 1, radius: arcRadius);

                            if (type1 == LineType.Height)
                                angles.DrawRightAngleMark(canvas, f1, V, P, size: 7f);
                            if (type2 == LineType.Height)
                                angles.DrawRightAngleMark(canvas, f2, V, P, size: 7f);
                        }

                        // --------------------------------------------------------------
                        // Случай B: две линии из РАЗНЫХ вершин
                        // Рисуем обе линии, точку пересечения O, дугу между линиями в O
                        // ---------------------------------------------------------------
                        void DrawPairFromDifferentVertices(
                            SKPoint[] tri,
                            int v1, LineType type1, string label1,
                            int v2, LineType type2, string label2,
                            float arcRadius)
                        {
                            SKPoint FootFrom(int vi, LineType t)
                            {
                                SKPoint V = tri[vi];
                                SKPoint P = tri[(vi + 1) % 3];
                                SKPoint Q = tri[(vi + 2) % 3];
                                switch (t)
                                {
                                    case LineType.Median:
                                        return new SKPoint((P.X + Q.X) / 2f, (P.Y + Q.Y) / 2f);
                                    case LineType.Bisector:
                                        return helper.BisectorIntersection(V, P, Q);
                                    case LineType.Height:
                                        return helper.ProjectPointOnLine(V, P, Q);
                                    default:
                                        throw new ArgumentException("Неизвестный тип линии");
                                }
                            }

                            SKPoint V1 = tri[v1];
                            SKPoint V2 = tri[v2];
                            SKPoint f1 = FootFrom(v1, type1);
                            SKPoint f2 = FootFrom(v2, type2);

                            helper.DrawAuxiliaryLine(canvas, V1, f1, label1);
                            helper.DrawAuxiliaryLine(canvas, V2, f2, label2);

                            SKPoint? O = LinesIntersection(V1, f1, V2, f2);
                            if (!O.HasValue) return;

                            // Подписываем точку пересечения
                            helper.DrawIntersectionPoint(canvas, O.Value, "O", offsetX: 8f, offsetY: -8f);

                            // Дуга между линиями в точке O: берём направления к основаниям линий
                            angles.DrawAngleArc(canvas, O.Value, f1, f2, arcCount: 1, radius: arcRadius);

                            // Прямые углы в основаниях высот
                            if (type1 == LineType.Height)
                                angles.DrawRightAngleMark(canvas, f1, V1, tri[(v1 + 1) % 3], size: 7f);
                            if (type2 == LineType.Height)
                                angles.DrawRightAngleMark(canvas, f2, V2, tri[(v2 + 1) % 3], size: 7f);
                        }

                        // ===============================================================
                        // 1-я строка: РАВНОСТОРОННИЙ — линии из РАЗНЫХ вершин
                        // ===============================================================

                        // ===== 1. Равносторонний: медиана из A + биссектриса из B =====
                        {
                            var c = Cell(0, 0);
                            SKPoint[] pts = helper.Ravnostoronny(canvas, c.left, c.top, c.right, c.bottom);
                            if (pts != null)
                                DrawPairFromDifferentVertices(pts,
                                    0, LineType.Median, "M",
                                    1, LineType.Bisector, "D",
                                    arcRadius: 14f);
                        }

                        // ===== 2. Равносторонний: медиана из A + высота из B =====
                        {
                            var c = Cell(1, 0);
                            SKPoint[] pts = helper.Ravnostoronny(canvas, c.left, c.top, c.right, c.bottom);
                            if (pts != null)
                                DrawPairFromDifferentVertices(pts,
                                    0, LineType.Median, "M",
                                    1, LineType.Height, "H",
                                    arcRadius: 14f);
                        }

                        // ===== 3. Равносторонний: биссектриса из A + высота из C =====
                        {
                            var c = Cell(2, 0);
                            SKPoint[] pts = helper.Ravnostoronny(canvas, c.left, c.top, c.right, c.bottom);
                            if (pts != null)
                                DrawPairFromDifferentVertices(pts,
                                    0, LineType.Bisector, "D",
                                    2, LineType.Height, "H",
                                    arcRadius: 14f);
                        }

                        // ===============================================================
                        // 2: ПРЯМОУГОЛЬНЫЙ — высота только из прямого угла C
                        // (pts = [A, B, C], прямой угол в C = pts[2])
                        // ===============================================================

                        // ===== 4. Прямоугольный: медиана из A + биссектриса из B =====
                        {
                            var c = Cell(0, 1);
                            SKPoint[] pts = helper.Pryamougolny(canvas, c.left, c.top, c.right, c.bottom);
                            if (pts != null)
                                DrawPairFromDifferentVertices(pts,
                                    0, LineType.Median, "M",
                                    1, LineType.Bisector, "D",
                                    arcRadius: 14f);
                        }

                        // ===== 5. Прямоугольный: медиана из A + высота из C (прямого угла) =====
                        {
                            var c = Cell(1, 1);
                            SKPoint[] pts = helper.Pryamougolny(canvas, c.left, c.top, c.right, c.bottom);
                            if (pts != null)
                                DrawPairFromDifferentVertices(pts,
                                    0, LineType.Median, "M",
                                    2, LineType.Height, "H",
                                    arcRadius: 14f);
                        }

                        // ===== 6. Прямоугольный: биссектриса из C + высота из C (обе из прямого угла) =====
                        {
                            var c = Cell(2, 1);
                            SKPoint[] pts = helper.Pryamougolny(canvas, c.left, c.top, c.right, c.bottom);
                            if (pts != null)
                                DrawPairFromVertex(pts, 2,
                                    LineType.Bisector, LineType.Height,
                                    "D", "H",
                                    arcRadius: 14f);
                        }

                        // ===============================================================
                        // 3: ОСТРОУГОЛЬНЫЙ и ТУПОУГОЛЬНЫЙ
                        // ===============================================================

                        // ===== 7. Остроугольный: медиана из A + биссектриса из B =====
                        {
                            var c = Cell(0, 2);
                            SKPoint[] pts = helper.Ostrougolny(canvas, c.left, c.top, c.right, c.bottom);
                            if (pts != null)
                                DrawPairFromDifferentVertices(pts,
                                    0, LineType.Median, "M",
                                    1, LineType.Bisector, "D",
                                    arcRadius: 14f);
                        }

                        // ===== 8. Остроугольный: медиана + высота из A (из одной вершины) =====
                        {
                            var c = Cell(1, 2);
                            SKPoint[] pts = helper.Ostrougolny(canvas, c.left, c.top, c.right, c.bottom);
                            if (pts != null)
                                DrawPairFromVertex(pts, 0,
                                    LineType.Median, LineType.Height,
                                    "M", "H",
                                    arcRadius: 14f);
                        }

                        // ===== 9. Тупоугольный: медиана + высота из B (тупой угол) =====
                        // В тупой угол при B, высота из B на AC попадает на отрезок.
                        {
                            var c = Cell(2, 2);
                            SKPoint[] pts = helper.Tupougolny(canvas, c.left, c.top, c.right, c.bottom);
                            if (pts != null)
                                DrawPairFromVertex(pts, 1,
                                    LineType.Median, LineType.Height,
                                    "M", "H",
                                    arcRadius: 14f);
>>>>>>> 99eac1237df970815141a99bc8ef319e5d917146
                        }
                    }

                    document.EndPage();
                }
                document.Close();
            }
        }
    }
<<<<<<< HEAD
    public static void TriangleTypesAllBonuses()
    {
        // размер страницы A4 в пунктах
        const float pageWidth = 595;
        const float pageHeight = 842;

        // отступы от краёв страницы и промежуток между ячейками
        const float margin = 50;
        const float gap = 50;

        // границы полезной площади
        float areaLeft = margin;
        float areaTop = margin;
        float areaRight = pageWidth - margin;
        float areaBottom = pageHeight - margin;

        // ширина и высота одной ячейки (2 столбца, 2 строки)
        float cellW = (areaRight - areaLeft - gap) / 2f;
        float cellH = (areaBottom - areaTop - gap) / 2f;

        // левые и правые границы столбцов
        float col1Left = areaLeft;
        float col1Right = col1Left + cellW;
        float col2Left = col1Right + gap;
        float col2Right = areaRight;

        // верхние и нижние границы строк
        float row1Top = areaTop;
        float row1Bottom = row1Top + cellH;
        float row2Top = row1Bottom + gap;
        float row2Bottom = areaBottom;

        using (var document = SKDocument.CreatePdf("ski_triangles_all.pdf"))
        {
            using (var canvas = document.BeginPage(pageWidth, pageHeight))
            {
                canvas.Clear(SKColors.White);

                using (var helper = new TriangleHelper())
                {
                    // === 1-я строка, 1-й столбец: одна высота ===
                    {
                        SKPoint[]? pts1 = helper.Ostrougolny(canvas, col1Left, row1Top, col1Right, row1Bottom);
                        if (pts1 != null)
                        {
                            SKPoint[] pts = { pts1[2], pts1[1], pts1[0] };
                            helper.DrawHeight(canvas, pts, "H");
                            helper.DrawBisector(canvas, pts, "B");
                            helper.DrawMedian(canvas, pts, "M");
                        }
                    }
                    // === 1-я строка, 2-й столбец: две высоты ===
                    {
                        SKPoint[]? pts1 = helper.Pryamougolny(canvas, col2Left, row1Top, col2Right, row1Bottom);
                        if (pts1 != null)
                        {
                            SKPoint[] pts = { pts1[2], pts1[1], pts1[0] };
                            helper.DrawHeight(canvas, pts, "H");
                            helper.DrawBisector(canvas, pts, "B");
                            helper.DrawMedian(canvas, pts, "M");
                        }
                    }
                    // === 2-я строка, 1-й столбец: одна биссектриса ===
                    {
                        SKPoint[]? pts1 = helper.Tupougolny(canvas, col1Left, row2Top, col1Right, row2Bottom);
                        if (pts1 != null)
                        {
                            SKPoint[] pts = { pts1[1], pts1[2], pts1[0] };
                            helper.DrawHeight(canvas, pts, "H");
                            helper.DrawBisector(canvas, pts, "B");
                            helper.DrawMedian(canvas, pts, "M");
                        }
                    }
                    // === 2-я строка, 2-й столбец: две биссектрисы ===
                    {
                        SKPoint[]? pts1 = helper.Ravnostoronny(canvas, col2Left, row2Top, col2Right, row2Bottom);
                        if (pts1 != null)
                        {
                            SKPoint[] pts = { pts1[2], pts1[1], pts1[0] };
                            helper.DrawHeight(canvas, pts, "H");
                            helper.DrawBisector(canvas, pts, "B");
                            helper.DrawMedian(canvas, pts, "M");
                        }
                    }
                }
                document.EndPage();
            }
            document.Close();
        }
    }
}
=======
>>>>>>> 99eac1237df970815141a99bc8ef319e5d917146
}