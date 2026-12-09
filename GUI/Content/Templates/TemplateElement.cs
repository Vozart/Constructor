using Core.Content;


namespace GUI.Content.Templates;

public class TemplateElement : ContentView
{
	public event EventHandler ButtonClicked;
	public event EventHandler OnChanged;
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

	public Editor countEditor = new Editor()
	{
		Text = "1",
		Keyboard = Keyboard.Numeric,
		MaxLength = 3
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

	private Grid grid = new Grid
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

	public TemplateElement()
	{
		ToolTipProperties.SetText(status, "Вы выбрали только категорию задания.");

		var dropBox = new Picker();
		foreach (var i in TaskInfo.GetKeys())
			dropBox.Items.Add(i);

		dropBox.SelectedItem = dropBox.Items[2];

		dropBox.SelectedIndexChanged += OnSelectChanged;
		dropBox.SelectedIndexChanged += (sender, e) => OnChanged?.Invoke(this, EventArgs.Empty);

		grid.Add(dropBox, 0, 0);

		Dispatcher.Dispatch(() => OnSelectChanged(dropBox, EventArgs.Empty));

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

		gridTitle.Add(title, 1, 0);

		grid.Add(gridTitle, 1, 0);

		grid.Add(info, 1, 1);

		countEditor.TextChanged += CountEditor_TextChanged;
		grid.Add(countEditor, 0, 2);

		Content = grid;
	}

	private void CountEditor_TextChanged(object sender, TextChangedEventArgs e)
	{
		if (sender is not Editor editor)
			return;

		if (!e.NewTextValue.All(char.IsDigit) || (e.NewTextValue.Length != 1 && e.NewTextValue.All(x => x == '0')) || (e.NewTextValue.First() == '0' && e.NewTextValue.Any(x => x != '0')))
		{
			editor.Text = e.OldTextValue ?? string.Empty;
			return;
		}

		OnChanged?.Invoke(this, EventArgs.Empty);
	}

	public int GetCount()
	{
		var editor = grid.Children.OfType<Editor>().First();

		return int.Parse(editor.Text);
	}

	public string GetTaskId()
	{
		var drop = grid.Children.OfType<Picker>().First();

		return drop.SelectedItem as string;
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
	private void OnSelectChanged(object sender, EventArgs e)
	{
		var selected = sender as Picker;
		var parts = ((string)selected.SelectedItem).Count('.');

		if (parts >= 2)
		{
			var data = TaskInfo.GetInfo(string.Join('.', ((string)selected.SelectedItem).Split('.').SkipLast(2)), new string[] { });
			title.Text = data[0];
			data = TaskInfo.GetInfo(string.Join('.', ((string)selected.SelectedItem).Split('.').SkipLast(1)), new string[] { });
			title.Text += " " + data[0];
			gridTitle.Remove(status);
			data = TaskInfo.GetInfo((string)selected.SelectedItem, new string[] { "N", "N", "N", "N", "N", "N" });
			info.Text = data[0];
		}
		else
		{
			var data = TaskInfo.GetInfo(string.Join('.', ((string)selected.SelectedItem).Split('.').SkipLast(1)), new string[] { });
			title.Text = data[0];
			data = TaskInfo.GetInfo(string.Join('.', ((string)selected.SelectedItem).Split('.')), new string[] { });
			title.Text += " " + data[0];
			try
			{
				gridTitle.Add(status, 0, 0);
			}
			catch
			{
			}
			info.Text = "";
		}

		OnChanged.Invoke(this, EventArgs.Empty);
	}
}