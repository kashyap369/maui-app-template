using AppTemplate.Components.Atoms.Badges;
using AppTemplate.Components.Atoms.Buttons;
using AppTemplate.Components.Atoms.Inputs;
using AppTemplate.Components.Molecules.Feedback;
using AppTemplate.Components.Molecules.Forms;
using AppTemplate.Components.Organisms.Overlays;

namespace AppTemplate.Tests;

// UI-kit components without a device: create them, set properties like a page would, and check what they show.
public class AppButtonTests
{
    [Fact]
    public void Loading_shows_the_spinner_and_detaches_the_command()
    {
        var command = new Command(() => { });
        var button = new AppButton { Text = "Save", Command = command };
        var native = Ui.Find<Button>(button).Single();
        var spinner = Ui.Find<ActivityIndicator>(button).Single();

        button.IsLoading = true;
        Assert.True(spinner.IsVisible && spinner.IsRunning);
        Assert.Null(native.Command);              // a second tap can't submit twice
        Assert.True(native.InputTransparent);

        button.IsLoading = false;
        Assert.False(spinner.IsVisible);
        Assert.Same(command, native.Command);
        Assert.Equal("Save", native.Text);
    }

    [Fact]
    public void A_click_raises_Clicked_and_runs_the_command_with_its_parameter()
    {
        object? received = null;
        var clicked = 0;
        var button = new AppButton { Text = "Go", Command = new Command<object>(p => received = p), CommandParameter = 42 };
        button.Clicked += (_, _) => clicked++;

        Ui.Find<Button>(button).Single().SendClicked();

        Assert.Equal(1, clicked);
        Assert.Equal(42, received);
    }
}

public class FormFieldTests
{
    [Fact]
    public void Error_shows_under_the_field_marks_the_input_invalid_and_clears_again()
    {
        AppResources.Ensure(); // FormField's XAML uses {StaticResource} sizes
        var field = new FormField { Title = "Email", Hint = "We never share it" };
        bool Showing(string text) => Ui.Find<Label>(field).Any(l => l.IsVisible && l.Text == text);

        Assert.True(Showing("We never share it"));

        field.Error = "Enter a valid email address.";
        Assert.True(Showing("Enter a valid email address."));
        Assert.False(Showing("We never share it"));          // the error replaces the hint
        Assert.True(Ui.Find<AppEntry>(field).Single().IsInvalid);

        field.Error = null;
        Assert.False(Showing("Enter a valid email address."));
        Assert.True(Showing("We never share it"));
        Assert.False(Ui.Find<AppEntry>(field).Single().IsInvalid);
    }
}

public class ChipGroupTests
{
    private static AppChip Chip(ChipGroup group, string text) => Ui.Find<AppChip>(group).Single(c => c.Text == text);

    [Fact]
    public void Single_selection_moves_with_each_tap()
    {
        var group = new ChipGroup { ItemsSource = ["All", "Paid", "Shipped"], SelectedItem = "All" };

        Ui.Tap(Chip(group, "Paid"));
        Assert.Equal("Paid", group.SelectedItem);
        Assert.True(Chip(group, "Paid").IsSelected);
        Assert.False(Chip(group, "All").IsSelected);

        Ui.Tap(Chip(group, "Shipped"));
        Assert.Equal("Shipped", group.SelectedItem);
        Assert.Single(Ui.Find<AppChip>(group), c => c.IsSelected);
    }

    [Fact]
    public void Multiple_selection_toggles_items_in_and_out()
    {
        var group = new ChipGroup { ItemsSource = ["Music", "Travel", "Food"], SelectionMode = ChipSelectionMode.Multiple };

        Ui.Tap(Chip(group, "Music"));
        Ui.Tap(Chip(group, "Food"));
        Assert.Equal(["Music", "Food"], group.SelectedItems);

        Ui.Tap(Chip(group, "Music"));
        Assert.Equal(["Food"], group.SelectedItems);
    }

    [Fact]
    public void Selection_set_from_the_ViewModel_shows_on_the_chips()
    {
        var group = new ChipGroup { ItemsSource = ["A", "B"] };

        group.SelectedItem = "B";

        Assert.True(Chip(group, "B").IsSelected);
        Assert.False(Chip(group, "A").IsSelected);
    }
}

public class AppCheckBoxTests
{
    [Fact]
    public void Command_runs_for_a_user_toggle_but_not_for_a_value_set_by_binding()
    {
        var runs = new List<bool>();
        var box = new AppCheckBox { Text = "Remember me", Command = new Command<bool>(runs.Add) };

        box.IsChecked = true;                             // like a binding update (memory.md G26)
        Assert.Empty(runs);

        Ui.Find<CheckBox>(box).Single().IsChecked = false; // like the user unticking it
        Assert.Equal([false], runs);
        Assert.False(box.IsChecked);
    }
}

