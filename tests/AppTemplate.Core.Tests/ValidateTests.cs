using AppTemplate.Core.Validation;

namespace AppTemplate.Core.Tests;

public class ValidateTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Required_fails_for_blank(string? value) =>
        Assert.Equal("Email is required.", Validate.Required(value, "Email"));

    [Fact]
    public void Required_passes_for_text() => Assert.Null(Validate.Required("a"));

    [Theory]
    [InlineData("alex@example.com")]
    [InlineData(" alex@example.co.uk ")]
    [InlineData("")] // empty is Required's job, not Email's
    public void Email_accepts_valid_or_empty(string value) => Assert.Null(Validate.Email(value));

    [Theory]
    [InlineData("alex")]
    [InlineData("alex@")]
    [InlineData("alex@example")]
    [InlineData("a b@example.com")]
    public void Email_rejects_invalid(string value) => Assert.NotNull(Validate.Email(value));

    [Fact]
    public void MinLength_checks_length()
    {
        Assert.NotNull(Validate.MinLength("abc", 4, "Password"));
        Assert.Null(Validate.MinLength("abcd", 4, "Password"));
    }

    [Fact]
    public void First_returns_first_error_only() =>
        Assert.Equal("one", Validate.First(null, "one", "two"));

    [Fact]
    public void AllValid_is_true_only_when_every_message_is_null()
    {
        Assert.True(Validate.AllValid(null, null));
        Assert.False(Validate.AllValid(null, "bad"));
    }
}
