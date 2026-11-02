using CommunityToolkit.Maui.Views;

namespace GUI.Content;

public partial class TemplateAddPopup : Popup
{
    public (bool Confirmed, string Path) Result { get; private set; }

    public TemplateAddPopup()
    {
        InitializeComponent();
    }

    private async void OnBrowseButtonClicked(object sender, EventArgs e)
    {
        try
        {
            var customFileType = new FilePickerFileType(
                new Dictionary<DevicePlatform, IEnumerable<string>>
                {
                    { DevicePlatform.iOS, new[] { "public.json", "public.plain-text" } },
                    { DevicePlatform.macOS, new[] { "public.json", "public.plain-text" } },
                    { DevicePlatform.Android, new[] { "application/json", "text/plain" } },
                    { DevicePlatform.WinUI, new[] { ".json" } }
                });

            var result = await FilePicker.Default.PickAsync(new PickOptions
            {
                PickerTitle = "Выберите файл",
                FileTypes = customFileType
            });

            if (result != null)
            {
                Result = (true, result.FullPath);
                await CloseAsync();
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"FilePicker error: {ex.Message}");
        }
    }

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        Result = (false, "");
        await CloseAsync();
    }

    private async void OnOkClicked(object sender, EventArgs e)
    {
        if (FileNameEditor.Text == "")
        {
            return;
        }

        Result = (false, FileNameEditor.Text);
        await CloseAsync();
    }
}