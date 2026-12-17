using System.Net;
using MedStock.Web.Endpoints;

namespace MedStock.Web.Tests;

[Collection("app")]
public class ThemeTests(MedStockFactory app)
{
    private async Task<string> Html(string url, string? cookie = null)
    {
        var req = new HttpRequestMessage(HttpMethod.Get, url);
        if (cookie is not null) req.Headers.TryAddWithoutValidation("Cookie", cookie);
        var res = await app.NewClient().SendAsync(req);
        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        return await res.Content.ReadAsStringAsync();
    }

    [Fact]
    public async Task NoChoice_FollowsSystemFromFirstPaint()
    {
        var html = await Html("/login");
        Assert.Contains("class=\"theme-system\"", html);
        Assert.Contains("mud-theme-provider-system-light", html);
        Assert.Contains("@media (prefers-color-scheme: light)", html);
        Assert.Contains("media=\"(prefers-color-scheme: light)\" content=\"#F8FAFC\"", html);
        Assert.Contains("href=\"theme/light?returnUrl=%2Flogin\"", html);
        Assert.Contains("href=\"theme/dark?returnUrl=%2Flogin\"", html);
        Assert.Contains("system-dark-only", html);
        Assert.Contains("system-light-only", html);
    }

    [Theory]
    [InlineData("light", "#F8FAFC", "theme/dark?returnUrl=%2Flogin")]
    [InlineData("dark", "#0B1120", "theme/light?returnUrl=%2Flogin")]
    public async Task SavedChoice_IsFixed(string mode, string color, string toggleHref)
    {
        var html = await Html("/login", $"theme={mode}");
        Assert.DoesNotContain("theme-system", html);
        Assert.DoesNotContain("mud-theme-provider-system-light", html);
        Assert.DoesNotContain("system-dark-only", html);
        Assert.Contains($"<meta name=\"theme-color\" content=\"{color}\"", html);
        Assert.Contains($"color-scheme:{mode}", html);
        Assert.Contains($"href=\"{toggleHref}\"", html);
    }

    [Fact]
    public async Task LoginToggle_KeepsTheReturnUrl()
    {
        var html = await Html("/login?returnUrl=%2Forders", "theme=dark");
        Assert.Contains("href=\"theme/light?returnUrl=%2Flogin%3FreturnUrl%3D%252Forders\"", html);
    }

    [Fact]
    public async Task Endpoint_OnLocalhost_SetsHostOnlyCookie()
    {
        var res = await app.NewClient().GetAsync("/theme/dark?returnUrl=%2Flogin");
        Assert.Equal("/login", res.Headers.Location?.OriginalString);
        var cookie = Assert.Single(res.Headers.GetValues("Set-Cookie"));
        Assert.StartsWith("theme=dark", cookie);
        Assert.DoesNotContain("domain=", cookie, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Endpoint_OnSiteDomain_SharesCookieWithThePortfolio()
    {
        var res = await app.NewClient().GetAsync("https://inventory.alonsomiguel.com/theme/light?returnUrl=%2Flogin");
        var cookies = res.Headers.GetValues("Set-Cookie").ToList();
        Assert.Contains(cookies, c => c.StartsWith("theme=light") && c.Contains("domain=alonsomiguel.com", StringComparison.OrdinalIgnoreCase));
        Assert.Contains(cookies, c => c.StartsWith("theme=;") && !c.Contains("domain=", StringComparison.OrdinalIgnoreCase));
    }

    [Theory]
    [InlineData("inventory.alonsomiguel.com", "alonsomiguel.com")]
    [InlineData("alonsomiguel.com", "alonsomiguel.com")]
    [InlineData("localhost", null)]
    [InlineData("notalonsomiguel.com", null)]
    public void CookieDomain_OnlyForTheSiteAndItsSubdomains(string host, string? expected) =>
        Assert.Equal(expected, AppEndpoints.ThemeCookieDomainFor(host));
}
