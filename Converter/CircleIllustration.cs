using Core;
using SkiaSharp;
using System.Numerics;

namespace Converter;

public static class CircleIllustration
{
    private const int Width = 620;
    private const int Height = 420;

    public static byte[] GeneratePng(TaskData task)
    {
        using var surface = SKSurface.Create(new SKImageInfo(Width, Height));
        surface.Canvas.Clear(SKColors.White);
        Draw(surface.Canvas, new SKRect(0, 0, Width, Height), task);
        using var image = surface.Snapshot();
        using var png = image.Encode(SKEncodedImageFormat.Png, 100);
        return png.ToArray();
    }

    public static void Draw(SKCanvas canvas, SKRect area, TaskData task)
    {
        ArgumentNullException.ThrowIfNull(task);
        if (area.Width <= 0 || area.Height <= 0)
            throw new ArgumentException("Область чертежа должна иметь положительные размеры.", nameof(area));

        string[] data = task.InputData;
        float Value(int index) => (float)Parser.ParseTrig(data[index]);
        string Degrees(int index) => data[index] + "°";

        Diagram diagram = task.ID switch
        {
            "1.6.1" or "1.6.2" => ChordAngles(2 * Value(0), showCenter: true),
            "1.6.3" => Diameters(Value(0), askCentralAngle: false, Degrees(0)),
            "1.6.4" => Diameters(180 - 2 * Value(0), askCentralAngle: true, Degrees(0)),
            "1.6.5" => ChordAngles(360 * Value(0), arcText: data[0]),
            "1.6.6" => ThreeArcs(Value(0), Value(1), Degrees(0), Degrees(1)),
            "1.6.7" => TangentAndRadius(90 - Value(0), angleText: Degrees(0)),
            "1.6.8" => TangentAndRadius(Value(0), arcText: Degrees(0)),
            "1.6.9" => TangentAndRadius(90 - Value(0), angleText: Degrees(0), secondIntersection: true),
            "1.6.10" => TwoTangents(Value(0), Degrees(0)),
            "1.6.11" => TwoSecants(Value(0), Value(1), Degrees(0), Degrees(1)),
            "1.7.1" => TangentialQuadrilateral(Value(0), Value(1), Value(2), data[0], data[1], data[2]),
            "1.7.2" => OppositeSides(Value(0), Value(1), data[0], data[1]),
            "1.7.3" => OppositeSides(Value(1), Value(0) / 2 - Value(1), data[1], null),
            "1.7.4" => TangentialTrapezoid(Value(0) / 2 - Value(1), Value(1),
                Value(0) / 2 - Value(1), null, data[1], rightAngle: true),
            "1.7.5" => TangentialTrapezoid(Value(0), Value(1),
                Math.Min(Value(0), Value(1)) * 0.65f, data[0], data[1]),
            "1.8.1" => CyclicDiagonals(Value(0), Value(1), task.ID, Degrees(0), Degrees(1)),
            "1.8.2" => CyclicDiagonals(Value(0) - Value(1), Value(1), task.ID, Degrees(0), Degrees(1)),
            "1.8.3" => CyclicDiagonals(Value(1), Value(0) - Value(1), task.ID, Degrees(0), Degrees(1)),
            "1.8.4" => OppositeAngles(Value(0), Degrees(0)),
            "1.8.5" or "1.8.6" => AdjacentAngles(Value(0), Value(1), Degrees(0), Degrees(1)),
            "1.9.1" => ChordAngles(2 * Value(1), showCenter: true, chordText: data[0], angleText: Degrees(1)),
            _ => throw new ArgumentException("Нет чертежа окружности для этой задачи.", nameof(task))
        };

        float scale = Math.Min(area.Width / Width, area.Height / Height);
        canvas.Save();
        try
        {
            canvas.Translate(area.MidX - Width * scale / 2, area.MidY - Height * scale / 2);
            canvas.Scale(scale);
            diagram.Draw(canvas);
        }
        finally
        {
            canvas.Restore();
        }
    }

