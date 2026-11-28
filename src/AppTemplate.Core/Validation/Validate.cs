using System.Text.RegularExpressions;
using AppTemplate.Core.Resources;

namespace AppTemplate.Core.Validation;

/// <summary>
/// Validation rules. Rules are NOT UI: they return an error message (or null) and the ViewModel
/// puts that message on a FormField's <c>Error</c>. Atom shows state, molecule shows message, rule lives here.
/// Messages come from <see cref="Strings"/>, so they follow the app language; pass <c>field</c> already translated.
/// <code>
/// EmailError = Validate.First(Validate.Required(Email, Strings.Login_Email), Validate.Email(Email));
/// </code>
/// </summary>
public static partial class Validate
{
    public static string? Required(string? value, string? field = null) =>
        string.IsNullOrWhiteSpace(value) ? Format(Strings.Validation_Required, Field(field)) : null;

    public static string? Email(string? value) =>
        string.IsNullOrWhiteSpace(value) || EmailRegex().IsMatch(value.Trim()) ? null : Strings.Validation_Email;

    public static string? MinLength(string? value, int min, string? field = null) =>
        string.IsNullOrEmpty(value) || value.Length >= min ? null : Format(Strings.Validation_MinLength, Field(field), min);

    public static string? MaxLength(string? value, int max, string? field = null) =>
        value is null || value.Length <= max ? null : Format(Strings.Validation_MaxLength, Field(field), max);

    public static string? Matches(string? value, string? other, string? message = null) =>
        value == other ? null : message ?? Strings.Validation_Mismatch;

    /// <summary>First non-null message, so a field shows one error at a time.</summary>
    public static string? First(params string?[] errors)
    {
        foreach (var error in errors)
            if (error is not null) return error;
        return null;
    }

    /// <summary>True when every message is null.</summary>
    public static bool AllValid(params string?[] errors) => errors.All(e => e is null);

    private static string Field(string? field) => field ?? Strings.Validation_ThisField;

    private static string Format(string template, params object[] args) =>
        string.Format(System.Globalization.CultureInfo.CurrentCulture, template, args);

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.CultureInvariant)]
    private static partial Regex EmailRegex();
}
