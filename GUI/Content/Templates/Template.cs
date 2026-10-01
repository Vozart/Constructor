using System.ComponentModel;

namespace GUI.Content.Templates;

public class Template : ContentView
{
    public event EventHandler? ScrollToBottomRequested;
    public string name { get; set; } = string.Empty;

    public VerticalStackLayout _stack = new()
    {
        HorizontalOptions = LayoutOptions.Fill,
        VerticalOptions = LayoutOptions.Fill
    };
    public Template()
    {
        Content = _stack;
        var grid = new Grid
        {
            RowDefinitions =
                {
                    new RowDefinition { Height = new GridLength(1, GridUnitType.Star) },
                    new RowDefinition { Height = new GridLength(1, GridUnitType.Star) },
                    new RowDefinition { Height = GridLength.Auto }
                },
            ColumnDefinitions =
                {
                    new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) },
                    new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) }
                },
            RowSpacing = 10,
            ColumnSpacing = 10,
            Padding = new Thickness(20)
        };
        var label = new Label { Text = "qasas", TextColor = Colors.Black };

        grid.Add(label, 0, 0);

        AddElement(grid);
        //AddElement(new TemplateElement());

        var button = new Button() { Text = "+" };
        button.Clicked += OnAddButtonClicked;

        AddElement(button);
    }

    public void RemoveElement(IView view)
    {
        _stack.Children.Remove(view);
    }
    public void AddElement(IView view)
    {
        _stack.Children.Add(new Border() { Content = (View)view });
    }

    public void AddElementBefore(IView view)
    {
        var border = new Border { Content = (View)view };

        if (_stack.Children.Count == 0)
        {
            _stack.Children.Add(border);
            return;
        }

        _stack.Children.Insert(_stack.Children.Count - 1, border);
    }

    private void OnAddButtonClicked(object sender, EventArgs e)
    {
        // Находим Border, в котором лежит нажатая кнопка
        var border = (sender as Button)?.Parent as Border;
        if (border == null) return;

        int index = _stack.Children.IndexOf(border);
        _stack.Children.RemoveAt(index);

        var newButton = new Button { Text = "+" };
        newButton.Clicked += OnAddButtonClicked;

        _stack.Children.Insert(index, new Border { Content = new TemplateElement() });
        _stack.Children.Insert(index + 1, new Border { Content = newButton });

        ScrollToBottomRequested?.Invoke(this, EventArgs.Empty);
    }
}