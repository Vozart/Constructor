using SkiaSharp;

namespace Converter;

public static class PrismTaskIllustration
{
    private const float Side = 2.4f;

    public static void Draw(SKCanvas canvas, SKRect area, string taskId)
    {
        var (bottom, height, labels, paths) = taskId switch
        {
            "3.2.1" or "3.2.2" => (
                new Point3D[] { new(0, 0, 0), new(Side, 0, 0), new(Side, 0, 1.8f) },
                2.8f, false, new[] { "A B C", "B B1" }),
            "3.2.3" => (RegularBase(3, 150), Side, true, new[] { "A A1", "B C1" }),
            "3.2.4" or "3.2.5" or "3.2.6" or "3.2.7" => (
                RegularBase(3, -90), 2.7f, false, new[] { "A M N A", "A1 M1 N1 A1", "A A1", "M M1", "N N1" }),
            "3.2.8" => (RegularBase(3, 30), 2.8f, true, new[] { "A B C A", "A C1 B", "C C1" }),
            "3.2.9" => (RegularBase(6, -90), Side, true, new[] { "F A", "D1 E1" }),
            "3.2.10" => (RegularBase(6, -90), 3.1f, true, new[] { "A B F A", "A1 B1 F1 A1", "A A1", "B B1", "F F1" }),
            _ => throw new ArgumentException("Нет схемы призмы для этой задачи.", nameof(taskId))
        };

        int count = bottom.Length;
        var rise = new Point3D(0, height, 0);
        Point3D[] points = [.. bottom, .. bottom.Select(point => point + rise)];
        string[] names = [.. "ABCDEF"[..count].Select(c => c.ToString())];
        names = [.. names, .. names.Select(name => name + "1")];
        var vertices = names.Zip(points).ToDictionary(pair => pair.First, pair => pair.Second);
        bool showCut = taskId is "3.2.4" or "3.2.5" or "3.2.6" or "3.2.7";
        if (showCut)
        {
            // Средняя линия основания отсекает треугольник у вершины A.
            vertices["M"] = (vertices["A"] + vertices["B"]) * 0.5f;
            vertices["N"] = (vertices["A"] + vertices["C"]) * 0.5f;
            vertices["M1"] = vertices["M"] + rise;
            vertices["N1"] = vertices["N"] + rise;
        }

        var camera = new Camera3D { AngleDeg = 58 };
        var projectedDepth = camera.Project(new Point3D(0, 0, 1)).X - camera.Project(default).X;
        var visibleSides = new bool[count];
        var edges = new List<(int, int)>();
        var hidden = new HashSet<(int, int)>();
        for (int i = 0; i < count; i++)
        {
            int next = (i + 1) % count;
            var edge = bottom[next] - bottom[i];
            // Вектор к камере в плоскости основания равен (projectedDepth, -1).
            visibleSides[i] = edge.X + edge.Z * projectedDepth > 0.0001f;
            edges.Add((i, next));
            edges.Add((i + count, next + count));
            edges.Add((i, i + count));
            if (!visibleSides[i])
                hidden.Add((i, next));
        }

        for (int i = 0; i < count; i++)
            if (!visibleSides[i] && !visibleSides[(i + count - 1) % count])
                hidden.Add((i, i + count));

        using var mesh = new Mesh3D(points, [], edges.ToArray(), names) { HiddenEdges = hidden };
        mesh._strokePaint.StrokeWidth = 1.3f;
        mesh._dashPaint.StrokeWidth = 1.15f;
        mesh.FitCamera(camera, area.Left, area.Top, area.Right, area.Bottom, padding: 20);
        mesh.DrawWireframe(canvas, camera);

        using var hiddenMark = mesh._dashPaint.Clone();
        hiddenMark.Color = SKColors.DimGray;
        hiddenMark.StrokeWidth = 2.1f;
        using var visibleMark = mesh._strokePaint.Clone();
        visibleMark.StrokeWidth = 2.5f;

        foreach (var (a, b, visible) in GetSegments(paths, vertices)
            .Select(edge => (edge.A, edge.B, Visible: IsVisible(edge.A, edge.B)))
            .OrderBy(edge => edge.Visible))
            canvas.DrawLine(camera.Project(a), camera.Project(b), visible ? visibleMark : hiddenMark);

        if (labels)
        {
            if (count == 6)
                mesh._font.Size = 12;

            // В передних вершинах верхнего основания радиальный сдвиг может положить подпись на ребро.
            (string Name, float X, float Y)[] offsets = taskId switch
            {
                "3.2.3" => [("B1", 6, 12)],
                "3.2.8" => [("C1", -8, -8)],
                _ => [("A1", 6, 12), ("B1", 6, 12)]
            };

            foreach (var (name, _, _) in offsets)
                mesh.Labels[Array.IndexOf(mesh.Labels, name)] = "";

            mesh.DrawLabels(canvas, camera);
            foreach (var (name, x, y) in offsets)
            {
                var corner = camera.Project(vertices[name]);
                canvas.DrawText(name.Replace('1', '₁'), corner.X + x, corner.Y + y, mesh._font, mesh._textPaint);
            }
        }

        if (showCut)
        {
            foreach (string name in new[] { "M", "N", "M1", "N1" })
            {
                var point = vertices[name];
                mesh._vertexPaint.Color = IsVisible(point, point) ? SKColors.Black : SKColors.DimGray;
                canvas.DrawCircle(camera.Project(point), 2.5f, mesh._vertexPaint);
            }
        }

        if (taskId is "3.2.1" or "3.2.2")
        {
            using var marker = new AnglesMarkersHelper();
            marker.DrawRightAngleMark(canvas, camera.Project(vertices["B1"]),
                camera.Project(vertices["A1"]), camera.Project(vertices["C1"]), 10);
            if (taskId == "3.2.1")
                marker.DrawRightAngleMark(canvas, camera.Project(vertices["B"]),
                    camera.Project(vertices["A"]), camera.Project(vertices["C"]), 10);
        }

        bool IsVisible(Point3D a, Point3D b)
        {
            if (a.Y == height && b.Y == height)
                return true;

            for (int i = 0; i < count; i++)
            {
                var start = bottom[i];
                var direction = bottom[(i + 1) % count] - start;
                if (visibleSides[i] && OnSide(a - start, direction) && OnSide(b - start, direction))
                    return true;
            }

            return false;
        }

        static bool OnSide(Point3D point, Point3D edge) =>
            MathF.Abs(edge.X * point.Z - edge.Z * point.X) < 0.0001f;
    }

    private static Point3D[] RegularBase(int count, float start)
    {
        float radius = Side / (2 * MathF.Sin(MathF.PI / count));
        return Enumerable.Range(0, count).Select(i =>
        {
            float angle = (start + 360f * i / count) * MathF.PI / 180;
            return new Point3D(radius * MathF.Cos(angle), 0, radius * MathF.Sin(angle));
        }).ToArray();
    }

    private static IEnumerable<(Point3D A, Point3D B)> GetSegments(
        IEnumerable<string> paths, Dictionary<string, Point3D> vertices)
    {
        var drawn = new HashSet<(string, string)>();
        foreach (string path in paths)
        {
            string[] names = path.Split(' ');
            for (int i = 1; i < names.Length; i++)
            {
                string a = names[i - 1];
                string b = names[i];
                if (drawn.Add(string.CompareOrdinal(a, b) < 0 ? (a, b) : (b, a)))
                    yield return (vertices[a], vertices[b]);
            }
        }
    }
}
