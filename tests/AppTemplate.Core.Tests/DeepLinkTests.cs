using AppTemplate.Core.Links;
using AppTemplate.Core.Push;

namespace AppTemplate.Core.Tests;

public class DeepLinkTests
{
    private readonly DeepLinkRouter _router = new DeepLinkRouter("apptemplate", new Uri("https://example.com/app/"))
        .Map("settings", _ => "//main/settings")
        .Map("orders/{id}", p => int.TryParse(p["id"], out var id) && id > 0 ? $"//main/home/order-details?id={id}" : null)
        .Map("promo/{code}", p => "//main/home", requiresSignIn: false);

    [Theory]
    [InlineData("apptemplate://settings")]
    [InlineData("apptemplate:///settings")]
    [InlineData("APPTEMPLATE://Settings/")]
    [InlineData("https://example.com/app/settings")]
    [InlineData("https://EXAMPLE.com/app/settings?utm_source=mail")]
    public void Custom_scheme_and_web_links_reach_the_same_route(string url)
    {
        Assert.Equal("//main/settings", _router.Match(new Uri(url))?.Route);
    }

    [Fact]
    public void Captures_path_values_and_query_string()
    {
        var link = _router.Match(new Uri("apptemplate://orders/42?tab=items&note=hello%20there"));

        Assert.NotNull(link);
        Assert.Equal("//main/home/order-details?id=42", link.Route);
        Assert.Equal("42", link.Parameters["id"]);
        Assert.Equal("items", link.Parameters["tab"]);
        Assert.Equal("hello there", link.Parameters["note"]);
        Assert.True(link.RequiresSignIn);
    }

    [Fact]
    public void Path_capture_wins_over_a_query_value_with_the_same_name()
    {
        Assert.Equal("42", _router.Match(new Uri("apptemplate://orders/42?id=999"))!.Parameters["id"]);
    }

    [Theory]
    [InlineData("apptemplate://orders/abc")]            // builder rejects a malformed id
    [InlineData("apptemplate://orders/42/extra")]       // wrong segment count
    [InlineData("apptemplate://unknown")]               // no mapping
    [InlineData("https://evil.example.org/app/settings")] // someone else's host
    [InlineData("http://example.com/app/settings")]     // not https
    [InlineData("https://example.com/other/settings")]  // outside the app's path
    [InlineData("otherapp://settings")]                 // another app's scheme
    public void Anything_unexpected_is_rejected(string url)
    {
        Assert.Null(_router.Match(new Uri(url)));
    }

    [Fact]
    public void Inbox_waits_for_the_app_and_for_sign_in()
    {
        var inbox = new DeepLinkInbox();
        inbox.Put(_router.Match(new Uri("apptemplate://settings"))!);

        Assert.Null(inbox.TakeIfOpenable(appReady: false, signedIn: true)); // cold start: Shell not ready
        Assert.Null(inbox.TakeIfOpenable(appReady: true, signedIn: false)); // on the login page
        Assert.True(inbox.HasPending);

        Assert.Equal("//main/settings", inbox.TakeIfOpenable(appReady: true, signedIn: true)?.Route);
        Assert.False(inbox.HasPending); // opened once only
    }

    [Fact]
    public void Public_links_open_without_sign_in_and_only_the_newest_link_is_kept()
    {
        var inbox = new DeepLinkInbox();
        inbox.Put(_router.Match(new Uri("apptemplate://settings"))!);
        inbox.Put(_router.Match(new Uri("apptemplate://promo/SPRING"))!);

        Assert.Equal("//main/home", inbox.TakeIfOpenable(appReady: true, signedIn: false)?.Route);
        Assert.Null(inbox.TakeIfOpenable(appReady: true, signedIn: true));
    }

    [Fact]
    public void Push_payload_link_is_parsed_when_valid()
    {
        Assert.Equal(new Uri("apptemplate://orders/42"),
            new PushMessage("Shipped", null, new Dictionary<string, string> { ["link"] = "apptemplate://orders/42" }).Link);
        Assert.Null(new PushMessage("Hi", null, new Dictionary<string, string> { ["link"] = "not a url" }).Link);
        Assert.Null(new PushMessage("Hi", null, new Dictionary<string, string>()).Link);
    }
}