public class SheetTests
{
    [Fact]
    public void BottomSheet_opens_closes_and_reports_closing()
    {
        var closed = 0;
        var sheet = new BottomSheet { Title = "Filters" };
        sheet.Closed += (_, _) => closed++;
        Assert.False(sheet.IsVisible);

        sheet.IsOpen = true;
        Assert.True(sheet.IsVisible);

        sheet.IsOpen = false;
        Assert.False(sheet.IsVisible);
        Assert.Equal(1, closed);
    }

    [Fact]
    public void BottomSheet_closes_on_scrim_tap_unless_disabled()
    {
        var sheet = new BottomSheet { IsOpen = true };
        Ui.Tap(Ui.Find<BoxView>(sheet).First());          // the scrim is the first BoxView
        Assert.False(sheet.IsOpen);

        var modal = new BottomSheet { IsOpen = true, CloseOnScrimTap = false };
        Ui.Tap(Ui.Find<BoxView>(modal).First());
        Assert.True(modal.IsOpen);
    }

    [Fact]
    public async Task ConfirmSheet_returns_true_for_accept_and_false_for_cancel_or_dismiss()
    {
        var sheet = new ConfirmSheet { Title = "Delete order?", AcceptText = "Delete", IsDestructive = true };
        Button NativeButton(string text) => Ui.Find<Button>(sheet).Single(b => b.Text == text);

        var accept = sheet.ShowAsync();
        NativeButton("Delete").SendClicked();
        Assert.True(await accept);

        var cancel = sheet.ShowAsync();
        NativeButton("Cancel").SendClicked();
        Assert.False(await cancel);

        var dismiss = sheet.ShowAsync();
        sheet.IsOpen = false;                               // scrim / back
        Assert.False(await dismiss);
    }

    [Fact]
    public void ConfirmSheet_without_cancel_text_is_a_one_button_alert()
    {
        var sheet = new ConfirmSheet { Title = "Saved", AcceptText = "OK", CancelText = null };

        var buttons = Ui.Find<Button>(sheet);
        Assert.DoesNotContain(buttons, b => b.Text == "Cancel");
        Assert.Contains(buttons, b => b.Text == "OK");
    }

    [Fact]
    public async Task ActionSheet_returns_the_chosen_item_or_null()
    {
        var sheet = new ActionSheet { Title = "Order", Items = [new("Share"), new("Delete", IsDestructive: true)] };

        var choice = sheet.ShowAsync();
        Ui.Tap(Ui.Find<Grid>(sheet).Single(g => g.GestureRecognizers.Count > 0 && Ui.Find<Label>(g).Any(l => l.Text == "Delete")));
        Assert.Equal("Delete", await choice);

        var none = sheet.ShowAsync();
        Ui.Find<Button>(sheet).Single(b => b.Text == "Cancel").SendClicked();
        Assert.Null(await none);
    }
}

public class ThemeSwitchTests
{
    [Fact]
    public void Token_colors_follow_a_theme_swap_and_instance_overrides_stay()
    {
        // The same mechanism ThemeService uses: replace the theme dictionary inside MergedDictionaries.
        var light = new ResourceDictionary { ["InfoSoft"] = Colors.LightBlue, ["Info"] = Colors.Blue };
        var dark = new ResourceDictionary { ["InfoSoft"] = Colors.DarkSlateBlue, ["Info"] = Colors.LightSkyBlue };
        var host = new ContentView();
        host.Resources.MergedDictionaries.Add(light);

        var tokenAlert = new InlineAlert { Tone = Components.Tone.Info, Message = "Token colors" };
        var customAlert = new InlineAlert { Tone = Components.Tone.Info, Message = "Custom", AccentColor = Colors.Orange };
        host.Content = new VerticalStackLayout { Children = { tokenAlert, customAlert } };
        Assert.Equal(Colors.LightBlue, tokenAlert.BackgroundColor);

        host.Resources.MergedDictionaries.Remove(light);
        host.Resources.MergedDictionaries.Add(dark);

        Assert.Equal(Colors.DarkSlateBlue, tokenAlert.BackgroundColor);       // followed the theme
        Assert.Equal(Colors.Orange.WithAlpha(0.12f), customAlert.BackgroundColor); // override untouched
    }
}

// Phase 7 accessibility pass (memory.md 2026-11-29): what TalkBack and large system fonts need from the kit.
public class AccessibilityTests
{
    [Fact]
    public void SwitchRow_names_its_switch_after_the_title()
    {
        var row = new AppTemplate.Components.Molecules.Lists.SwitchRow { Title = "Notifications" };
        var toggle = Ui.Find<Switch>(row).Single();

        Assert.Equal("Notifications", SemanticProperties.GetDescription(toggle)); // not just "Switch, off"
    }

    [Fact]
    public void Long_button_labels_end_in_an_ellipsis_at_large_font_sizes()
    {
        AppResources.Ensure();
        var button = new AppButton { Text = "Primary (tap: loading for 2 s)" };

        Assert.Equal(LineBreakMode.TailTruncation, Ui.Find<Button>(button).Single().LineBreakMode);
    }
}
