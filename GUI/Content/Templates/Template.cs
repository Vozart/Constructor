using System.ComponentModel;

namespace GUI.Content.Templates;

public class Template : ContentView
{
    public event EventHandler? ScrollToBottomRequested;
    public string name { get; set; } = string.Empty;

    public VerticalStackLayout _stack = new()
    {
        HorizontalOptions = LayoutOptions.Fill,
        VerticalOptions = LayoutOptions.Fill
    };
    public Template()
    {
        Content = _stack;
        var grid = new Grid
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
        var label = new Label { Text = "qasas", TextColor = Colors.Black };

        grid.Add(label, 0, 0);

        AddElement(grid);

        var button = new Button() { Text = "+" };
        button.Clicked += OnAddButtonClicked;

        AddElement(button);
    }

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

        if (target < 0 || target >= _stack.Children.Count - 1) return;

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

        _stack.Children.Insert(index, new Border { Content = element });
        _stack.Children.Insert(index + 1, new Border { Content = newButton });

        ScrollToBottomRequested?.Invoke(this, EventArgs.Empty);
    }


}