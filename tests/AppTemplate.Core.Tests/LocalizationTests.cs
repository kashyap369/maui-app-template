using System.Globalization;
using AppTemplate.Core.Localization;
using AppTemplate.Core.Resources;
using AppTemplate.Core.Validation;

namespace AppTemplate.Core.Tests;

public class LocalizationTests
{
    [Fact]
    public void Explicit_supported_choice_wins_over_the_device()
    {
        var culture = Languages.Resolve("ar", CultureInfo.GetCultureInfo("en-US"));

        Assert.Equal("ar", culture.Name);
        Assert.True(culture.TextInfo.IsRightToLeft);
    }

    [Fact]
    public void System_choice_keeps_the_device_culture_when_its_language_is_supported()
    {
        var culture = Languages.Resolve(Languages.SystemCode, CultureInfo.GetCultureInfo("ar-SA"));

        Assert.Equal("ar-SA", culture.Name); // region kept for number/date formatting
    }

    [Theory]
    [InlineData("")]       // System, device language not translated
    [InlineData("xx")]     // stale/unknown stored code
    public void Unsupported_language_falls_back_to_English(string selected)
    {
        var culture = Languages.Resolve(selected, CultureInfo.GetCultureInfo("fr-FR"));

        Assert.Equal(Languages.FallbackCode, culture.Name);
    }

    [Fact]
    public void Every_supported_language_resolves_to_its_own_translations()
    {
        foreach (var language in Languages.Supported)
        {
            var culture = CultureInfo.GetCultureInfo(language.Code);
            var settings = Strings.ResourceManager.GetString(nameof(Strings.Tab_Settings), culture);
            Assert.False(string.IsNullOrEmpty(settings), $"{language.Code} has no Tab_Settings");
        }
        Assert.NotEqual(
            Strings.ResourceManager.GetString(nameof(Strings.Tab_Settings), CultureInfo.GetCultureInfo("en")),
            Strings.ResourceManager.GetString(nameof(Strings.Tab_Settings), CultureInfo.GetCultureInfo("ar")));
    }

    [Fact]
    public void Every_translation_has_every_key_with_the_same_placeholders()
    {
        var neutral = Strings.ResourceManager.GetResourceSet(CultureInfo.InvariantCulture, true, false)!
            .Cast<System.Collections.DictionaryEntry>().ToDictionary(e => (string)e.Key, e => (string)e.Value!);

        foreach (var language in Languages.Supported.Where(l => l.Code != Languages.FallbackCode))
        {
            var set = Strings.ResourceManager.GetResourceSet(CultureInfo.GetCultureInfo(language.Code), true, false);
            Assert.True(set is not null, $"no satellite resources for {language.Code}");
            var translated = set!.Cast<System.Collections.DictionaryEntry>().ToDictionary(e => (string)e.Key, e => (string)e.Value!);

            foreach (var (key, english) in neutral)
            {
                Assert.True(translated.ContainsKey(key), $"{language.Code} is missing {key}");
                Assert.Equal(Placeholders(english), Placeholders(translated[key]));
            }
        }
    }

    [Fact]
    public void Validation_messages_follow_the_UI_culture()
    {
        var previous = CultureInfo.CurrentUICulture;
        try
        {
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("ar");
            Assert.Equal("أدخل بريدًا إلكترونيًا صالحًا.", Validate.Email("nope"));

            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("en");
            Assert.Equal("Enter a valid email address.", Validate.Email("nope"));
        }
        finally
        {
            CultureInfo.CurrentUICulture = previous;
        }
    }

    private static string Placeholders(string s) =>
        string.Join(",", System.Text.RegularExpressions.Regex.Matches(s, @"\{\d+\}").Select(m => m.Value).Order());
}
