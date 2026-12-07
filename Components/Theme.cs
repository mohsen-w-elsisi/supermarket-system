using MudBlazor;

namespace SupermarketSystem.Components;

internal static class SupermarketTheme
{
    internal static MudTheme Default { get; } = new()
    {
        PaletteLight = new PaletteLight
        {
            Primary = "#294d3a",
            Secondary = "#7d9a64",
            Success = "#62844e",
            Surface = "#f5f5f5"
        },
        LayoutProperties = new LayoutProperties
        {
            DefaultBorderRadius = "20px"
        }
    };
}
