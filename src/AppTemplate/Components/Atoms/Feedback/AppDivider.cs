namespace AppTemplate.Components.Atoms.Feedback;

/// <summary>ATOM - 1px hairline separator using the Border token.</summary>
public class AppDivider : BoxView
{
    public AppDivider()
    {
        HeightRequest = 1;
        HorizontalOptions = LayoutOptions.Fill;
        SetDynamicResource(ColorProperty, "Border");
        AutomationProperties.SetIsInAccessibleTree(this, false);
    }
}
