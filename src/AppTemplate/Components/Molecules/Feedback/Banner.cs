namespace AppTemplate.Components.Molecules.Feedback;

/// <summary>
/// MOLECULE - full-width announcement strip: an <see cref="InlineAlert"/> preset (Primary, solid, square corners,
/// close button). Put it outside the padded content (e.g. <c>ScreenLayout.Header</c> area or the top of a page grid)
/// so it spans the screen; inside padded content it simply fills the column.
/// <code>
/// &lt;ui:Banner Message="New version available" ActionText="Update" ActionCommand="{Binding UpdateCommand}"
///            IsDismissed="{Binding BannerHidden}" /&gt;
/// &lt;ui:Banner Tone="Warning" IsSolid="False" IsDismissible="False" Title="Maintenance" Message="Sunday 02:00-03:00" /&gt;
/// </code>
/// Customization: everything InlineAlert has (Tone · IsSolid · Icon · AccentColor · CornerRadius · ActionText ·
/// IsDismissible · IsDismissed · DismissCommand).
/// </summary>
public class Banner : InlineAlert
{
    public Banner()
    {
        Tone = Tone.Primary;
        IsSolid = true;
        IsDismissible = true;
        CornerRadius = 0;
        StrokeThickness = 0;
        Padding = new Thickness(16, 12);
    }
}
