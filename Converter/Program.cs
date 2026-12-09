using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SkiaSharp;
using System.Diagnostics;
using System.Text.Json;
using Core;

namespace Converter
{
    internal class Program
    {
        private const string PolyhedronExamplesPdf = "ski_polyhedra.pdf";
        private const string CircleExamplesPdf = "ski_circles.pdf";
        public enum LineType { Median, Bisector, Height }
        static void Main(string[] args)
        {
            //TriangleHelperTester();
            //TriangleWithSomeoneElseHelperTester();
            //TriangleTypesAllBonuses();
            //TestIntersections();
            //RBWithWneshTester();
            //TestMidlines();
            //FourAngleTester();
            //AnglesMarkersTester();
            //AnglesBetweenLinesTester();
            //BoxDiagonalsTester();
            //BoxTaskIllustrationsTester();
            //PrismTaskIllustrationsTester();
            //PyramidTaskIllustrationsTester();
            //SphereTaskIllustrationsTester();
            //ConeTaskIllustrationsTester();
            //CylinderTaskIllustrationsTester();
            //PolyhedronTester();
            //CircleAnglesTester();
            //CirclePolygonsTester();
            CircleIllustrationsTester();
            CircleHelperTester();

            string[] filesToOpen = new[]
            {
                //"ski_triangles.pdf",
                //"ski_triangles_wse.pdf",
                //"ski_triangles_all.pdf",
                //"ski_intersections_test.pdf",
                //"ski_rb_external_angles.pdf",
                //"ski_midlines_test.pdf",
                //"ski_four_angles_test.pdf",
                //"ski_angles_markers.pdf",
                //"ski_angles_between_lines.pdf",
                //"ski_sphere_tasks.pdf",
                //"ski_cone_tasks.pdf",
                //"ski_cylinder_tasks.pdf",
                //"ski_box_diagonals.pdf",
                //PolyhedronExamplesPdf,
                //"ski_circle_angles.pdf",
                //"ski_circle_polygons.pdf",
                CircleExamplesPdf,
                // "ski_circles_test.pdf"
            };
            foreach (var file in filesToOpen) Process.Start(new ProcessStartInfo(file) { UseShellExecute = true });
        }
        public static void CircleHelperTester()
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

