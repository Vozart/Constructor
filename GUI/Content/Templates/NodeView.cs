using CommunityToolkit.Maui.Behaviors;
using Core.Content;

namespace GUI.Content.Templates;

public class NodeView : Node
{
    private bool _suppress;
    public string ID;
    private int _count;
    public event EventHandler<(string, int)?>? OnChanged;

    public Editor countEditor = new Editor
    {
        Keyboard = Keyboard.Numeric,
        MaxLength = 3,
        VerticalOptions = LayoutOptions.Center,
    };

    public NodeView(string id, int count) : base(id, TaskInfo.GetInfo(id, ["N", "N", "N", "N", "N", "N"])[0], initialize: false)
    {
        ID = id;
        _count = count;

        countEditor.Text = count.ToString();

        countEditor.TextChanged += (s, e) =>
        {
            if (_suppress) return;
            if (e.NewTextValue is null) return;

            var text = e.NewTextValue.Replace("\n", "").Replace("\r", "");
            if (text != e.NewTextValue)
            {
                countEditor.Text = text;
                return;
            }

            if (string.IsNullOrEmpty(text))
            {
                countEditor.Text = "0";
                return;
            }

            if (!int.TryParse(text, out int value))
            {
                countEditor.Text = "0";
                return;
            }

            if (value < 0 || value > 100)
            {
                value = Math.Clamp(value, 0, 100);
                countEditor.Text = value.ToString();
                return;
            }

            var normalized = value.ToString();
            if (normalized != text)
            {
                countEditor.Text = normalized;
                return;
            }

            OnChanged?.Invoke(this, (ID, value));
        };

        BuildLayout();
    }

    public void ResetCount()
    {
        var value = Math.Clamp(_count, 0, 100).ToString();
        if (countEditor.Text == value) return;

        _suppress = true;
        try
        {
            countEditor.Text = value;
            countEditor.CursorPosition = value.Length;
        }
        finally
        {
            _suppress = false;
        }
    }
    protected override View CreateHeaderContent(Label arrow, Label title)
    {
        var idLabel = new Label
        {
            Text = Id,
            VerticalOptions = LayoutOptions.Center,
        };

        var grid = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition { Width = GridLength.Auto },
                new ColumnDefinition { Width = GridLength.Auto },
                new ColumnDefinition { Width = GridLength.Star }
            },
            ColumnSpacing = 8
        };
        grid.Add(idLabel, 0, 0);
        grid.Add(countEditor, 1, 0);
        grid.Add(title, 2, 0);
        return grid;
    }
}