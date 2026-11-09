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
    public enum LineType { Median, Bisector, Height }
    static void Main(string[] args)
    {
        /*TriangleHelperTester();
        TriangleWithSomeoneElseHelperTester();
        TriangleTypesAllBonuses();*/
        TestIntersections();
        RBWithWneshTester();
        Process.Start(new ProcessStartInfo("ski_intersections_test.pdf") { UseShellExecute = true });
        Process.Start(new ProcessStartInfo("ski_rb_external_angles.pdf") { UseShellExecute = true });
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

                        for (int i = 0; i < vertexPairs.Length; i++)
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
                    // 1. Стандартная квадратная область
                    helper.RavnobedrennyWithExternalAngle(canvas,
                        col1Left, row1Top, col1Right, row1Bottom);

                    // 2. Широкая область (маленькая высота, большая ширина)
                    // Треугольник будет казаться более "приплюснутым"
                    float wideH = cellH / 2f;
                    helper.RavnobedrennyWithExternalAngle(canvas,
                        col2Left, row1Top, col2Right, row1Top + wideH);

                    // 3. Узкая и высокая область (вытянутый треугольник)
                    // Проверим, не наезжает ли буква D на другие элементы
                    float narrowW = cellW / 2f;
                    helper.RavnobedrennyWithExternalAngle(canvas,
                        col1Left, row2Top, col1Left + narrowW, row2Bottom);

                    // 4. Маленькая область (проверка минимальных размеров)
                    // Берем правый нижний угол, но уменьшаем область в 2 раза
                    float smallW = cellW / 2f;
                    float smallH = cellH / 2f;
                    helper.RavnobedrennyWithExternalAngle(canvas,
                        col2Right - smallW, row2Bottom - smallH, col2Right, row2Bottom);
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
}
}