using System.Windows.Input;
using MAUI.Material.Resources;

namespace MAUI.Material;

/// <summary>A persistent page-level message with primary and dismiss actions.</summary>
public class MaterialBanner : MaterialSurface
{
    public static readonly BindableProperty TextProperty = BindableProperty.Create(nameof(Text), typeof(string), typeof(MaterialBanner), string.Empty, propertyChanged: OnChanged);
    public static readonly BindableProperty ActionTextProperty = BindableProperty.Create(nameof(ActionText), typeof(string), typeof(MaterialBanner), string.Empty, propertyChanged: OnChanged);
    public static readonly BindableProperty ActionCommandProperty = BindableProperty.Create(nameof(ActionCommand), typeof(ICommand), typeof(MaterialBanner));
    public static readonly BindableProperty ActionCommandParameterProperty = BindableProperty.Create(nameof(ActionCommandParameter), typeof(object), typeof(MaterialBanner));
    public static readonly BindableProperty IsOpenProperty = BindableProperty.Create(nameof(IsOpen), typeof(bool), typeof(MaterialBanner), true, BindingMode.TwoWay, propertyChanged: OnChanged);

    private readonly MaterialLabel _message;
    private readonly MaterialButton _action;
    private readonly MaterialButton _dismiss;

    public MaterialBanner()
    {
        CornerRadius = 0;
        Elevation = 2;
        Padding = 16;
        _message = new MaterialLabel { TypeScale = MaterialTypeScale.Body2, VerticalTextAlignment = TextAlignment.Center };
        _message.SetDynamicResource(Label.TextColorProperty, MaterialConstants.Color.OnSurface);
        _action = new MaterialButton { ButtonType = MaterialButtonType.Text };
        _action.Clicked += (_, _) => InvokeAction();
        _dismiss = new MaterialButton { Text = "Dismiss", ButtonType = MaterialButtonType.Text };
        _dismiss.Clicked += (_, _) => IsOpen = false;
        var actions = new HorizontalStackLayout { Spacing = 4, Children = { _action, _dismiss } };
        var grid = new Grid { ColumnDefinitions = { new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto) }, ColumnSpacing = 12 };
        grid.Add(_message); grid.Add(actions, 1);
        Content = grid;
        Refresh();
    }

    public event EventHandler? ActionInvoked;
    public string Text { get => (string)GetValue(TextProperty); set => SetValue(TextProperty, value); }
    public string ActionText { get => (string)GetValue(ActionTextProperty); set => SetValue(ActionTextProperty, value); }
    public ICommand? ActionCommand { get => (ICommand?)GetValue(ActionCommandProperty); set => SetValue(ActionCommandProperty, value); }
    public object? ActionCommandParameter { get => GetValue(ActionCommandParameterProperty); set => SetValue(ActionCommandParameterProperty, value); }
    public bool IsOpen { get => (bool)GetValue(IsOpenProperty); set => SetValue(IsOpenProperty, value); }

    private static void OnChanged(BindableObject bindable, object oldValue, object newValue) => ((MaterialBanner)bindable).Refresh();
    private void Refresh()
    {
        IsVisible = IsOpen;
        _message.Text = Text;
        _action.Text = ActionText;
        _action.IsVisible = !string.IsNullOrWhiteSpace(ActionText);
    }
    private void InvokeAction()
    {
        ActionInvoked?.Invoke(this, EventArgs.Empty);
        if (ActionCommand?.CanExecute(ActionCommandParameter) == true) ActionCommand.Execute(ActionCommandParameter);
    }
}
