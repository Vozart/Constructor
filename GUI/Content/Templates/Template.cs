using System.Collections.ObjectModel;
using Core.Content;

namespace GUI.Content.Templates;

public class Template : ContentView
{
    public ObservableCollection<Node> Nodes = new();

    public event EventHandler<(string, int)?>? OnChanged;

    public string name { get; set; } = string.Empty;

    public CheckBox mix = new CheckBox
    {
        HorizontalOptions = LayoutOptions.Start,
        VerticalOptions = LayoutOptions.Center
    };

    public VerticalStackLayout _stack = new()
    {
        HorizontalOptions = LayoutOptions.Fill,
        VerticalOptions = LayoutOptions.Start
    };

    public Grid grid = new Grid
    {
        RowDefinitions =
        {
            new RowDefinition { Height = new GridLength(1, GridUnitType.Star) },
            new RowDefinition { Height = new GridLength(1, GridUnitType.Star) },
        },
        ColumnDefinitions =
        {
            new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) },
            new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) },
            new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) }
        },
        RowSpacing = 10,
        ColumnSpacing = 10,
        Padding = new Thickness(20)
    };

    public Template(int count = 0)
    {
        HorizontalOptions = LayoutOptions.Fill;
        VerticalOptions = LayoutOptions.Start;
        Content = _stack;

        string[] taskIds = TaskInfo.GetKeys()
            .Where(id => id.Count(c => c == '.') == 0)
            .ToArray();

        foreach (var i in taskIds)
        {
            var node1 = new Node(i, i + " " + TaskInfo.GetInfo(i, ["N", "N", "N", "N", "N", "N"])[0]);
            node1.OnChanged += (_, a) => OnChanged?.Invoke(this, a);

            foreach (var j in TaskInfo.GetKeys().Where(id => id.Count(c => c == '.') == 1 && id.StartsWith(i)).ToArray())
            {
                var node2 = new Node(j, j + " " + TaskInfo.GetInfo(j, ["N", "N", "N", "N", "N", "N"])[0]);
                node2.OnChanged += (_, a) => OnChanged?.Invoke(this, a);

                foreach (var k in TaskInfo.GetKeys().Where(id => id.Count(c => c == '.') == 2 && id.StartsWith(j)).ToArray())
                {
                    var node3 = new NodeView(k, count);
                    node3.OnChanged += (_, a) => OnChanged?.Invoke(this, a);
                    node2.Children.Add(node3);
                }

                node1.Children.Add(node2);
            }

            Nodes.Add(node1);
        }

        var checkGrid = new Grid
        {
            RowDefinitions =
                {
                    new RowDefinition { Height = new GridLength(1, GridUnitType.Auto) }
                },
            ColumnDefinitions =
                {
                    new ColumnDefinition { Width = new GridLength(1, GridUnitType.Auto) },
                    new ColumnDefinition { Width = new GridLength(1, GridUnitType.Auto) },
                    new ColumnDefinition { Width = new GridLength(1, GridUnitType.Auto) },
                    new ColumnDefinition { Width = new GridLength(1, GridUnitType.Auto) },

                }
        };
        checkGrid.Add(mix, 1, 0);
        checkGrid.Add(new Label { Text = "Перемешать задания", HorizontalOptions = LayoutOptions.Start, VerticalOptions = LayoutOptions.Center }, 0, 0);

        var button = new Button()
        {
            Text = "Очистить вариант"
        };
        button.Clicked += Clear;

        checkGrid.Add(button, 3, 0);

        _stack.Children.Add(checkGrid);

        foreach (var node in Nodes)
            _stack.Children.Add(node);
    }

    private void Clear(object? sender, EventArgs e)
    {
        foreach (var te in Flatten(Nodes).OfType<NodeView>())
            te.ResetCount();

        OnChanged?.Invoke(this, null);
    }

    public (string, int)[] GetVariantsId() =>
        Flatten(Nodes)
            .OfType<NodeView>()
            .Where(te => te.countEditor.Text != "0")
            .Select(te => (te.ID, int.Parse(te.countEditor.Text)))
            .ToArray();

    private static IEnumerable<Node> Flatten(IEnumerable<Node> nodes)
    {
        foreach (var n in nodes)
        {
            yield return n;
            foreach (var c in Flatten(n.Children)) yield return c;
        }
    }
}