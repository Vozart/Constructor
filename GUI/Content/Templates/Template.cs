namespace GUI.Content.Templates;

public class Template : ContentView
{
    public event EventHandler ScrollToBottomRequested;
    public event EventHandler OnChanged;
    public string name { get; set; } = string.Empty;

    public CheckBox mix = new CheckBox { HorizontalOptions = LayoutOptions.Start, VerticalOptions = LayoutOptions.Center };
    public VerticalStackLayout _stack = new()
    {
        HorizontalOptions = LayoutOptions.Fill,
        VerticalOptions = LayoutOptions.Start
    };
    public Grid grid = new Grid
    {
        RowDefinitions =
                {
                    new RowDefinition { Height = new GridLength(1, GridUnitType.Star) },
                    new RowDefinition { Height = new GridLength(1, GridUnitType.Star) },
                    new RowDefinition { Height = new GridLength(1, GridUnitType.Star) }
                },
        ColumnDefinitions =
                {
                    new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) },
                    new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) },
                    new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) }
                },
        RowSpacing = 10,
        ColumnSpacing = 10,
        Padding = new Thickness(20)
    };

    public View? LastAddedView { get; private set; }

    public Template()
    {
        HorizontalOptions = LayoutOptions.Fill;
        VerticalOptions = LayoutOptions.Start;
        Content = _stack;

        var checkGrid = new Grid
        {
            RowDefinitions =
                {
                    new RowDefinition { Height = new GridLength(1, GridUnitType.Auto) }
                },
            ColumnDefinitions =
                {
                    new ColumnDefinition { Width = new GridLength(1, GridUnitType.Auto) },
                    new ColumnDefinition { Width = new GridLength(1, GridUnitType.Auto) }
                }
        };

        checkGrid.Add(mix, 0, 0);
        checkGrid.Add(new Label { Text = "Перемешать?", HorizontalOptions = LayoutOptions.Start, VerticalOptions = LayoutOptions.Center }, 1, 0);
        grid.Add(checkGrid, 0, 0);

        AddElement(grid);

        var button = new Button() { Text = "+" };
        button.Clicked += OnAddButtonClicked;

        AddElement(button);
    }

    public string[] GetVariantsId() => _stack.Children
    .OfType<Border>()
    .Select(x => x.Content)
    .OfType<TemplateElement>()
    .SelectMany(te =>
    {
        return Enumerable.Range(0, int.Parse(te.countEditor.Text)).Select(_ => te.GetTaskId());
    })
    .ToArray();
    private void OnDeleteButtonClicke(object sender, EventArgs e)
    {
        RemoveElement((IView)sender);
    }

    private void SwapElement(object? sender, bool e)
    {
        var border = (sender as TemplateElement)?.Parent as Border;
        if (border == null) return;

        int index = _stack.Children.IndexOf(border);
        if (index < 0) return;

        int target = e ? index - 1 : index + 1;

        if (target < 1 || target >= _stack.Children.Count - 1) return;

        MainThread.BeginInvokeOnMainThread(() =>
        {
            int i = Math.Min(index, target);
            int j = Math.Max(index, target);

            var a = _stack.Children[i];
            var b = _stack.Children[j];

            _stack.Children.RemoveAt(j);
            _stack.Children.RemoveAt(i);
            _stack.Children.Insert(i, b);
            _stack.Children.Insert(j, a);
        });
    }
    public void RemoveElement(IView view)
    {
        var border = view?.Parent as Border;
        if (border == null) return;

        _stack.Children.Remove(border);
        OnChanged.Invoke(this, EventArgs.Empty);
    }
    public void AddElement(IView view)
    {
        _stack.Children.Add(new Border() { Content = (View)view });
    }

    public void AddElementBefore(IView view)
    {
        var border = new Border { Content = (View)view };

        if (_stack.Children.Count == 0)
        {
            _stack.Children.Add(border);
            return;
        }

        _stack.Children.Insert(_stack.Children.Count - 1, border);
    }

    private void OnAddButtonClicked(object sender, EventArgs e)
    {
        var border = (sender as Button)?.Parent as Border;
        if (border == null) return;

        int index = _stack.Children.IndexOf(border);
        _stack.Children.RemoveAt(index);

        var newButton = new Button { Text = "+" };
        newButton.Clicked += OnAddButtonClicked;

        var element = new TemplateElement();
        element.ButtonClicked += OnDeleteButtonClicke;
        element.OnSwapButtonClicked += SwapElement;
        element.OnChanged += OnTemplateElementChanged;

        var elementBorder = new Border { Content = element };
        var buttonBorder = new Border { Content = newButton };

        _stack.Children.Insert(index, elementBorder);
        _stack.Children.Insert(index + 1, buttonBorder);

        LastAddedView = buttonBorder;
        ScrollToBottomRequested?.Invoke(this, EventArgs.Empty);
    }

    private void OnTemplateElementChanged(object sender, EventArgs e)
    {
        OnChanged.Invoke(this, EventArgs.Empty);
    }

}