    private static Diagram ChordAngles(float arc, bool showCenter = false, string? arcText = null,
        string? chordText = null, string? angleText = null)
    {
        var diagram = new Diagram();
        float start = 90 - arc / 2;
        diagram.OnCircle("A", start);
        diagram.OnCircle("B", start + arc);
        diagram.OnCircle("C", 270);
        if (showCenter)
            diagram.Point("O", Vector2.Zero);
        if (showCenter && chordText is null)
        {
            diagram.Connect("AOB");
            diagram.Angle("AOB");
        }
        diagram.Connect("ACB");
        diagram.Angle("ACB", angleText);
        if (chordText is null)
            diagram.Arc(start, arc, arcText);
        else
        {
            diagram.Connect("AB");
            diagram.Length("AB", chordText);
            diagram.Connect("OA");
        }
        return diagram;
    }

    private static Diagram Diameters(float central, bool askCentralAngle, string givenAngle)
    {
        var diagram = new Diagram();
        const float start = 25;
        diagram.OnCircle("A", start);
        diagram.OnCircle("B", start + 180 - central);
        diagram.OnCircle("C", start + 180);
        diagram.OnCircle("D", start + 360 - central);
        diagram.Point("O", Vector2.Zero);
        diagram.Connect("AC");
        diagram.Connect("BD");
        diagram.Connect("CB");
        diagram.Angle("AOD", askCentralAngle ? null : givenAngle);
        diagram.Angle("ACB", askCentralAngle ? givenAngle : null);
        return diagram;
    }

    private static Diagram ThreeArcs(float ac, float bc, string acText, string bcText)
    {
        var diagram = new Diagram();
        const float start = 25;
        diagram.OnCircle("A", start);
        diagram.OnCircle("C", start + ac);
        diagram.OnCircle("B", start + ac + bc);
        diagram.Connect("ACB");
        diagram.Angle("ACB");
        diagram.Arc(start, ac, acText);
        diagram.Arc(start + ac, bc, bcText);
        return diagram;
    }

    private static Diagram TangentAndRadius(float arc, string? angleText = null,
        string? arcText = null, bool secondIntersection = false)
    {
        var diagram = new Diagram();
        diagram.OnCircle("A", arc);
        diagram.OnCircle("B", 0);
        diagram.Point("O", Vector2.Zero);
        diagram.Point("C", new Vector2(1 / Unit(arc).X, 0));
        diagram.Tangent("CA");
        diagram.Connect("AO");
        diagram.Angle("CAO", right: true);
        diagram.Angle("ACO", angleText);
        if (secondIntersection)
        {
            diagram.OnCircle("D", 180);
            diagram.Connect("CD");
            diagram.Arc(arc, 180 - arc);
        }
        else
        {
            diagram.Connect("CO");
            diagram.Arc(0, arc, arcText, labelInside: true);
        }
        return diagram;
    }

    private static Diagram TwoTangents(float arc, string arcText)
    {
        var diagram = new Diagram();
        diagram.OnCircle("A", arc / 2);
        diagram.OnCircle("B", -arc / 2);
        diagram.Point("O", Vector2.Zero);
        diagram.Point("C", new Vector2(1 / Unit(arc / 2).X, 0));
        diagram.Connect("AOB");
        diagram.Tangent("CA");
        diagram.Tangent("CB");
        diagram.Angle("OAC", right: true);
        diagram.Angle("OBC", right: true);
        diagram.Angle("ACB");
        diagram.Arc(-arc / 2, arc, arcText, labelInside: true);
        return diagram;
    }

    private static Diagram TwoSecants(float angle, float farArc, string angleText, string arcText)
    {
        var diagram = new Diagram();
        float nearArc = farArc - 2 * angle;
        var a = diagram.OnCircle("A", 180 + farArc / 2);
        var b = diagram.OnCircle("B", 180 - farArc / 2);
        var d = diagram.OnCircle("D", nearArc / 2);
        var e = diagram.OnCircle("E", -nearArc / 2);
        using var helper = new ImageHelper();
        var intersection = helper.GetLinesIntersection(new SKPoint(a.X, a.Y), new SKPoint(e.X, e.Y),
            new SKPoint(b.X, b.Y), new SKPoint(d.X, d.Y))
            ?? throw new ArgumentException("Секущие должны пересекаться.");
        diagram.Point("C", new Vector2(intersection.X, intersection.Y));
        diagram.Connect("ACB");
        diagram.Connect("AD");
        diagram.Angle("ACB", angleText);
        diagram.Angle("DAE");
        diagram.Arc(180 - farArc / 2, farArc, arcText);
        return diagram;
    }

