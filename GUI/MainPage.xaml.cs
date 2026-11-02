using CommunityToolkit.Maui;
using CommunityToolkit.Maui.Extensions;
using GUI.Content.Templates;
using GUI.Content;
using System.Text.Json;

namespace GUI;

public partial class MainPage : ContentPage
{
    private readonly List<Template> _tabs = new();
    private Button? _addButton;

    public MainPage()
    {
        InitializeComponent();

        AddTemplate(new DefaultTemplate());

        AddAddButton();
        ShowTab(_tabs[0]);
    }

    private void AddTemplate(Template t)
    {
        _tabs.Add(t);
        var btn = new Button { Text = t.name };
        btn.Clicked += OnTabClicked;
        TabTemplates.Children.Add(btn);
    }

    private void AddAddButton()
    {
        var btn = new Button { Text = "+" };
        btn.Clicked += OnAddButtonClicked;
        TabTemplates.Children.Add(btn);

        _addButton = btn;
    }

    private async void OnAddButtonClicked(object sender, EventArgs e)
    {
        var popup = new TemplateAddPopup();

        await this.ShowPopupAsync(popup, PopupOptions.Empty, CancellationToken.None);

        var result = popup.Result;

        if (result.Confirmed)
        {
            try
            {
                var template = JsonSerializer.Deserialize<Template>(File.ReadAllText(result.Path));
                if (template.name == "" || template.name == null)
                {
                    await DisplayAlertAsync("Еррор", "Шаблон повреждён", "ОК");
                    return;
                }

                AddTemplate(template);
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Еррор", ex.Message, "ОК");
            }

        }
        else if (!result.Confirmed && result.Path != "")
        {
            var template = new Template() { name = result.Path };

            AddTemplate(template);
        }
        else
        {
            return;
        }

        TabTemplates.Children.Remove(_addButton);
        ShowTab(_tabs.Last());
        AddAddButton();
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

        foreach (Button btn in TabTemplates.Children.OfType<Button>()) btn.ClearValue(Button.BackgroundColorProperty);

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

    private async void OnPrintButtonClicked(object sender, EventArgs e)
    {
        await DisplayAlertAsync("Ошибка", "Успех!", "Отмена");
    }
}
