using GUI.Content;

namespace GUI.Content.Templates;

public class TemplateElement : ContentView
{
	public event EventHandler? ButtonClicked;
	private Label status = new Label {Text = "\u26A0"};
	private Label title = new Label();
	private Label info = new Label();
	
	public TemplateElement()
	{
	    ToolTipProperties.SetText(status, "Вы выбрали только категорию задания.");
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

		foreach (var i in TaskInfo.GetKeys())
			dropBox.Items.Add(i);

		var button = new Button() { Text = "DEL" };
		button.Clicked += OnDeleteClicked;

		grid.Add(button, 2, 0);

		grid.Add(dropBox, 0, 0);
		
		var gridTitle = new Grid
		{
			RowDefinitions =
			{
				new RowDefinition { Height = GridLength.Star }
			},
			ColumnDefinitions =
			{
				new ColumnDefinition { Width = GridLength.Star },
				new ColumnDefinition { Width = GridLength.Star }
			}
		};
		
		gridTitle.Add(title, 1, 0);
		
		grid.Add(gridTitle, 1, 0);
		grid.Add(info, 1, 1);

		Content = grid;
	}

	private void OnDeleteClicked(object sender, EventArgs e)
	{
		ButtonClicked.Invoke(this, EventArgs.Empty);
	}
	private void OnSelectChanged(object? sender, EventArgs e)
	{
		var selected = sender as Picker;
		var data = TaskInfo.GetInfo((string)selected.SelectedItem);
		title.Text = data[0];
		if (data.Length > 1)
		{
		    gridTitle.Remove(status);
info.Text = string.Join("\n", );
		}
		else
		{
		    gridTitle.Add(status, 0, 0);
		}
	}
}