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
using System.Text.RegularExpressions;

namespace GUI;

public partial class MainPage : ContentPage
{
    private readonly List<Template> _tabs = new();
    private Button? _addButton;
    private ITasksGenerator _generator;
    private IPDFMaker _converter;
    private ConcurrentDictionary<string, int> _variantsId = new();
    private int _index;

    public MainPage()
    {
        InitializeComponent();

        _generator = new TaskRegistry.AutoGenerator();
        _converter = new ThePdfCreator();

        AddTemplate(new EmptyTemplate());
        AddTemplate(new AllOneTemplate());

        //AddAddButton();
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
        var btn = new Button { Text = "Добавить шаблон" };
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

        //template.ScrollToBottomRequested -= OnTemplateScrollRequested;
        //template.ScrollToBottomRequested += OnTemplateScrollRequested;
        template.OnChanged -= UpdateTasks;
        template.OnChanged += UpdateTasks;

        foreach (Button btn in TabTemplates.Children.OfType<Button>())
            btn.ClearValue(Button.BackgroundColorProperty);

        var active = TabTemplates.Children.OfType<Button>().FirstOrDefault(b => b.Text == template.name);

        if (active != null)
            active.BackgroundColor = Colors.LightGray;

        UpdateTasks(template, null);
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
        //UpdateTasks(_tabs[_index], EventArgs.Empty);
        if (_variantsId.Count() == 0)
        {
            await DisplayAlertAsync("Ошибка", "Вариант пуст!", "Закрыть");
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
        if (!await RequestStoragePermissionsAsync())
        {
            await DisplayAlertAsync("Ошибка", "Нет разрешений для сохранения файла", "Закрыть");
            return;
        }
        try
        {
            var stream = new MemoryStream();
            if (!isNamed.IsChecked)
            {
                int count = int.Parse(VariantsCount.Text);
                if (count == 0)
                {
                    await DisplayAlertAsync("Ошибка", "Количество вариантов 0", "Закрыть");
                    return;
                }

                TaskData[][] toConverter = new TaskData[count][];

                for (int i = 0; i < count; i++)
                {

                    if (_tabs[_index].mix.IsChecked)
                    {
                        toConverter[i] = _generator.GenerateData(_variantsId.Select(kv => (kv.Key, kv.Value)).ToArray()).OrderBy(_ => RandomProvider.Random.Next()).ToArray();
                    }
                    else
                    {
                        toConverter[i] = _generator.GenerateData(_variantsId.Select(kv => (kv.Key, kv.Value)).ToArray());
                    }
                }

                stream = new MemoryStream(_converter.GeneratePDF(toConverter));
            }
            else
            {

                var names = VariantsNames.Text.Split(['\n', '\r'], StringSplitOptions.RemoveEmptyEntries);
                int count = names.Length;

                if (count == 0)
                {
                    await DisplayAlertAsync("Ошибка", "Количество вариантов 0", "Закрыть");
                    return;
                }

                (string, TaskData[])[] toConverter = new (string, TaskData[])[count];
                for (int i = 0; i < count; i++)
                {
                    toConverter[i].Item1 = names[i];
                    if (_tabs[_index].mix.IsChecked)
                    {
                        toConverter[i].Item2 = _generator.GenerateData(_variantsId.Select(kv => (kv.Key, kv.Value)).ToArray()).OrderBy(_ => RandomProvider.Random.Next()).ToArray();
                    }
                    else
                    {
                        toConverter[i].Item2 = _generator.GenerateData(_variantsId.Select(kv => (kv.Key, kv.Value)).ToArray());
                    }
                }

                stream = new MemoryStream(_converter.GeneratePDF(toConverter));
            }

            var result = await FileSaver.Default.SaveAsync("Вариант.pdf", stream);
            result.EnsureSuccess();
        }
        catch (OperationCanceledException)
        {
        }
        catch (NullReferenceException)
        {
            await DisplayAlertAsync("Ошибка", "Нет имён вариантов", "Закрыть");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            await DisplayAlertAsync("Ошибка", "Не удалось создать или сохранить PDF. Попробуйте ещё раз.", "Закрыть");
        }
    }
    private async void UpdateTasks(object? sender, (string, int)? changes)
    {
        if (sender is not Template)
        {
            return;
        }

        var template = sender as Template;


        if (changes is null)
        {
            _variantsId = new();

            foreach (var i in template.GetVariantsId())
            {
                _variantsId.AddOrUpdate(i.Item1, i.Item2, (key, oldValue) => i.Item2);
            }
        }
        else
        {
            var (id, count) = changes.Value;

            if (count == 0)
            {
                _variantsId.TryRemove(id, out count);
            }
            else
            {
                _variantsId.AddOrUpdate(id, count, (_, _) => count);
            }
        }

        GridVariant.Clear();
        int all = 0;

        foreach (var i in _variantsId.OrderBy(kv => Version.Parse(kv.Key)).ToArray())
        {
            if (i.Value == 0)
            {
                continue;
            }
            GridVariant.AddRowDefinition(new RowDefinition());
            GridVariant.Add(new Label() { Text = i.Key }, 0, GridVariant.RowDefinitions.Count - 1);
            GridVariant.Add(new Label() { Text = i.Value.ToString() }, 1, GridVariant.RowDefinitions.Count - 1);
            all += i.Value;
        }

        GridVariant.AddRowDefinition(new RowDefinition());
        GridVariant.Add(new Label() { Text = "Всего задач:" }, 0, GridVariant.RowDefinitions.Count - 1);
        GridVariant.Add(new Label() { Text = all.ToString() }, 1, GridVariant.RowDefinitions.Count - 1);
    }

    private void CheckBox_CheckedChanged(object sender, CheckedChangedEventArgs e)
    {
        if (sender is not CheckBox)
        {
            return;
        }

        var isChecked = ((CheckBox)sender).IsChecked;

        if (isChecked)
        {
            VariantsCount.IsEnabled = false;
            VariantsNames.IsEnabled = true;
        }
        else
        {
            VariantsCount.IsEnabled = true;
            VariantsNames.IsEnabled = false;
        }
    }

    private void Editor_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (sender is not Editor)
        {
            return;
        }

        var editor = sender as Editor;

        if (e.NewTextValue is null) return;

        var text = e.NewTextValue.Replace("\n", "").Replace("\r", "");
        if (text != e.NewTextValue)
        {
            editor.Text = text;
            return;
        }

        if (string.IsNullOrEmpty(text))
        {
            editor.Text = "0";
            return;
        }

        if (!int.TryParse(text, out int value))
        {
            editor.Text = "0";
            return;
        }

        if (value < 0 || value > 100)
        {
            value = Math.Clamp(value, 0, 100);
            editor.Text = value.ToString();
            return;
        }

        var normalized = value.ToString();
        if (normalized != text)
        {
            editor.Text = normalized;
            return;
        }
    }
    private void VariantsNames_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (sender is not Editor) return;

        var editor = sender as Editor;

        var text = e.NewTextValue ?? "";
        var cleaned = Regex.Replace(text, @"[^\p{L}\p{Nd}\s\-_.,()]", "");

        var lines = cleaned.Split(['\n', '\r'], StringSplitOptions.RemoveEmptyEntries);
        if (lines.Length > 10)
            cleaned = string.Join("\n", lines[..10]);

        if (cleaned == text) return;

        editor.Text = cleaned;
    }
}
