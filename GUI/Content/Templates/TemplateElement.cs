namespace GUI.Content.Templates;

public class TemplateElement : ContentView
{
	private Label info = new Label();
	public TemplateElement()
	{
		var grid = new Grid
		{
			RowDefinitions =
			{
				new RowDefinition { Height = GridLength.Star },
				new RowDefinition { Height = GridLength.Star },
				new RowDefinition { Height = GridLength.Star }
			},
			ColumnDefinitions =
			{
				new ColumnDefinition { Width = GridLength.Star },
				new ColumnDefinition { Width = GridLength.Star },
				new ColumnDefinition { Width = GridLength.Star }
			}
		};
		var dropBox = new Picker();
		dropBox.SelectedIndexChanged += OnSelectChanged;

		foreach (var i in new string[] { "1.1", "1.2", "1.3", "1.4", })
			dropBox.Items.Add(i);

		grid.Add(dropBox, 0, 0);

		

		grid.Add(info, 1, 0);

		Content = grid;
	}

    private void OnSelectChanged(object? sender, EventArgs e)
    {
		var selected = sender as Picker;
        info.Text = (string)selected.SelectedItem;
    }
}