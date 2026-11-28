using AppTemplate.Animations;

namespace AppTemplate.Components.Molecules.Forms;

/// <summary>
/// Shared shell for form-field molecules: title label + control + error/hint message.
/// Derived fields call <see cref="SetControl"/> and react to <see cref="OnInvalidChanged"/>.
/// The ViewModel owns the rule and sets <see cref="Error"/>; the field only displays it.
/// </summary>
public abstract class FieldBase : ContentView
{
    public static readonly BindableProperty TitleProperty = BindableProperty.Create(
        nameof(Title), typeof(string), typeof(FieldBase), null,
        propertyChanged: (b, _, _) => ((FieldBase)b).UpdateTitle());

    public static readonly BindableProperty IsRequiredProperty = BindableProperty.Create(
        nameof(IsRequired), typeof(bool), typeof(FieldBase), false,
        propertyChanged: (b, _, _) => ((FieldBase)b).UpdateTitle());

    public static readonly BindableProperty ErrorProperty = BindableProperty.Create(
        nameof(Error), typeof(string), typeof(FieldBase), null,
        propertyChanged: (b, o, n) => ((FieldBase)b).UpdateMessages((string?)o, (string?)n));

    public static readonly BindableProperty HintProperty = BindableProperty.Create(
        nameof(Hint), typeof(string), typeof(FieldBase), null,
        propertyChanged: (b, _, _) => { var s = (FieldBase)b; s.UpdateMessages(s.Error, s.Error); });

    protected readonly Label TitleLabel = new() { IsVisible = false };
    protected readonly Label ErrorLabel = new() { IsVisible = false };
    protected readonly Label HintLabel = new() { IsVisible = false };
    private readonly VerticalStackLayout _stack = new() { Spacing = 6 };

    protected FieldBase()
    {
        TitleLabel.SetDynamicResource(StyleProperty, "TextLabel");
        ErrorLabel.SetDynamicResource(StyleProperty, "TextError");
        HintLabel.SetDynamicResource(StyleProperty, "TextCaption");
        _stack.Add(TitleLabel);
        _stack.Add(ErrorLabel);
        _stack.Add(HintLabel);
        Content = _stack;
    }

    public string? Title { get => (string?)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    public bool IsRequired { get => (bool)GetValue(IsRequiredProperty); set => SetValue(IsRequiredProperty, value); }
    public string? Error { get => (string?)GetValue(ErrorProperty); set => SetValue(ErrorProperty, value); }
    public string? Hint { get => (string?)GetValue(HintProperty); set => SetValue(HintProperty, value); }

    /// <summary>Insert the field's control between the title and the messages.</summary>
    protected void SetControl(View control) => _stack.Insert(1, control);

    protected abstract void OnInvalidChanged(bool isInvalid);

    /// <summary>Called when the title changes so the control can use it as its accessible name.</summary>
    protected virtual void OnTitleChanged(string? title) { }

    private void UpdateTitle()
    {
        TitleLabel.Text = IsRequired ? $"{Title} *" : Title;
        TitleLabel.IsVisible = !string.IsNullOrEmpty(Title);
        OnTitleChanged(Title);
    }

    private void UpdateMessages(string? oldError, string? newError)
    {
        var hasError = !string.IsNullOrEmpty(newError);
        OnInvalidChanged(hasError);
        ErrorLabel.Text = newError;
        ErrorLabel.IsVisible = hasError;
        HintLabel.Text = Hint;
        HintLabel.IsVisible = !hasError && !string.IsNullOrEmpty(Hint);
        if (hasError && string.IsNullOrEmpty(oldError))
        {
            _ = ErrorLabel.FadeInAsync(Motion.Fast);
            SemanticScreenReader.Announce(newError!);
        }
    }
}
