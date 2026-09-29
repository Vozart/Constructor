namespace GUI.Content.Templates;

public class Template : ContentView
{
    public string name { get; set; } = string.Empty;

    private readonly VerticalStackLayout _stack = new()
    {
        HorizontalOptions = LayoutOptions.Fill,
        VerticalOptions = LayoutOptions.Fill
    };

    public Template()
    {
        _stack.Children.Add(new Label
        {
            HorizontalOptions = LayoutOptions.Center,
            VerticalOptions = LayoutOptions.Center,
            Text = "Welcome to .NET MAUI!"
        });

        Content = new ScrollView { Content = _stack };
    }
}