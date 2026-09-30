using System.ComponentModel;

namespace GUI.Content.Templates;

public class TemplateElement : ContentView
{
    public VerticalStackLayout Content = new()
    {
        HorizontalOptions = LayoutOptions.Fill,
        VerticalOptions = LayoutOptions.Fill
    };

    public TemplateElement()
    {
        var button = new Button { Text = "sas" };
        button.Clicked += OnAddButtonClicked;

        AddElement(button);
    }

    public void AddElement(IView view)
    {
        Content.Children.Add((View)view);
    }
    
    private void OnAddButtonClicked(object sender, EventArgs e)
    {
        this.AddElement()
    }
}