    private static Diagram TangentialQuadrilateral(float ab, float bc, float da,
        string? abText, string? bcText, string? daText)
    {
        // Выбираем длины касательных из A, B, C и D. Четвёртая сторона определяется по теореме Пито.
        float min = Math.Max(0, ab - bc);
        float max = Math.Min(ab, da);
        float atA = (min + max) / 2;
        float[] tangent = [atA, ab - atA, bc - ab + atA, da - atA];

        // Подбираем радиус так, чтобы четыре поворота между касательными давали полный оборот.
        float low = 0;
        float high = tangent.Sum();
        for (int i = 0; i < 32; i++)
        {
            float trial = (low + high) / 2;
            if (tangent.Sum(length => 2 * MathF.Atan(length / trial)) > 2 * MathF.PI)
                low = trial;
            else
                high = trial;
        }

        float radius = (low + high) / 2;
        var diagram = new Diagram(radius: radius);
        float normal = 150;
        for (int i = 0; i < tangent.Length; i++)
        {
            float halfTurn = MathF.Atan(tangent[i] / radius) * 180 / MathF.PI;
            diagram.Point("ABCD"[i].ToString(), Unit(normal + halfTurn) * MathF.Sqrt(radius * radius + tangent[i] * tangent[i]));
            normal += 2 * halfTurn;
        }

        diagram.Connect("ABCDA");
        diagram.Length("AB", abText);
        diagram.Length("BC", bcText);
        diagram.Length("DA", daText);
        return diagram;
    }

    private static Diagram OppositeSides(float ab, float cd, string abText, string? cdText)
    {
        float leg = (ab + cd) / 2;
        var diagram = TangentialQuadrilateral(ab, leg, leg, abText, null, null);
        diagram.Length("CD", cdText);
        return diagram;
    }

    private static Diagram TangentialTrapezoid(float left, float right, float height,
        string? leftText, string? rightText, bool rightAngle = false)
    {
        float leftInset = MathF.Sqrt(Math.Max(0, left * left - height * height));
        float rightInset = MathF.Sqrt(Math.Max(0, right * right - height * height));
        float baseWidth = (left + right + leftInset + rightInset) / 2;
        var diagram = new Diagram(new Vector2((left + leftInset) / 2, height / 2), height / 2);
        diagram.Point("A", Vector2.Zero);
        diagram.Point("B", new Vector2(leftInset, height));
        diagram.Point("C", new Vector2(baseWidth - rightInset, height));
        diagram.Point("D", new Vector2(baseWidth, 0));
        diagram.Connect("ABCDA");
        diagram.Length("AB", leftText);
        diagram.Length("CD", rightText);
        if (rightAngle)
            diagram.Angle("BAD", right: true);
        return diagram;
    }

    private static Diagram CyclicDiagonals(float abd, float cad, string id, string first, string second)
    {
        var diagram = new Diagram();
        const float start = 25;
        float occupied = 2 * (abd + cad);
        diagram.OnCircle("A", start);
        diagram.OnCircle("D", start + 2 * abd);
        diagram.OnCircle("C", start + occupied);
        diagram.OnCircle("B", start + (360 + occupied) / 2);
        diagram.Connect("ABCDA");
        diagram.Connect("AC");
        diagram.Connect("BD");
        diagram.Angle("ABD", id == "1.8.1" ? first : id == "1.8.3" ? second : null);
        diagram.Angle("CAD", id == "1.8.3" ? null : second);
        if (id != "1.8.1")
            diagram.Angle("ABC", first);
        return diagram;
    }

    private static Diagram OppositeAngles(float a, string angle)
    {
        var diagram = new Diagram();
        diagram.OnCircle("A", 270);
        diagram.OnCircle("B", 90 - a);
        diagram.OnCircle("C", 90);
        diagram.OnCircle("D", 90 + a);
        diagram.Connect("ABCDA");
        diagram.Angle("BAD", angle);
        diagram.Angle("BCD");
        return diagram;
    }

    private static Diagram AdjacentAngles(float a, float b, string aText, string bText)
    {
        // Дуги BC+CD и CD+DA стягивают углы при A и B.
        float cd = (Math.Max(0, 2 * (a + b) - 360) + 2 * Math.Min(a, b)) / 2;
        float bc = 2 * a - cd;
        float ab = 360 - 2 * b - bc;
        var diagram = new Diagram();
        const float start = 35;
        diagram.OnCircle("A", start);
        diagram.OnCircle("B", start + ab);
        diagram.OnCircle("C", start + ab + bc);
        diagram.OnCircle("D", start + ab + bc + cd);
        diagram.Connect("ABCDA");
        diagram.Angle("BAD", aText);
        diagram.Angle("ABC", bText);
        return diagram;
    }

