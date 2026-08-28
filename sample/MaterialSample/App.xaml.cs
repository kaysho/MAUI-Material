using Microsoft.Extensions.DependencyInjection;

namespace MaterialSample
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MAUI.Material.Material.Initialize(this, new MAUI.Material.MaterialConfiguration
            {
                Colors = new MAUI.Material.MaterialColorConfiguration
                {
                    Primary = Color.FromArgb("#512BD4"),
                    PrimaryVariant = Color.FromArgb("#2B0B98"),
                    Secondary = Color.FromArgb("#6750A4"),
                    SecondaryVariant = Color.FromArgb("#4F378B"),
                    Background = Color.FromArgb("#FFFBFE"),
                    Surface = Colors.White,
                    OnBackground = Color.FromArgb("#1C1B1F"),
                    OnSurface = Color.FromArgb("#1C1B1F")
                },
                Fonts = new MAUI.Material.MaterialFontConfiguration
                {
                    H4 = "OpenSansRegular",
                    H5 = "OpenSansRegular",
                    H6 = "OpenSansSemibold",
                    Subtitle1 = "OpenSansRegular",
                    Subtitle2 = "OpenSansSemibold",
                    Body1 = "OpenSansRegular",
                    Body2 = "OpenSansRegular",
                    Button = "OpenSansSemibold",
                    Caption = "OpenSansRegular",
                    Overline = "OpenSansSemibold"
                },
                Sizes = new MAUI.Material.MaterialSizeConfiguration
                {
                    ButtonHeight = 48,
                    ButtonCornerRadius = 8,
                    SliderHeight = 27
                }
            });
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new MAUI.Material.MaterialNavigationPage(new MainPage()));
        }
    }
}
