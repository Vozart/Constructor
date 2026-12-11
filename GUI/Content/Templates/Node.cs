using System.Collections.ObjectModel;
using System.Windows.Input;
using Microsoft.Maui.Controls;

namespace GUI.Content.Templates;

public class Node : ContentView
{
    public event EventHandler<(string, int)?>? OnChanged;
    public string Id { get; protected set; }
    public string Title { get; protected set; }

    public ObservableCollection<Node> Children { get; } = new();
    public bool HasChildren => Children.Count > 0;

    private bool _isExpanded;
    public bool IsExpanded
    {
        get => _isExpanded;
        set
        {
            if (_isExpanded == value) return;
            _isExpanded = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(Arrow));
            if (_childrenContainer != null)
                _childrenContainer.IsVisible = value;
        }
    }

    public string Arrow => !HasChildren ? "" : (IsExpanded ? "▼" : "▶");

    public ICommand ToggleCommand { get; }

    protected VerticalStackLayout _childrenContainer;

    public Node(string id, string title) : this(id, title, initialize: true) { }

    protected Node(string id, string title, bool initialize)
    {
        Id = id;
        Title = title;
        HorizontalOptions = LayoutOptions.Fill;
        VerticalOptions = LayoutOptions.Start;
        ToggleCommand = new Command(Toggle);

        if (initialize) BuildLayout();
    }

    protected virtual void Toggle()
    {
        if (HasChildren) IsExpanded = !IsExpanded;
    }

    protected virtual void BuildLayout()
    {
        var arrow = new Label
        {
            FontSize = 14,
            WidthRequest = 20,
            VerticalOptions = LayoutOptions.Center
        };
        arrow.SetBinding(Label.TextProperty, new Binding(nameof(Arrow), source: this));

        var title = new Label
        {
            Text = Title,
            FontSize = 15,
            VerticalOptions = LayoutOptions.Center
        };

        var headerContent = CreateHeaderContent(arrow, title);

        var headerBorder = new Border
        {
            Content = headerContent,
            StrokeThickness = 0,
            Padding = new Thickness(10, 8),
            Margin = new Thickness(0, 2)
        };
        headerBorder.GestureRecognizers.Add(new TapGestureRecognizer { Command = ToggleCommand });

        _childrenContainer = new VerticalStackLayout
        {
            Margin = new Thickness(20, 0, 0, 0),
            Spacing = 2,
            IsVisible = false
        };

        // Дети — уже View, добавляем их напрямую (BindableLayout тут не нужен)
        Children.CollectionChanged += (s, e) =>
        {
            if (e.OldItems != null)
                foreach (Node n in e.OldItems) _childrenContainer.Children.Remove(n);
            if (e.NewItems != null)
                foreach (Node n in e.NewItems) _childrenContainer.Children.Add(n);

            OnPropertyChanged(nameof(HasChildren));
            OnPropertyChanged(nameof(Arrow));
        };

        // Если дети уже добавлены до BuildLayout — покажем их
        foreach (var n in Children) _childrenContainer.Children.Add(n);

        var root = new VerticalStackLayout
        {
            Spacing = 0,
            HorizontalOptions = LayoutOptions.Fill
        };
        root.Children.Add(headerBorder);
        root.Children.Add(_childrenContainer);
        Content = root;
    }

    /// <summary>
    /// Шапка узла. NodeView переопределяет — вставляет Editor между id и title.
    /// </summary>
    protected virtual View CreateHeaderContent(Label arrow, Label title)
    {
        var grid = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition { Width = GridLength.Auto },
                new ColumnDefinition { Width = GridLength.Star }
            }
        };
        grid.Add(arrow, 0, 0);
        grid.Add(title, 1, 0);
        return grid;
    }
}