    private static Vector2 Unit(float degrees)
    {
        float radians = degrees * MathF.PI / 180;
        return new Vector2(MathF.Cos(radians), MathF.Sin(radians));
    }

    private sealed class Diagram(Vector2 center = default, float radius = 1)
    {
        private readonly Dictionary<string, Vector2> points = new();
        private readonly List<(Vector2 Start, Vector2 End)> lines = new();
        private readonly List<(float Start, float Sweep, string? Text, bool LabelInside)> arcs = new();
        private readonly List<(string Name, string? Text, bool Right)> angles = new();
        private readonly List<(string Side, string Text)> lengths = new();

        public void Point(string name, Vector2 point) => points.Add(name, point);

        public Vector2 OnCircle(string name, float angle)
        {
            Vector2 point = center + radius * Unit(angle);
            Point(name, point);
            return point;
        }

        public void Connect(string path)
        {
            for (int i = 1; i < path.Length; i++)
                lines.Add((At(path[i - 1]), At(path[i])));
        }

        public void Tangent(string segment)
        {
            Vector2 start = At(segment[0]);
            Vector2 contact = At(segment[1]);
            Vector2 direction = Vector2.Normalize(contact - start);
            lines.Add((start, contact + direction * (radius * 0.35f)));
        }

        public void Angle(string name, string? text = null, bool right = false) => angles.Add((name, text, right));
        public void Arc(float start, float sweep, string? text = null, bool labelInside = false) =>
            arcs.Add((start, sweep, text, labelInside));

        public void Length(string side, string? text)
        {
            if (text is not null)
                lengths.Add((side, text));
        }

        private Vector2 At(char name) => points[name.ToString()];

