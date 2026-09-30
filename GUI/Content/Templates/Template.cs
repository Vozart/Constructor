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
        var button = new Button { Text = "sas" };
        button.Clicked += OnAddButtonClicked;

        grid.Add(label, 0, 0);
        grid.Add(button, 1, 0);

        AddElement(grid);
    }

    public void AddElement(IView view)
    {
        _stack.Children.Add(new Border(){Content = (View)view });
        Content = new ScrollView { Content = _stack };
    }
    
    private void OnAddButtonClicked(object sender, EventArgs e)
    {
        this.AddElement()
    }
}