            using (var document = SKDocument.CreatePdf("ski_circles_test.pdf"))
            {
                using (var canvas = document.BeginPage(pageWidth, pageHeight))
                {
                    canvas.Clear(SKColors.White);

                    using (var helper = new CircleHelper())
                    {
                        //1. Просто окружность с центром
                        {
                            helper.DrawCircle(canvas, col1Left, row1Top, col1Right, row1Bottom, out SKPoint center, out float radius);
                        }
                        // 2. Центральный угол (радиусы к двум точкам)
                        {
                            // Уменьшаем круг, чтобы подписи не вылезали
                            helper.DrawCircle(canvas, col2Left, row1Top, col2Right, row1Bottom, out SKPoint center, out float radius, scale: 0.8f);
                            helper.DrawCentralnyUgol(canvas, center, radius, ugol_start: 30f, ugol_end: 140f, label1: "A", label2: "B");
                        }
                        // 3. Вписанный угол
                        {
                            helper.DrawCircle(canvas, col1Left, row2Top, col1Right, row2Bottom, out SKPoint center, out float radius, scale: 0.8f);
                            
                            // Вершина внизу (270°), смотрит на верх (90°) и вправо (0°)
                            helper.DrawVpisannyUgol(canvas, center, radius, 
                                vertexAngle: 270f, 
                                targetAngle1: 90f, 
                                targetAngle2: 0f, 
                                vertexLabel: "C", 
                                label1: "A", 
                                label2: "B");
                        }
                        // 4. Касательная и секущая
                        {
                            helper.DrawCircle(canvas, col2Left, row2Top, col2Right, row2Bottom,out SKPoint center, out float radius, scale: 0.8f);
                            // Угол 0f (точка A справа), длина касательной = 0.8 * radius (чтобы точка C была не слишком далеко)
                            helper.DrawTouchAndSlashFromPointC(canvas, center, radius, 
                                angleA: 0f, 
                                lengthC: radius * 0.8f, 
                                labelA: "A", labelB: "B", labelC: "C");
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
                            SKPoint[]? pts = helper.Ravnostoronny(canvas, c.left, c.top, c.right, c.bottom);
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
                            SKPoint[]? pts = helper.Pryamougolny(canvas, c.left, c.top, c.right, c.bottom);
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
                            SKPoint[]? pts = helper.Ostrougolny(canvas, c.left, c.top, c.right, c.bottom);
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
                            SKPoint[]? pts = helper.Tupougolny(canvas, c.left, c.top, c.right, c.bottom);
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
                            SKPoint[]? pts = helper.Pryamougolny(canvas, c.left, c.top, c.right, c.bottom);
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
                            SKPoint[]? pts = helper.Ravnostoronny(canvas, c.left, c.top, c.right, c.bottom);
                            if (pts != null)
                                DrawPairFromDifferentVertices(pts,
                                    0, LineType.Median, "M",
                                    1, LineType.Bisector, "D",
                                    arcRadius: 14f);
                        }

                        // ===== 2. Равносторонний: медиана из A + высота из B =====
                        {
                            var c = Cell(1, 0);
                            SKPoint[]? pts = helper.Ravnostoronny(canvas, c.left, c.top, c.right, c.bottom);
                            if (pts != null)
                                DrawPairFromDifferentVertices(pts,
                                    0, LineType.Median, "M",
                                    1, LineType.Height, "H",
                                    arcRadius: 14f);
                        }

                        // ===== 3. Равносторонний: биссектриса из A + высота из C =====
                        {
                            var c = Cell(2, 0);
                            SKPoint[]? pts = helper.Ravnostoronny(canvas, c.left, c.top, c.right, c.bottom);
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
                            SKPoint[]? pts = helper.Pryamougolny(canvas, c.left, c.top, c.right, c.bottom);
                            if (pts != null)
                                DrawPairFromDifferentVertices(pts,
                                    0, LineType.Median, "M",
                                    1, LineType.Bisector, "D",
                                    arcRadius: 14f);
                        }

                        // ===== 5. Прямоугольный: медиана из A + высота из C (прямого угла) =====
                        {
                            var c = Cell(1, 1);
                            SKPoint[]? pts = helper.Pryamougolny(canvas, c.left, c.top, c.right, c.bottom);
                            if (pts != null)
                                DrawPairFromDifferentVertices(pts,
                                    0, LineType.Median, "M",
                                    2, LineType.Height, "H",
                                    arcRadius: 14f);
                        }

                        // ===== 6. Прямоугольный: биссектриса из C + высота из C (обе из прямого угла) =====
                        {
                            var c = Cell(2, 1);
                            SKPoint[]? pts = helper.Pryamougolny(canvas, c.left, c.top, c.right, c.bottom);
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
                            SKPoint[]? pts = helper.Ostrougolny(canvas, c.left, c.top, c.right, c.bottom);
                            if (pts != null)
                                DrawPairFromDifferentVertices(pts,
                                    0, LineType.Median, "M",
                                    1, LineType.Bisector, "D",
                                    arcRadius: 14f);
                        }

                        // ===== 8. Остроугольный: медиана + высота из A (из одной вершины) =====
                        {
                            var c = Cell(1, 2);
                            SKPoint[]? pts = helper.Ostrougolny(canvas, c.left, c.top, c.right, c.bottom);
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
                            SKPoint[]? pts = helper.Tupougolny(canvas, c.left, c.top, c.right, c.bottom);
                            if (pts != null)
                                DrawPairFromVertex(pts, 1,
                                    LineType.Median, LineType.Height,
                                    "M", "H",
                                    arcRadius: 14f);
                        }
                    }

                    document.EndPage();
                }
                document.Close();
            }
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
                }
                // СТРАНИЦА 2: Остроугольный и Тупоугольный
                using (var canvas = document.BeginPage(pageWidth, pageHeight))
                {
                    canvas.Clear(SKColors.White);
                    using (var helper = new TriangleHelper())
                    {
                        // === 3. Остроугольный ===
                        SKPoint[]? pts3 = helper.Ostrougolny(canvas, col1Left, row2Top, col1Right, row2Bottom);
                        if (pts3 != null)
                        {
                            helper.DrawMidline(canvas, pts3, 2, "D1", "E1");
                            helper.DrawMidline(canvas, pts3, 0, "D2", "E2");
                            helper.DrawMidline(canvas, pts3, 1, "D3", "E3");
                        }
                        // === 4. Тупоугольный ===
                        SKPoint[]? pts4 = helper.Tupougolny(canvas, col2Left, row2Top, col2Right, row2Bottom);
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

                            for (int i = 0; i < vertexPairs.Length; i++)
                            {
                                var (v1, v2, pairName) = vertexPairs[i];

                                float top = margin + i * (cellH + gap);
                                float bottom = top + cellH;

                                // 1. Рисуем остроугольный треугольник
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
        private static readonly (string Id, string[] Input)[] CircleAnglesExamples =
        [
            ("1.6.1", ["35"]),
            ("1.6.2", ["60"]),
            ("1.6.3", ["110"]),
            ("1.6.4", ["35"]),
            ("1.6.5", ["2/3"]),
            ("1.6.6", ["110", "120"]),
            ("1.6.7", ["35"]),
            ("1.6.8", ["50"]),
            ("1.6.9", ["40"]),
            ("1.6.10", ["100"]),
            ("1.6.11", ["54", "138"]),
        ];

        private static readonly (string Id, string[] Input)[] CirclePolygonsExamples =
        [
            ("1.7.1", ["12", "13", "11"]),
            ("1.7.2", ["8", "15"]),
            ("1.7.3", ["54", "12"]),
            ("1.7.4", ["50", "15"]),
            ("1.7.5", ["8", "13"]),
            ("1.8.1", ["32", "47"]),
            ("1.8.2", ["96", "40"]),
            ("1.8.3", ["105", "46"]),
            ("1.8.4", ["72"]),
            ("1.8.5", ["84", "119"]),
            ("1.8.6", ["105", "133"]),
            ("1.9.1", ["12√3", "60"]),
        ];

        public static void CircleIllustrationsTester() =>
            DrawIllustrationExamples(CircleExamplesPdf, [.. CircleAnglesExamples, .. CirclePolygonsExamples], CircleIllustration.Draw);

        public static void CircleAnglesTester() => DrawIllustrationExamples("ski_circle_angles.pdf", CircleAnglesExamples, CircleIllustration.Draw);

        public static void CirclePolygonsTester() => DrawIllustrationExamples("ski_circle_polygons.pdf", CirclePolygonsExamples, CircleIllustration.Draw);

        private static void DrawIllustrationExamples(string path, (string Id, string[] Input)[] examples,
            Action<SKCanvas, SKRect, TaskData> draw)
        {
            const float pageWidth = 842;
            const float pageHeight = 595;
            const float margin = 28;
            const float gap = 20;
            const int columns = 2;
            const int rows = 2;
            const int perPage = columns * rows;
            const float cellWidth = (pageWidth - 2 * margin - gap) / columns;
            const float cellHeight = (pageHeight - 2 * margin - gap) / rows;

            using var document = SKDocument.CreatePdf(path);
            using var font = new SKFont { Size = 14 };
            using var paint = new SKPaint { Color = SKColors.Black, IsAntialias = true };

            for (int start = 0; start < examples.Length; start += perPage)
            {
                var canvas = document.BeginPage(pageWidth, pageHeight);
                canvas.Clear(SKColors.White);
                int count = Math.Min(perPage, examples.Length - start);
                for (int cell = 0; cell < count; cell++)
                {
                    var (id, input) = examples[start + cell];
                    float left = margin + cell % columns * (cellWidth + gap);
                    float top = margin + cell / columns * (cellHeight + gap);
                    canvas.DrawText(id, left, top + 14, font, paint);
                    var area = new SKRect(left, top + 17, left + cellWidth, top + cellHeight);
                    draw(canvas, area, new TaskData { ID = id, InputData = input });
                }
                document.EndPage();
            }

            document.Close();
        }

        public static void PolyhedronTester()
        {
            (string Id, string Title)[] tasks =
            [
                ("3.1.4", "Площадь поверхности"),
                ("3.1.8", "Объём"),
            ];

            const float pageWidth = 842;
            const float pageHeight = 595;
            const float margin = 34;
            const float gridTop = 72;
            const float gap = 24;
            const int columns = 2;
            const int rows = 2;
            const int perPage = columns * rows;
            const float cellWidth = (pageWidth - 2 * margin - gap) / columns;
            const float cellHeight = (pageHeight - gridTop - margin - gap) / rows;

            using var document = SKDocument.CreatePdf(PolyhedronExamplesPdf);
            using var headingFont = new SKFont { Size = 21 };
            using var captionFont = new SKFont { Size = 12 };
            using var textPaint = new SKPaint { Color = SKColors.Black, IsAntialias = true };

            foreach (var (id, title) in tasks)
            {
                var examples = PolyhedronTaskVariants.ForTask(id);
                for (int start = 0; start < examples.Count; start += perPage)
                {
                    var canvas = document.BeginPage(pageWidth, pageHeight);
                    canvas.Clear(SKColors.White);
                    canvas.DrawText($"{id}  {title}", margin, 48, headingFont, textPaint);

                    int count = Math.Min(perPage, examples.Count - start);
                    for (int cell = 0; cell < count; cell++)
                    {
                        int index = start + cell;
                        float left = margin + (cell % columns) * (cellWidth + gap);
                        float top = gridTop + (cell / columns) * (cellHeight + gap);
                        canvas.DrawText($"{index + 1}. {DescribePolyhedron(examples[index])}", left, top + 14, captionFont, textPaint);

                        var task = new TaskData { ID = id, InputData = examples[index].ToInputData() };
                        var area = new SKRect(left, top + 20, left + cellWidth, top + cellHeight);
                        PolyhedronIllustration.Draw(canvas, area, task);
                    }

                    document.EndPage();
                }
            }

            document.Close();
        }

        private static string DescribePolyhedron(OrthogonalPrism shape)
        {
            var left = shape.Sections[0];
            var right = shape.Sections[^1];
            if (shape.Sections.Count == 2)
            {
                string orientation = shape.Width < Math.Max(left.Height, right.Height) ? "стоя" : "на боку";
                string step = left.Height < right.Height ? "слева" : "справа";
                return $"Г — {orientation}, ступенька {step}";
            }

            string wide = left.Width > right.Width ? "слева" : "справа";
            return shape.Sections[1].Height > left.Height
                ? $"Т — широкий выступ {wide}"
                : $"П — широкая стойка {wide}";
        }

        public static void CylinderTaskIllustrationsTester() =>
            DrawIllustrationExamples("ski_cylinder_tasks.pdf",
                Enumerable.Range(1, 8).Select(number => ($"3.5.{number}", Array.Empty<string>())).ToArray(),
                (canvas, area, task) => CylinderTaskIllustration.Draw(canvas, area, task.ID));

        public static void ConeTaskIllustrationsTester() =>
            DrawIllustrationExamples("ski_cone_tasks.pdf",
                Enumerable.Range(1, 12).Select(number => ($"3.4.{number}", Array.Empty<string>())).ToArray(),
                (canvas, area, task) => ConeTaskIllustration.Draw(canvas, area, task.ID));

        public static void SphereTaskIllustrationsTester() =>
            DrawIllustrationExamples("ski_sphere_tasks.pdf",
                [
                    .. Enumerable.Range(1, 4).Select(number => ($"3.6.{number}", Array.Empty<string>())),
                    .. Enumerable.Range(1, 3).Select(number => ($"3.8.{number}", Array.Empty<string>()))
                ],
                (canvas, area, task) => SphereTaskIllustration.Draw(canvas, area, task.ID));

        public static void PyramidTaskIllustrationsTester() =>
            DrawIllustrationExamples("ski_pyramid_tasks.pdf",
                Enumerable.Range(1, 12).Select(number => ($"3.3.{number}", Array.Empty<string>())).ToArray(),
                (canvas, area, task) => PyramidTaskIllustration.Draw(canvas, area, task.ID));

        public static void PrismTaskIllustrationsTester() =>
            DrawIllustrationExamples("ski_prism_tasks.pdf",
                Enumerable.Range(1, 10).Select(number => ($"3.2.{number}", Array.Empty<string>())).ToArray(),
                (canvas, area, task) => PrismTaskIllustration.Draw(canvas, area, task.ID));

        public static void BoxTaskIllustrationsTester() =>
            DrawIllustrationExamples("ski_box_tasks.pdf",
            [
                ("3.1.1", []),
                ("3.1.2", []),
                ("3.1.3", []),
                ("3.1.5", ["BC₁", "A₁B₁"]),
                ("3.1.5", ["CB₁", "AD"]),
                ("3.1.5", ["CD₁", "BC₁"]),
                ("3.1.6", []),
                ("3.1.7", []),
                ("3.1.9", ["8", "5", "4", "A, B, C, A₁, B₁, C₁"]),
                ("3.1.9", ["6", "5", "4", "A, B, C, D, A₁, B₁"]),
                ("3.1.9", ["3", "4", "5", "A, D₁, A₁, B, C₁, B₁"]),
                ("3.1.9", ["4", "7", "3", "A, B, C, D, B₁"]),
                ("3.1.9", ["3", "6", "5", "A, B, C, D, A₁"]),
                ("3.1.9", ["9", "7", "6", "A, B, C, B₁"]),
                ("3.1.10", []),
                ("3.1.11", []),
                ("3.1.12", []),
            ],
            (canvas, area, task) => BoxTaskIllustration.Draw(canvas, area, task.ID, task.InputData));

        public static void BoxDiagonalsTester()
        {
            const float pageWidth = 595;
            const float pageHeight = 842;
            const float margin = 50;
            const float gap = 50;

            float areaLeft = margin;
            float areaTop = margin;
            float areaRight = pageWidth - margin;
            float areaBottom = pageHeight - margin;

            int cols = 2;
            int rows = 2;
            float cellW = (areaRight - areaLeft - (cols - 1) * gap) / cols;
            float cellH = (areaBottom - areaTop - (rows - 1) * gap) / rows;

            using (var document = SKDocument.CreatePdf("ski_box_diagonals.pdf"))
            {
                using (var canvas = document.BeginPage(pageWidth, pageHeight))
                {
                    canvas.Clear(SKColors.White);

                    (float left, float top, float right, float bottom) Cell(int col, int row)
                    {
                        float l = areaLeft + col * (cellW + gap);
                        float t = areaTop + row * (cellH + gap);
                        return (l, t, l + cellW, t + cellH);
                    }

                    // 1. Задача 1: DD1=2, C1D1=6, B1C1=3 → AC1
                    //    Значит Height=2, Width(C1D1=AB)=6, Depth(B1C1=AD)=3
                    {
                        var c = Cell(0, 0);
                        var helper = new BoxHelper(width: 6, depth: 3, height: 2);
                        var mesh = helper.DrawBox(canvas, c.left, c.top, c.right, c.bottom, out var cam);
                        helper.DrawDiagonal(canvas, mesh, cam, from: 0, to: 6); // A → C1
                    }

                    // 2. Задача 4: CC1=4, A1B1=1, BC=8 → DB1
                    //    Height=4, Width=1, Depth=8
                    {
                        var c = Cell(1, 0);
                        var helper = new BoxHelper(width: 1, depth: 8, height: 4);
                        var mesh = helper.DrawBox(canvas, c.left, c.top, c.right, c.bottom, out var cam);
                        helper.DrawDiagonal(canvas, mesh, cam, from: 3, to: 5); // D → B1
                    }

                    // 3. Задача 9: куб, диагональ 12
                    {
                        var c = Cell(0, 1);
                        var helper = BoxHelper.Cube(4);
                        var mesh = helper.Build();
                        var cam = new Camera3D { AngleDeg = 55f, DepthScale = 0.4f };
                        mesh.FitCamera(cam, c.left, c.top, c.right, c.bottom, padding: 16f);
                        mesh.DrawWireframe(canvas, cam);
                        mesh.DrawLabels(canvas, cam);
                        helper.DrawDiagonal(canvas, mesh, cam, 0, 6);
                    }

                    // 4. Задача 30: правильная 4-угольная призма, BD1=2AD.
                    //    Пусть AD=a=2, тогда BD1=4, значит высота h: sqrt(a²+a²+h²)=4 → h=√(16-8)=√8≈2.83.
                    //    Пока просто рисуем призму с двумя диагоналями DB1 и AC1.
                    {
                        var c = Cell(1, 1);
                        float a = 2f;
                        float h = (float)Math.Sqrt(8);
                        var helper = new BoxHelper(width: a, depth: a, height: h);
                        var mesh = helper.DrawBox(canvas, c.left, c.top, c.right, c.bottom, out var cam);
                        // DB1: D=3 → B1=5; AC1: A=0 → C1=6
                        helper.DrawDiagonalPair(canvas, mesh, cam, 3, 5, 0, 6);
                    }

                    document.EndPage();
                }
                document.Close();
            }
        }
    }
}