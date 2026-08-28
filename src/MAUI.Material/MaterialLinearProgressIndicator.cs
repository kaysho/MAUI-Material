using MAUI.Material.Resources;

namespace MAUI.Material;

/// <summary>A determinate or animated indeterminate Material linear progress indicator.</summary>
public class MaterialLinearProgressIndicator : Grid
{
    public static readonly BindableProperty MinimumProperty = BindableProperty.Create(nameof(Minimum), typeof(double), typeof(MaterialLinearProgressIndicator), 0d, propertyChanged: OnProgressChanged);
    public static readonly BindableProperty MaximumProperty = BindableProperty.Create(nameof(Maximum), typeof(double), typeof(MaterialLinearProgressIndicator), 1d, propertyChanged: OnProgressChanged);
    public static readonly BindableProperty ValueProperty = BindableProperty.Create(nameof(Value), typeof(double), typeof(MaterialLinearProgressIndicator), 0d, propertyChanged: OnProgressChanged);
    public static readonly BindableProperty ProgressColorProperty = BindableProperty.Create(nameof(ProgressColor), typeof(Color), typeof(MaterialLinearProgressIndicator), default(Color), propertyChanged: OnColorChanged);
    public static readonly BindableProperty TrackColorProperty = BindableProperty.Create(nameof(TrackColor), typeof(Color), typeof(MaterialLinearProgressIndicator), default(Color), propertyChanged: OnColorChanged);
    public static readonly BindableProperty IsIndeterminateProperty = BindableProperty.Create(nameof(IsIndeterminate), typeof(bool), typeof(MaterialLinearProgressIndicator), false, propertyChanged: OnIndeterminateChanged);

    private readonly BoxView _track = new() { Opacity = .24 };
    private readonly BoxView _progress = new() { HorizontalOptions = LayoutOptions.Start };
    private CancellationTokenSource? _animation;

    public MaterialLinearProgressIndicator()
    {
        HeightRequest = 4;
        Children.Add(_track);
        Children.Add(_progress);
        SizeChanged += (_, _) => UpdateProgress();
        RefreshColors();
    }

    public double Minimum { get => (double)GetValue(MinimumProperty); set => SetValue(MinimumProperty, value); }
    public double Maximum { get => (double)GetValue(MaximumProperty); set => SetValue(MaximumProperty, value); }
    public double Value { get => (double)GetValue(ValueProperty); set => SetValue(ValueProperty, value); }
    public Color? ProgressColor { get => (Color?)GetValue(ProgressColorProperty); set => SetValue(ProgressColorProperty, value); }
    public Color? TrackColor { get => (Color?)GetValue(TrackColorProperty); set => SetValue(TrackColorProperty, value); }
    public bool IsIndeterminate { get => (bool)GetValue(IsIndeterminateProperty); set => SetValue(IsIndeterminateProperty, value); }

    protected override void OnHandlerChanged()
    {
        base.OnHandlerChanged();
        if (Handler is null)
        {
            _animation?.Cancel();
        }
        else if (IsIndeterminate)
        {
            UpdateAnimation();
        }
    }

    private static void OnProgressChanged(BindableObject bindable, object oldValue, object newValue) => ((MaterialLinearProgressIndicator)bindable).UpdateProgress();
    private static void OnColorChanged(BindableObject bindable, object oldValue, object newValue) => ((MaterialLinearProgressIndicator)bindable).RefreshColors();
    private static void OnIndeterminateChanged(BindableObject bindable, object oldValue, object newValue) => ((MaterialLinearProgressIndicator)bindable).UpdateAnimation();

    private void RefreshColors()
    {
        if (TrackColor is null) _track.SetDynamicResource(BoxView.ColorProperty, MaterialConstants.Color.Primary); else _track.Color = TrackColor;
        if (ProgressColor is null) _progress.SetDynamicResource(BoxView.ColorProperty, MaterialConstants.Color.Primary); else _progress.Color = ProgressColor;
    }

    private void UpdateProgress()
    {
        if (IsIndeterminate || Width <= 0) return;
        var range = Maximum - Minimum;
        var fraction = range <= 0 ? 0 : Math.Clamp((Value - Minimum) / range, 0, 1);
        _progress.WidthRequest = Width * fraction;
        _progress.TranslationX = 0;
    }

    private async void UpdateAnimation()
    {
        _animation?.Cancel();
        if (!IsIndeterminate)
        {
            UpdateProgress();
            return;
        }
        _animation = new CancellationTokenSource();
        var token = _animation.Token;
        try
        {
            while (!token.IsCancellationRequested)
            {
                var width = Math.Max(Width, 1);
                _progress.WidthRequest = width * .35;
                _progress.TranslationX = -_progress.WidthRequest;
                await _progress.TranslateToAsync(width, 0, 900, Easing.CubicInOut);
            }
        }
        catch (TaskCanceledException) { }
    }
}
