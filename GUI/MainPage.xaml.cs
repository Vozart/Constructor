using GUI.Content.Templates;
using System.Linq;

namespace GUI;

public partial class MainPage : ContentPage
{
    private readonly List<Template> _tabs;

    public MainPage()
    {
        InitializeComponent();

        _tabs = new List<Template>()
        {
            new DefaultTemplate()
        };

        foreach (Template i in _tabs)
        {
            AddTemplate(i);
        }

        ShowTab(_tabs[0]);
    }
    
    private void AddTemplate(Template t)
    {
        var btn = new Button { Text = t.name };
        btn.Clicked += OnTabClicked;
        TabTemplates.Children.Add(btn);
    }
    private void OnTabClicked(object sender, EventArgs e)
    {
        if (sender is Button btn)
            ShowTab(_tabs.FirstOrDefault(t => t.name == btn.Text));
    }

    private void ShowTab(Template template)
    {
        TabContentHost.Content = null;
        TabContentHost.Content = template;

        template.ScrollToBottomRequested -= OnTemplateScrollRequested;
        template.ScrollToBottomRequested += OnTemplateScrollRequested;

        foreach (Button btn in TabTemplates.Children.OfType<Button>()) btn.BackgroundColor = Colors.Transparent;

        var active = TabTemplates.Children
            .OfType<Button>()
            .FirstOrDefault(b => b.Text == template.name);

        if (active != null)
            active.BackgroundColor = Colors.LightGray;
    }

    private async void OnTemplateScrollRequested(object? sender, EventArgs view)
    {
        await Task.Yield();
        await TemplateScroll.ScrollToAsync(0, TemplateScroll.ContentSize.Height, true);
    }
}
