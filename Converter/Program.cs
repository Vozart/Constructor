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
    static void Main(string[] args)
    {
        TriangleHelperTester();
        TriangleWithSomeoneElseHelperTester();
        TriangleTypesAllBonuses();
        Process.Start(new ProcessStartInfo("ski_triangles_all.pdf") { UseShellExecute = true });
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