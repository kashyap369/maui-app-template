using System.Text.RegularExpressions;

namespace AppTemplate.Core.Validation;

/// <summary>
/// Validation rules. Rules are NOT UI: they return an error message (or null) and the ViewModel
/// puts that message on a FormField's <c>Error</c>. Atom shows state, molecule shows message, rule lives here.
/// <code>
/// EmailError = Validate.First(Validate.Required(Email, "Email"), Validate.Email(Email));
/// </code>
/// </summary>
public static partial class Validate
{
    public static string? Required(string? value, string field = "This field") =>
        string.IsNullOrWhiteSpace(value) ? $"{field} is required." : null;

    public static string? Email(string? value) =>
        string.IsNullOrWhiteSpace(value) || EmailRegex().IsMatch(value.Trim()) ? null : "Enter a valid email address.";

    public static string? MinLength(string? value, int min, string field = "This field") =>
        string.IsNullOrEmpty(value) || value.Length >= min ? null : $"{field} must be at least {min} characters.";

    public static string? MaxLength(string? value, int max, string field = "This field") =>
        value is null || value.Length <= max ? null : $"{field} must be at most {max} characters.";

    public static string? Matches(string? value, string? other, string message = "Values do not match.") =>
        value == other ? null : message;

    /// <summary>First non-null message, so a field shows one error at a time.</summary>
    public static string? First(params string?[] errors)
    {
        foreach (var error in errors)
            if (error is not null) return error;
        return null;
    }

    /// <summary>True when every message is null.</summary>
    public static bool AllValid(params string?[] errors) => errors.All(e => e is null);

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.CultureInvariant)]
    private static partial Regex EmailRegex();
}