        public void Draw(SKCanvas canvas)
        {
            Vector2 min = center - new Vector2(radius);
            Vector2 max = center + new Vector2(radius);
            foreach (Vector2 point in points.Values.Concat(lines.Select(line => line.End)))
            {
                min = Vector2.Min(min, point);
                max = Vector2.Max(max, point);
            }
            Vector2 middle = (min + max) / 2;
            float scale = Math.Min((Width - 120) / (max.X - min.X), (Height - 108) / (max.Y - min.Y));

            using var stroke = new SKPaint { Color = SKColors.Black, Style = SKPaintStyle.Stroke, StrokeWidth = 2, IsAntialias = true };
            using var accent = new SKPaint { Color = SKColors.Black, Style = SKPaintStyle.Stroke, StrokeWidth = 3.5f, IsAntialias = true };
            using var paint = new SKPaint { Color = SKColors.Black, TextAlign = SKTextAlign.Center, TextSize = 18, IsAntialias = true };
            using var font = new SKFont { Size = 18 };
            using var markers = new AnglesMarkersHelper();
            var labels = new List<SKRect>();

            SKPoint origin = Project(center);
            float r = radius * scale;
            canvas.DrawCircle(origin, r, stroke);
            var projectedLines = lines.Select(line => (Start: Project(line.Start), End: Project(line.End))).ToArray();
            foreach (var (start, end) in projectedLines)
                canvas.DrawLine(start, end, stroke);
            foreach (var (start, sweep, _, _) in arcs)
            {
                using var path = new SKPath();
                path.AddArc(new SKRect(origin.X - r, origin.Y - r, origin.X + r, origin.Y + r), -start, -sweep);
                canvas.DrawPath(path, accent);
            }

            foreach (var (name, point) in points)
            {
                SKPoint pixel = Project(point);
                bool close = points.Values.Any(other => other != point && Vector2.Distance(point, other) * scale < 7);
                canvas.DrawCircle(pixel, close ? 1.4f : 2.5f, paint);
                PlaceLabel(name, point, point == center ? new Vector2(-1, -1) : point - center, 16);
            }

            var marksAtVertex = new Dictionary<char, int>();
            foreach (var (name, text, right) in angles)
            {
                Vector2 vertex = At(name[1]);
                Vector2 first = At(name[0]) - vertex;
                Vector2 second = At(name[2]) - vertex;
                float length = Math.Min(first.Length(), second.Length()) * scale;
                int previousMarks = marksAtVertex.GetValueOrDefault(name[1]);
                marksAtVertex[name[1]] = previousMarks + 1;
                float mark = Math.Min(18 + 8 * previousMarks, length * 0.38f);
                if (mark < 4)
                    continue;

                if (right)
                    markers.DrawRightAngleMark(canvas, Project(vertex), Project(At(name[0])), Project(At(name[2])), mark * 0.6f);
                else
                    markers.DrawAngleArc(canvas, Project(vertex), Project(At(name[0])), Project(At(name[2])), radius: mark);

                if (text is not null)
                    PlaceLabel(text, vertex, Vector2.Normalize(first) + Vector2.Normalize(second), mark + 15);
            }

            foreach (var (start, sweep, text, labelInside) in arcs)
            {
                if (text is null)
                    continue;
                Vector2 outward = Unit(start + sweep / 2);
                PlaceLabel(text, center + radius * outward, labelInside ? -outward : outward, 18);
            }
            foreach (var (side, text) in lengths)
            {
                Vector2 a = At(side[0]);
                Vector2 b = At(side[1]);
                Vector2 normal = new(-(b - a).Y, (b - a).X);
                Vector2 midpoint = (a + b) / 2;
                if (Vector2.Dot(normal, midpoint - center) < 0)
                    normal = -normal;
                PlaceLabel(text, midpoint, normal, 14);
            }

            SKPoint Project(Vector2 point) => new(Width / 2f + (point.X - middle.X) * scale,
                Height / 2f - (point.Y - middle.Y) * scale);

            void PlaceLabel(string text, Vector2 anchor, Vector2 direction, float distance)
            {
                direction = direction.LengthSquared() > 0.00001f ? Vector2.Normalize(direction) : Vector2.UnitY;
                var tangent = new Vector2(-direction.Y, direction.X);
                SKPoint pixel = Project(anchor);
                float halfWidth = paint.MeasureText(text) / 2 + 2;
                SKRect? fallback = null;
                foreach (int offset in new[] { 0, 1, -1, 2, -2, 3, -3 })
                foreach (int extra in new[] { 0, 9, 18, 28, 40 })
                {
                    Vector2 shift = direction * (distance + extra) + tangent * (offset * 12);
                    float x = pixel.X + shift.X;
                    float y = pixel.Y - shift.Y;
                    var bounds = new SKRect(x - halfWidth, y - 10, x + halfWidth, y + 10);
                    if (bounds.Left < 2 || bounds.Right > Width - 2 || bounds.Top < 2 || bounds.Bottom > Height - 2 ||
                        labels.Any(label => label.IntersectsWith(bounds)))
                        continue;

                    fallback ??= bounds;
                    if (CrossesCircle(bounds) || projectedLines.Any(line => CrossesSegment(bounds, line.Start, line.End)))
                        continue;
                    PaintLabel(bounds);
                    return;
                }

                if (fallback is SKRect best)
                    PaintLabel(best);

                void PaintLabel(SKRect bounds)
                {
                    labels.Add(bounds);
                    canvas.DrawText(text, bounds.MidX, bounds.MidY + 6, font, paint);
                }
            }

            bool CrossesCircle(SKRect bounds)
            {
                float dx = Math.Abs(origin.X - bounds.MidX);
                float dy = Math.Abs(origin.Y - bounds.MidY);
                float w = bounds.Width / 2;
                float h = bounds.Height / 2;
                float nearX = Math.Max(0, dx - w);
                float nearY = Math.Max(0, dy - h);
                float farX = dx + w;
                float farY = dy + h;
                return nearX * nearX + nearY * nearY <= r * r && farX * farX + farY * farY >= r * r;
            }

            static bool CrossesSegment(SKRect bounds, SKPoint a, SKPoint b)
            {
                if (Math.Max(a.X, b.X) < bounds.Left || Math.Min(a.X, b.X) > bounds.Right ||
                    Math.Max(a.Y, b.Y) < bounds.Top || Math.Min(a.Y, b.Y) > bounds.Bottom)
                    return false;

                float dx = b.X - a.X;
                float dy = b.Y - a.Y;
                float cross = dx * (bounds.MidY - a.Y) - dy * (bounds.MidX - a.X);
                return Math.Abs(cross) <= (Math.Abs(dx) * bounds.Height + Math.Abs(dy) * bounds.Width) / 2;
            }
        }
    }
}
