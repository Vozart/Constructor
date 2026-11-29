using System.Globalization;

namespace Core;

/// <summary>Прямая призма с прямоугольными участками переднего профиля.</summary>
public sealed class OrthogonalPrism
{
    private const string ProfileFormat = "profile";

    public OrthogonalPrism(int depth, params (int Width, int Height)[] sections)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(depth);
        if (sections.Length is < 1 or > 3 ||
            sections.Any(section => section.Width <= 0 || section.Height <= 0))
            throw new ArgumentException("Нужны от одного до трёх участков положительной ширины и высоты.", nameof(sections));

        for (int i = 1; i < sections.Length; i++)
            if (sections[i - 1].Height == sections[i].Height)
                throw new ArgumentException("Соседние участки должны различаться по высоте.", nameof(sections));

        Depth = depth;
        Sections = Array.AsReadOnly(sections.ToArray());
    }

    public int Depth { get; }
    public IReadOnlyList<(int Width, int Height)> Sections { get; }
    public int Width => Sections.Sum(section => section.Width);

    private long ProfileArea => Sections.Sum(section => (long)section.Width * section.Height);

    public long Volume => checked(ProfileArea * Depth);

    public long SurfaceArea
    {
        get
        {
            long perimeter = 2L * Width + Sections[0].Height + Sections[^1].Height;
            for (int i = 1; i < Sections.Count; i++)
                perimeter += Math.Abs(Sections[i].Height - Sections[i - 1].Height);

            return checked(2 * ProfileArea + perimeter * Depth);
        }
    }

    // Формат TaskData.InputData: profile, глубина, ширина и высота каждого участка слева направо.
    public string[] ToInputData()
    {
        var data = new List<string> { ProfileFormat, Depth.ToString(CultureInfo.InvariantCulture) };
        foreach (var (width, height) in Sections)
        {
            data.Add(width.ToString(CultureInfo.InvariantCulture));
            data.Add(height.ToString(CultureInfo.InvariantCulture));
        }
        return data.ToArray();
    }

    public static OrthogonalPrism FromInputData(string[] data)
    {
        ArgumentNullException.ThrowIfNull(data);
        if (data.Length is >= 4 and <= 8 && data.Length % 2 == 0 && data[0] == ProfileFormat)
        {
            var sections = new (int Width, int Height)[(data.Length - 2) / 2];
            for (int i = 0; i < sections.Length; i++)
                sections[i] = (Parse(data[2 + 2 * i]), Parse(data[3 + 2 * i]));

            return new OrthogonalPrism(Parse(data[1]), sections);
        }

        // Старые пять чисел задавали габариты и угловой вырез. Такая форма сохраняет старые ответы.
        if (data.Length == 5)
        {
            int depth = Parse(data[0]);
            int width = Parse(data[1]);
            int lowerHeight = Parse(data[2]);
            int cutHeight = Parse(data[3]);
            int fullHeightWidth = Parse(data[4]);
            if (cutHeight < 0 || fullHeightWidth <= 0 || fullHeightWidth > width)
                throw new FormatException("Некорректные размеры выреза многогранника.");

            int fullHeight = checked(lowerHeight + cutHeight);
            return cutHeight == 0 || fullHeightWidth == width
                ? new OrthogonalPrism(depth, (width, fullHeight))
                : new OrthogonalPrism(depth, (width - fullHeightWidth, lowerHeight), (fullHeightWidth, fullHeight));
        }

        throw new FormatException("Неизвестный формат данных многогранника.");
    }

    private static int Parse(string value) => int.Parse(value, NumberStyles.None, CultureInfo.InvariantCulture);
}
