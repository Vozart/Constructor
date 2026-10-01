using System.ComponentModel;

namespace GUI.Content.Templates;

public class Template : ContentView
{
    public string name { get; set; } = string.Empty;

    public VerticalStackLayout _stack = new()
    {
        HorizontalOptions = LayoutOptions.Fill,
        VerticalOptions = LayoutOptions.Fill
    };
    public Template()
    {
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
        AddElement(new TemplateElement());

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
        Content = new ScrollView { Content = _stack };
    }

    private void OnAddButtonClicked(object sender, EventArgs e)
    {
        var button = sender as Button;

        var parent = button.Parent;
        while (parent != null && !(parent is Border))
        {
            parent = parent.Parent;
        }

        if (parent is Border container)
        {
            RemoveElement(container);
        }

        AddElement(new TemplateElement());

        button = new Button() { Text = "+" };
        button.Clicked += OnAddButtonClicked;

        AddElement(button);
    }
}