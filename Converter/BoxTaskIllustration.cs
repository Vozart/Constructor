using SkiaSharp;

namespace Converter;

public static class BoxTaskIllustration
{
    public static void Draw(SKCanvas canvas, SKRect area, string taskId, string[]? inputData = null)
    {
        using var helper = taskId switch
        {
            "3.1.2" or "3.1.5" or "3.1.10" or "3.1.11" => BoxHelper.Cube(2),
            "3.1.6" => new BoxHelper(2, 2, 2 * MathF.Sqrt(2)),
            "3.1.12" => new BoxHelper(2, 2, 2.6f),
            _ => new BoxHelper(3, 2.4f, 1.9f)
        };
        using var mesh = helper.Build();
        var vertices = mesh.Labels.Zip(mesh.Vertices, (name, point) => (name, point))
            .ToDictionary(vertex => vertex.name, vertex => vertex.point);
        string[] paths = taskId switch
        {
            "3.1.1" => ["D D1 C1 B1", "A C1"],
            "3.1.2" => ["A C1"],
            "3.1.3" => ["A B C1 D1 A"],
            "3.1.5" => CubeLines(inputData),
            "3.1.6" => ["B D1", "D B1", "A C1"],
            "3.1.7" => ["A1 D1", "A C"],
            "3.1.9" => PolyhedronEdges(inputData),
            "3.1.10" or "3.1.11" => CornerPrism(vertices),
            "3.1.12" => ["A B C A", "A A1 B1 B", "A1 C B1"],
            _ => throw new ArgumentException("Нет схемы параллелепипеда для этой задачи.", nameof(taskId))
        };

        var camera = new Camera3D { AngleDeg = taskId == "3.1.6" ? 32 : 58 };
        mesh.FitCamera(camera, area.Left, area.Top, area.Right, area.Bottom, padding: 20);
        mesh._strokePaint.StrokeWidth = 1.3f;
        mesh._dashPaint.StrokeWidth = 1.15f;
        mesh.DrawWireframe(canvas, camera);

        using var dashPattern = SKPathEffect.CreateDash([6, 4], 0);
        using var hidden = new SKPaint
        {
            Color = SKColors.DimGray, StrokeWidth = 2.1f, PathEffect = dashPattern, IsAntialias = true
        };
        using var visible = new SKPaint { Color = SKColors.Black, StrokeWidth = 2.5f, IsAntialias = true };

        // Сначала наносим скрытые линии, чтобы видимые рёбра оставались сплошными в местах пересечения.
        var segments = new HashSet<(string First, string Second)>();
        foreach (string path in paths)
        {
            string[] names = path.Split(' ');
            for (int i = 1; i < names.Length; i++)
            {
                string a = names[i - 1];
                string b = names[i];
                segments.Add(string.CompareOrdinal(a, b) < 0 ? (a, b) : (b, a));
            }
        }

        foreach (var (start, end, onVisibleFace) in segments
            .Select(segment =>
            {
                var a = vertices[segment.First];
                var b = vertices[segment.Second];
                return (Start: a, End: b, Visible: OnVisibleFace(a, b));
            })
            .OrderBy(segment => segment.Visible))
        {
            canvas.DrawLine(camera.Project(start), camera.Project(end), onVisibleFace ? visible : hidden);
        }

        if (taskId is "3.1.10" or "3.1.11")
        {
            using var dot = new SKPaint { IsAntialias = true };
            foreach (string name in new[] { "M", "N", "M1", "N1" })
            {
                var point = vertices[name];
                dot.Color = OnVisibleFace(point, point) ? SKColors.Black : SKColors.DimGray;
                canvas.DrawCircle(camera.Project(point), 2.5f, dot);
            }
        }
        else if (taskId != "3.1.2")
        {
            // В проекции подпись B₁ легко попадает на ребро B₁C₁.
            mesh.Labels[Array.IndexOf(mesh.Labels, "B1")] = "";
            mesh.DrawLabels(canvas, camera);
            SKPoint corner = camera.Project(vertices["B1"]);
            using var labelTypeface = SKTypeface.FromFamilyName("Segoe UI");
            using var labelFont = new SKFont { Size = mesh._font.Size, Typeface = labelTypeface };
            var labelPosition = taskId == "3.1.1"
                ? new SKPoint(corner.X + 6, corner.Y + 11)
                : new SKPoint(corner.X - 16, corner.Y - 6);
            canvas.DrawText("B₁", labelPosition.X, labelPosition.Y, labelFont, mesh._textPaint);
        }

        // В косоугольной проекции Camera3D видны передняя, правая и верхняя грани.
        bool OnVisibleFace(Point3D a, Point3D b) =>
            (a.Z == 0 && b.Z == 0) ||
            (a.X == helper.Width && b.X == helper.Width) ||
            (a.Y == helper.Height && b.Y == helper.Height);
    }

    private static string[] CubeLines(string[]? data)
    {
        if (data is null || data.Length == 0)
            return ["B C1", "A1 B"];

        return [SplitLine(data[0]), SplitLine(data[1])];

        static string SplitLine(string line)
        {
            string name = line.Replace('₁', '1');
            int firstLength = name.Length > 1 && name[1] == '1' ? 2 : 1;
            return name.Insert(firstLength, " ");
        }
    }

    private static string[] PolyhedronEdges(string[]? data)
    {
        // Старые задачи этого типа содержали только размеры и всегда описывали первую призму.
        string[] vertices = data is { Length: >= 4 }
            ? data[3].Replace('₁', '1').Split(',', StringSplitOptions.TrimEntries)
            : ["A", "B", "C", "A1", "B1", "C1"];
        Array.Sort(vertices, StringComparer.Ordinal);

        return string.Join(" ", vertices) switch
        {
            "A A1 B B1 C C1" => ["A B C A", "A1 B1 C1 A1", "A A1", "B B1", "C C1"],
            "A A1 B B1 C D" => ["A B C D A", "A1 B1", "A A1 D", "B B1 C"],
            "A A1 B B1 C1 D1" => ["A A1 D1 A", "B B1 C1 B", "A B", "A1 B1", "D1 C1"],
            "A A1 B C D" => ["A B C D A", "A1 A", "A1 B", "A1 C", "A1 D"],
            "A B B1 C D" => ["A B C D A", "B1 A", "B1 B", "B1 C", "B1 D"],
            "A B B1 C" => ["A B C A", "B1 A", "B1 B", "B1 C"],
            _ => throw new ArgumentException("Неизвестный набор вершин многогранника.", nameof(data))
        };
    }

    private static string[] CornerPrism(Dictionary<string, Point3D> vertices)
    {
        vertices.Add("M", (vertices["A"] + vertices["B"]) * 0.5f);
        vertices.Add("N", (vertices["A"] + vertices["D"]) * 0.5f);
        vertices.Add("M1", (vertices["A1"] + vertices["B1"]) * 0.5f);
        vertices.Add("N1", (vertices["A1"] + vertices["D1"]) * 0.5f);
        return ["A M N A", "A1 M1 N1 A1", "A A1", "M M1", "N N1"];
    }
}
