using CommunityToolkit.Maui;
using CommunityToolkit.Maui.Extensions;
using GUI.Content.Templates;
using CommunityToolkit.Maui.Storage;
using GUI.Content;
using CommunityToolkit.Maui.Alerts;
using System.Text.Json;
using Core;
using Generator;
using System.Collections.Concurrent;
using Converter.Pdf;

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
        _converter = new ThePdfCreator();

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
                    await DisplayAlertAsync("Ошибка", "Шаблон повреждён", "ОК");
                    return;
                }

                AddTemplate(template);
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Ошибка", "Что-то сломалось!", "ОК");
            }

        }
        else if (!result.Confirmed && result.Path != "")
        {
            var name = result.Path.Trim();
            if (name == "")
            {
                await DisplayAlertAsync("Ошибка", "Имя шаблона не может быть пустым!", "ОК");
                return;
            }
            if (_tabs.FirstOrDefault(t => t.name == name) is not null)
            {
                await DisplayAlertAsync("Ошибка", "Такой шаблон уже существует", "ОК");
                return;
            }

            var template = new Template() { name = name };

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
        template.OnChanged += UpdateTasks;

        foreach (Button btn in TabTemplates.Children.OfType<Button>())
            btn.ClearValue(Button.BackgroundColorProperty);

        var active = TabTemplates.Children.OfType<Button>().FirstOrDefault(b => b.Text == template.name);

        if (active != null)
            active.BackgroundColor = Colors.LightGray;

        UpdateTasks(template, EventArgs.Empty);
    }

    private async void OnTemplateScrollRequested(object? sender, EventArgs e)
    {
        if (sender is not Template t || t.LastAddedView is null) return;

        await WaitForLayoutAsync(t._stack);
        await Task.Delay(10);

        await TemplateScroll.ScrollToAsync(t.LastAddedView, ScrollToPosition.End, true);
    }
    private static Task WaitForLayoutAsync(VisualElement el)
    {
        var tcs = new TaskCompletionSource();
        void handler(object? s, EventArgs e)
        {
            el.SizeChanged -= handler;
            tcs.TrySetResult();
        }
        el.SizeChanged += handler;
        return tcs.Task;
    }

    private async void OnPrintButtonClicked(object sender, EventArgs e)
    {
        UpdateTasks(_tabs[_index], EventArgs.Empty);
        if (_variantsId.Count() == 0)
        {
            await DisplayAlertAsync("Ошибка", "Вариант пуст!", "Закрыть");
            return;
        }
        else if (_variantsId.Any(x => string.IsNullOrEmpty(x) || x.Count('.') <= 1))
        {    
            await DisplayAlertAsync("Ошибка", "В варианте есть невыбранные задачи", "Закрыть");
            return;
        }
        await SavePDFFileAsync();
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

    public async Task SavePDFFileAsync()
    {
        try
        {
            if (!await RequestStoragePermissionsAsync())
            {
                await Toast.Make("Нет разрешений для сохранения файла").Show();
                return;
            }

            string[] taskIds = _tabs[_index].mix.IsChecked
                ? _variantsId.OrderBy(_ => RandomProvider.Random.Next()).ToArray()
                : _variantsId;
            using var stream = new MemoryStream(_converter.GeneratePDF(_generator.GenerateData(taskIds)));

            var result = await FileSaver.Default.SaveAsync("Вариант.pdf", stream);
            result.EnsureSuccess();
        }
        catch (OperationCanceledException)
        {
            // Пользователь закрыл диалог сохранения.
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            await DisplayAlertAsync("Ошибка", "Не удалось создать или сохранить PDF. Попробуйте ещё раз.", "Закрыть");
        }
    }

    private async void UpdateTasks(object? sender, EventArgs view)
    {
        if (sender is not Template)
        {
            return;
        }

        var template = sender as Template;

        _variantsId = template.GetVariantsId();

        var counts = new ConcurrentDictionary<string, int>();
        foreach (var i in _variantsId)
        {
            if (i is null)
            {
                break;
            }
            counts.AddOrUpdate(i, 1, (key, oldValue) => oldValue + 1);
        }

        GridVariant.Clear();
        int all = 0;

        foreach (var i in counts)
        {
            GridVariant.AddRowDefinition(new RowDefinition());
            GridVariant.Add(new Label() { Text = i.Key }, 0, GridVariant.RowDefinitions.Count - 1);
            GridVariant.Add(new Label() { Text = i.Value.ToString() }, 1, GridVariant.RowDefinitions.Count - 1);
            all += i.Value;
        }

        GridVariant.AddRowDefinition(new RowDefinition());
        GridVariant.Add(new Label() { Text = "Всего задач:" }, 0, GridVariant.RowDefinitions.Count - 1);
        GridVariant.Add(new Label() { Text = all.ToString() }, 1, GridVariant.RowDefinitions.Count - 1);
    }
}
