using Core;

namespace Generator;

public static class PolyhedronTaskVariants
{
    private static readonly IReadOnlyList<OrthogonalPrism> Figures = Array.AsReadOnly<OrthogonalPrism>(
    [
        .. StepOrientations(2, (2, 2), (2, 8)),
        .. StepOrientations(3, (3, 2), (1, 6)),
        .. StepOrientations(4, (2, 2), (2, 7)),
        .. MirroredProfiles(2, (1, 2), (2, 5), (3, 2)),
        .. MirroredProfiles(3, (1, 3), (3, 6), (2, 3)),
        .. MirroredProfiles(2, (1, 5), (2, 2), (3, 5)),
        .. MirroredProfiles(4, (1, 4), (3, 1), (2, 4)),
    ]);

    public static IReadOnlyList<OrthogonalPrism> ForTask(string id) => id switch
    {
        "3.1.4" or "3.1.8" => Figures,
        _ => throw new ArgumentException("Нет вариантов многогранника для этой задачи.", nameof(id)),
    };

    private static OrthogonalPrism[] StepOrientations(
        int depth, (int Width, int Height) low, (int Width, int Height) high)
    {
        // Поменяем местами оси профиля: бывшая полная высота станет длиной опоры.
        var sideHigh = (Width: low.Height, Height: low.Width + high.Width);
        var sideLow = (Width: high.Height - low.Height, Height: high.Width);

        return
        [
            new(depth, low, high),
            new(depth, high, low),
            new(depth, sideLow, sideHigh),
            new(depth, sideHigh, sideLow),
        ];
    }

    private static OrthogonalPrism[] MirroredProfiles(
        int depth, (int Width, int Height) left, (int Width, int Height) middle, (int Width, int Height) right) =>
    [
        new(depth, left, middle, right),
        new(depth, right, middle, left),
    ];
}
