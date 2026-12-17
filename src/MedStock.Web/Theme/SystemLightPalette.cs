using System.Text;
using Microsoft.AspNetCore.Components.Rendering;
using MudBlazor;

namespace MedStock.Web.Theme;

/// <summary>
/// The light palette, wrapped in <c>@media (prefers-color-scheme: light)</c>. Rendered after the main
/// <see cref="MudThemeProvider"/> only while there is no saved theme choice, so a visitor whose OS is in light mode
/// gets light colors on the very first paint, also on static pages that never open a circuit (no JS, no flash).
/// The CSS comes from MudBlazor's own <see cref="MudThemeProvider.GenerateTheme"/>; nothing is hand-written.
/// Use with <c>IsDarkMode="false"</c> and <c>ObserveSystemDarkModeChange="false"</c>.
/// </summary>
public sealed class SystemLightPalette : MudThemeProvider
{
    protected override void BuildRenderTree(RenderTreeBuilder builder)
    {
        var css = new StringBuilder("<style class='mud-theme-provider-system-light'>@media (prefers-color-scheme: light){");
        css.Append(GetTheme().PseudoCss.Scope).Append('{');
        GenerateTheme(css);
        css.Append("}}</style>");
        builder.AddMarkupContent(0, css.ToString());
    }

    // The base class stops MudBlazor's global system-theme watcher on dispose, which would also stop the main provider's.
    // This instance never starts one, so there is nothing to release.
    protected override ValueTask DisposeAsyncCore() => ValueTask.CompletedTask;
}
