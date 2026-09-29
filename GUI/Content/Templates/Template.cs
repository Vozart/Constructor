namespace GUI.Content.Templates;

public class Template : ContentView
{
	public VerticalStackLayout Content = new();
	public string name;
	public Template()
	{
		new ScrollView() {Content = Content }
		Content.Children.Add(new Label { HorizontalOptions = LayoutOptions.Center, VerticalOptions = LayoutOptions.Center, Text = "Welcome to .NET MAUI!"});
	}
}