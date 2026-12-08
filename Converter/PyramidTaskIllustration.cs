using SkiaSharp;

namespace Converter;

public static class PyramidTaskIllustration
{
    public static void Draw(SKCanvas canvas, SKRect area, string taskId)
    {
        var (count, height, startAngle, highlightedPaths, showVertexNames, rightAngle) = taskId switch
        {
            "3.3.1" => (4, 2.65f, -55, new[] { "SD", "BD", "SO" }, true, "SOD"),
            "3.3.2" => (4, 2.65f, -55, new[] { "SA", "BD", "SOA" }, true, "SOA"),
            "3.3.3" => (4, 2.65f, -145, new[] { "SC", "AC", "SO" }, true, "SOC"),
            "3.3.4" => (4, 2.65f, -145, new[] { "AB", "SC", "SOC" }, false, "SOC"),
            "3.3.5" => (4, 2.1f, -145, new[] { "KLMNK" }, false, ""),
            "3.3.6" => (4, 2.65f, -145, new[] { "SC", "SOC" }, false, "SOC"),
            "3.3.7" => (4, 2.65f, -145, new[] { "AB", "SC", "SOC" }, true, "SOC"),
            "3.3.8" => (4, 2.65f, -145, new[] { "ABCA", "AEB", "EC" }, true, ""),
            "3.3.9" => (4, 2.65f, -155, new[] { "AB", "SB", "SM" }, false, "SMA"),
            "3.3.10" => (3, 2.65f, -85, new[] { "AB", "SB", "SOB" }, false, "SOB"),
            "3.3.11" => (3, 2.65f, -85, new[] { "AMNA", "MSN", "SA" }, true, ""),
            "3.3.12" => (6, 3.4f, -98, new[] { "AB", "SB", "SOB" }, false, "SOB"),
            _ => throw new ArgumentException("Нет схемы пирамиды для этой задачи.", nameof(taskId))
        };

        const float radius = 2.1f;
        char[] baseNames = "ABCDEF"[..count].ToCharArray();
        var points = new Dictionary<char, Point3D> { ['S'] = new(0, height, 0), ['O'] = default };
        for (int i = 0; i < count; i++)
        {
            float angle = (startAngle + 360f * i / count) * MathF.PI / 180f;
            points[baseNames[i]] = new Point3D(radius * MathF.Cos(angle), 0, radius * MathF.Sin(angle));
        }

        var edges = new HashSet<(char A, char B)>();
        var visibleFaces = new List<(Point3D Origin, Point3D Normal)>();
        var camera = new Camera3D { AngleDeg = 51, DepthScale = 0.63f };
        var depth = camera.Project(new Point3D(0, 0, 1));
        // Смещение к камере не меняет экранные координаты.
        var towardsCamera = new Point3D(depth.X, -depth.Y, -1);
        for (int i = 0; i < count; i++)
        {
            char a = baseNames[i];
            char b = baseNames[(i + 1) % count];
            edges.Add(Edge(a, b));
            edges.Add(Edge('S', a));
            Point3D normal = (points['S'] - points[a]).Cross(points[b] - points[a]).Normalized();
            if (normal.Dot(towardsCamera) > 0)
                visibleFaces.Add((points[a], normal));
        }

        (char Name, float X, float Y)[] pointLabels = taskId switch
        {
            "3.3.1" => [('O', 6, 13)],
            "3.3.2" => [('O', -5, 16)],
            "3.3.3" or "3.3.7" => [('O', -15, 14)],
            "3.3.8" => [('E', 8, -4)],
            "3.3.11" => [('M', 9, 9), ('N', -17, 6)],
            _ => []
        };
        switch (taskId)
        {
            case "3.3.5":
                for (int i = 0; i < count; i++)
                    points["KLMN"[i]] = Midpoint('S', baseNames[i]);
                break;
            case "3.3.8":
                points['E'] = Midpoint('S', 'B');
                edges.Remove(Edge('S', 'B'));
                edges.Add(Edge('S', 'E'));
                break;
            case "3.3.9":
                points['M'] = Midpoint('A', 'B');
                break;
            case "3.3.11":
                points['M'] = Midpoint('A', 'B');
                points['N'] = Midpoint('A', 'C');
                edges.Remove(Edge('A', 'B'));
                edges.Remove(Edge('A', 'C'));
                edges.Add(Edge('M', 'B'));
                edges.Add(Edge('N', 'C'));
                break;
        }

        var highlighted = new HashSet<(char A, char B)>();
        foreach (string path in highlightedPaths)
            for (int i = 1; i < path.Length; i++)
                highlighted.Add(Edge(path[i - 1], path[i]));

        char[] meshNames = [.. baseNames, 'S'];
        using var mesh = new Mesh3D(meshNames.Select(name => points[name]).ToArray(), [], [],
            showVertexNames ? meshNames.Select(name => name.ToString()).ToArray() : []);
        mesh._strokePaint.StrokeWidth = 1.3f;
        mesh._dashPaint.StrokeWidth = 1.15f;
        mesh.FitCamera(camera, area.Left, area.Top, area.Right, area.Bottom, padding: 20);

        using var visibleMark = mesh._strokePaint.Clone();
        using var hiddenMark = mesh._dashPaint.Clone();
        visibleMark.StrokeWidth = 2.45f;
        hiddenMark.StrokeWidth = 1.9f;
        hiddenMark.Color = SKColors.DimGray;

        foreach (var (a, b, visible) in edges.Union(highlighted)
            .Select(edge => (edge.A, edge.B, Visible: IsVisible(points[edge.A], points[edge.B])))
            .OrderBy(edge => edge.Visible))
        {
            bool emphasis = highlighted.Contains((a, b));
            var paint = visible ? (emphasis ? visibleMark : mesh._strokePaint) : (emphasis ? hiddenMark : mesh._dashPaint);
            canvas.DrawLine(camera.Project(points[a]), camera.Project(points[b]), paint);
        }

        if (rightAngle.Length > 0)
        {
            Point3D corner = points[rightAngle[1]];
            using var mark = new AnglesMarkersHelper();
            mark._strokePaint.Color = IsVisible(corner, corner) ? SKColors.Black : SKColors.DimGray;
            mark._strokePaint.StrokeWidth = 1.1f;
            mark.DrawRightAngleMark(canvas, camera.Project(corner), camera.Project(points[rightAngle[0]]),
                camera.Project(points[rightAngle[2]]), 8f);
        }

        mesh.DrawLabels(canvas, camera);
        foreach (var (name, x, y) in pointLabels)
        {
            Point3D point = points[name];
            SKPoint projected = camera.Project(point);
            mesh._vertexPaint.Color = IsVisible(point, point) ? SKColors.Black : SKColors.DimGray;
            canvas.DrawCircle(projected, 2.1f, mesh._vertexPaint);
            canvas.DrawText(name.ToString(), projected.X + x, projected.Y + y, mesh._font, mesh._textPaint);
        }

        Point3D Midpoint(char a, char b) => (points[a] + points[b]) * 0.5f;

        bool IsVisible(Point3D a, Point3D b) => visibleFaces.Any(face =>
            MathF.Abs((a - face.Origin).Dot(face.Normal)) < 0.0001f &&
            MathF.Abs((b - face.Origin).Dot(face.Normal)) < 0.0001f);
    }

    private static (char A, char B) Edge(char a, char b) => a < b ? (a, b) : (b, a);
}
