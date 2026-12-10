using MudBlazor;

namespace SupermarketSystem.Components;

internal static class SupermarketTheme
{
    internal static MudTheme Default { get; } = new()
    {
        PaletteLight = new PaletteLight
        {
            Primary = Colors.Green.Darken4,
            Secondary = Colors.Green.Lighten3,
            Tertiary = Colors.Green.Lighten4,
            Surface = Colors.Green.Lighten5,
            AppbarBackground = "ffffff",
            AppbarText = "000000",
        },
        LayoutProperties = new LayoutProperties
        {
            DefaultBorderRadius = "20px"
        }
    };
}
