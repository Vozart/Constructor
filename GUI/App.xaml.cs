namespace GUI;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		var window = new Window(new MainPage());
		window.MinimumWidth = 800;
        window.MinimumHeight = 600;

		return window;
	}
}