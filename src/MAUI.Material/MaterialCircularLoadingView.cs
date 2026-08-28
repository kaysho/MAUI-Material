using MAUI.Material.Resources;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using SkiaSharp.Extended.UI.Controls;
using System.Globalization;
using System.Text;

namespace MAUI.Material;

/// <summary>A looping circular Material loading animation.</summary>
public class MaterialCircularLoadingView : SKLottieView, IMaterialTintableControl
{
    public static readonly BindableProperty TintColorProperty = BindableProperty.Create(
        nameof(TintColor), typeof(Color), typeof(MaterialCircularLoadingView), default(Color),
        propertyChanged: static (bindable, _, _) => ((MaterialCircularLoadingView)bindable).UpdateAnimationSource());

    public MaterialCircularLoadingView()
    {
        SetDynamicResource(TintColorProperty, MaterialConstants.Color.Secondary);
        RepeatCount = -1;
        IsAnimationEnabled = true;
        HorizontalOptions = LayoutOptions.Center;
        VerticalOptions = LayoutOptions.Center;
        WidthRequest = 30;
        HeightRequest = 30;
        UpdateAnimationSource();
    }

    public Color? TintColor
    {
        get => (Color?)GetValue(TintColorProperty);
        set => SetValue(TintColorProperty, value);
    }

    private void UpdateAnimationSource()
    {
        var color = TintColor ?? Color.FromArgb("#6200EE");
        var invariant = CultureInfo.InvariantCulture;
        var rgba = string.Join(",", new[]
        {
            color.Red.ToString(invariant),
            color.Green.ToString(invariant),
            color.Blue.ToString(invariant),
            color.Alpha.ToString(invariant)
        });
        var json = """
            {"v":"5.7.4","fr":60,"ip":0,"op":120,"w":64,"h":64,"nm":"Material circular loading","ddd":0,"assets":[],"layers":[{"ddd":0,"ind":1,"ty":4,"nm":"Spinner","sr":1,"ks":{"o":{"a":0,"k":100},"r":{"a":1,"k":[{"t":0,"s":[0],"e":[360]},{"t":120,"s":[360]}]},"p":{"a":0,"k":[32,32,0]},"a":{"a":0,"k":[0,0,0]},"s":{"a":0,"k":[100,100,100]}},"ao":0,"shapes":[{"ty":"gr","it":[{"d":1,"ty":"el","s":{"a":0,"k":[40,40]},"p":{"a":0,"k":[0,0]},"nm":"Circle"},{"ty":"st","c":{"a":0,"k":[__COLOR__]},"o":{"a":0,"k":100},"w":{"a":0,"k":5},"lc":2,"lj":2,"nm":"Stroke"},{"ty":"tm","s":{"a":0,"k":0},"e":{"a":0,"k":72},"o":{"a":0,"k":0},"m":1,"nm":"Trim"},{"ty":"tr","p":{"a":0,"k":[0,0]},"a":{"a":0,"k":[0,0]},"s":{"a":0,"k":[100,100]},"r":{"a":0,"k":0},"o":{"a":0,"k":100},"sk":{"a":0,"k":0},"sa":{"a":0,"k":0}}],"nm":"Spinner group"}],"ip":0,"op":120,"st":0,"bm":0}],"markers":[]}
            """.Replace("__COLOR__", rgba, StringComparison.Ordinal);
        var bytes = Encoding.UTF8.GetBytes(json);
        Source = new SKStreamLottieImageSource
        {
            Stream = _ => Task.FromResult<Stream?>(new MemoryStream(bytes, writable: false))
        };
    }
}
