using Core.Content;

namespace GUI.Content.Templates;

public class TemplateElement : ContentView
{
	public event EventHandler? ButtonClicked;
	public event EventHandler<bool>? OnSwapButtonClicked;
	private Label status = new Label { Text = "\u26A0" };
	private Label title = new Label();
	private Label info = new Label();
	private Grid gridTitle = new Grid
	{
		RowDefinitions =
			{
				new RowDefinition { Height = GridLength.Star }
			},
		ColumnDefinitions =
			{
				new ColumnDefinition { Width = GridLength.Auto },
				new ColumnDefinition { Width = GridLength.Star }
			}
	};

	private Grid gridControl = new Grid
	{
		RowDefinitions =
			{
				new RowDefinition { Height = GridLength.Auto },
				new RowDefinition { Height = GridLength.Auto }
			},
		ColumnDefinitions =
			{
				new ColumnDefinition { Width = GridLength.Auto }
			}
	};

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
				new ColumnDefinition { Width = GridLength.Auto },
				new ColumnDefinition { Width = GridLength.Star },
				new ColumnDefinition { Width = GridLength.Auto }
			}
		};
		var dropBox = new Picker();
		dropBox.SelectedIndexChanged += OnSelectChanged;

		foreach (var i in TaskInfo.GetKeys())
			dropBox.Items.Add(i);

		var button = new Button() { Text = "✕" };
		button.Clicked += OnDeleteClicked;

		grid.Add(button, 2, 0);

		button = new Button() { Text = "↑" };
		button.Clicked += OnUpClicked;
		gridControl.Add(button, 0, 0);

		button = new Button() { Text = "↓" };
		button.Clicked += OnDownClicked;
		gridControl.Add(button, 0, 1);

		grid.Add(gridControl, 2, 1);

		grid.Add(dropBox, 0, 0);

		gridTitle.Add(title, 1, 0);

		grid.Add(gridTitle, 1, 0);
		grid.Add(info, 1, 1);

		Content = grid;
	}

	private void OnDeleteClicked(object sender, EventArgs e)
	{
		ButtonClicked.Invoke(this, EventArgs.Empty);
	}

	private void OnUpClicked(object sender, EventArgs e)
	{
		OnSwapButtonClicked.Invoke(this, true);
	}

	private void OnDownClicked(object sender, EventArgs e)
	{
		OnSwapButtonClicked.Invoke(this, false);
	}
	private void OnSelectChanged(object? sender, EventArgs e)
	{
		var selected = sender as Picker;
		var data = TaskInfo.GetInfo((string)selected.SelectedItem);
		title.Text = data[0];
		if (data.Length > 1)
		{
			gridTitle.Remove(status);
			info.Text = data[1];
		}
		else
		{
			gridTitle.Add(status, 0, 0);
			info.Text = "";
		}
	}
}