using CommunityToolkit.Maui;
using CommunityToolkit.Maui.Extensions;
using GUI.Content.Templates;
using CommunityToolkit.Maui.Storage;
using System.Text;
using GUI.Content;
using CommunityToolkit.Maui.Alerts;
using System.Text.Json;
using Core;
using System.Reflection;
using Generator;
using System.Collections.Concurrent;

namespace GUI;

public partial class MainPage : ContentPage
{
    private readonly List<Template> _tabs = new();
    private Button? _addButton;
    private ITasksGenerator _generator;
    private IPDFMaker _converter;
private string[] _variantsId;
    private int _index;

    public MainPage()
    {
        InitializeComponent();

        _generator = new TaskRegistry.AutoGenerator();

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
            if (_tabs.FirstOrDefault(t => t.name == result.Path) is not null)
            {
                await DisplayAlertAsync("Еррор", "Такой шаблон уже существует", "ОК");
                return;
            }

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
        _index = _tabs.IndexOf(template);

        TabContentHost.Content = null;
        TabContentHost.Content = template;

        template.ScrollToBottomRequested -= OnTemplateScrollRequested;
        template.ScrollToBottomRequested += OnTemplateScrollRequested;
        template.OnChanged -= UpdateTasks;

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

    private async Task<bool> RequestStoragePermissionsAsync()
    {
#if ANDROID
        if (DeviceInfo.Version.Major >= 13)
            return true;

        var readStatus = await Permissions.RequestAsync<Permissions.StorageRead>();
        var writeStatus = await Permissions.RequestAsync<Permissions.StorageWrite>();

        return readStatus == PermissionStatus.Granted
            && writeStatus == PermissionStatus.Granted;
#else
        await Task.CompletedTask;
        return true;
#endif
    }

    public async Task SaveFileExampleAsync(IPDFMaker converter, CancellationToken cancellationToken = default)
    {
        if (!await RequestStoragePermissionsAsync())
        {
            await Toast.Make("Нет разрешений для сохранения файла").Show();
            return;
        }

        using var stream = new MemoryStream(converter.GeneratePDF(_generator.GenerateData(_variantsId)));

        try
        {
            var result = await FileSaver.Default.SaveAsync("Вариант.pdf", stream, cancellationToken);

            if (result.IsSuccessful)
            {
                await Toast.Make($"Файл сохранен: {result.FilePath}").Show(cancellationToken);
            }
            else
            {
                await Toast.Make($"Ошибка сохранения: {result.Exception?.Message}").Show(cancellationToken);
            }
        }
        catch (Exception ex)
        {
            await Toast.Make($"Непредвиденная ошибка: {ex.Message}").Show(cancellationToken);
        }
    }

    private void UpdateTasks(object? sender, EventArgs view)
    {
        if (sender is not Template)
        {
            return;
        }

        var template = sender as Template;

        _variantsId = template.GetVariantsId();

        var counts = new ConcurrentDictionary<string, int>();
        foreach (var i in _variantsId)
            counts.AddOrUpdate(i, 1, (key, oldValue) => oldValue + 1);
        
        int count = counts.GetOrAdd("apple", 0) + 1;
    }
}
