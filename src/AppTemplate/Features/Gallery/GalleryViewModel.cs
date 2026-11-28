using AppTemplate.Common;
using AppTemplate.Components.Organisms.Sections;
using AppTemplate.Core.Common;
using AppTemplate.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AppTemplate.Features.Gallery;

/// <summary>
/// Drives the component gallery (this template's Storybook). Shared by the hub and the four section pages.
/// Each property exists only to demonstrate a component's states.
/// RULE: when you build a new component, add it to the matching Gallery*Page.xaml.
/// </summary>
public sealed partial class GalleryViewModel(IToastService toast, IDialogService dialogs, INavigationService navigation,
    Core.Features.Learn.NotificationCenter inbox) : ViewModelBase
{
    // ── Navigation (hub) ────────────────────────────────────────────────
    [RelayCommand]
    private Task OpenAsync(string route) => navigation.GoToAsync(route);

    /// <summary>Tutorial 3: the hub shows the same unread count as the Notifications page (shared singleton state).</summary>
    public Core.Features.Learn.NotificationCenter Inbox { get; } = inbox;

    // ── Static demo data ────────────────────────────────────────────────
    public IReadOnlyList<string> StateOptions { get; } = ["Loading", "Content", "Empty", "Error"];
    public IReadOnlyList<string> PeriodOptions { get; } = ["Day", "Week", "Month"];
    public IReadOnlyList<string> Tabs { get; } = ["Overview", "Activity", "Files"];
    public IReadOnlyList<string> Countries { get; } = ["India", "United States", "Germany", "Japan", "Brazil"];
    public IReadOnlyList<string> DeliveryOptions { get; } = ["Standard (3-5 days)", "Express (1-2 days)", "Pick up in store"];
    public IReadOnlyList<string> Categories { get; } = ["All", "Design", "Code", "Marketing", "Sales"];
    public IReadOnlyList<string> Interests { get; } = ["Music", "Travel", "Food", "Sports", "Tech", "Art"];
    public IReadOnlyList<string> StatusFilters { get; } = ["All", "Pending", "Paid", "Shipped", "Cancelled"];
    public IReadOnlyList<string> Members { get; } = ["Alex Morgan", "Priya Shah", "Jamie Fox", "Sam Lee", "Chen Wu", "Ada King"];
    public IReadOnlyList<ProfileStat> ProfileStats { get; } = [new("128", "Orders"), new("4.9", "Rating"), new("3y", "Member")];
    public IReadOnlyList<OnboardingSlide> Slides { get; } =
    [
        new("Plan your week", "Organise everything in one place and never miss a deadline.", Components.Atoms.Iconography.Icons.Calendar),
        new("Work together", "Invite your team and keep everyone in sync.", Components.Atoms.Iconography.Icons.Users, Tone: Components.Tone.Success),
        new("Nothing here yet?", "Lottie illustrations work too.", AnimationFile: "Lottie/empty.json"),
    ];

    // ── Atoms ───────────────────────────────────────────────────────────
    [ObservableProperty] public partial string Name { get; set; } = string.Empty;
    [ObservableProperty] public partial string Notes { get; set; } = string.Empty;
    [ObservableProperty] public partial bool IsSaving { get; set; }
    [ObservableProperty] public partial bool ChipDesign { get; set; } = true;
    [ObservableProperty] public partial bool ChipCode { get; set; }
    [ObservableProperty] public partial bool RememberMe { get; set; } = true;
    [ObservableProperty] public partial double Progress { get; set; } = 0.6;
    [ObservableProperty] public partial double Rating { get; set; } = 4;
    [ObservableProperty] public partial string OtpCode { get; set; } = string.Empty;
    [ObservableProperty] public partial bool OtpInvalid { get; set; }
    [ObservableProperty] public partial string? Country { get; set; }
    [ObservableProperty] public partial DateTime DueDate { get; set; } = DateTime.Today.AddDays(7);
    [ObservableProperty] public partial TimeSpan StartTime { get; set; } = new(9, 30, 0);
    [ObservableProperty] public partial int Unread { get; set; } = 3;

    // ── Molecules ───────────────────────────────────────────────────────
    [ObservableProperty] public partial string Email { get; set; } = "not-an-email";
    [ObservableProperty] public partial string Password { get; set; } = string.Empty;
    [ObservableProperty] public partial string Bio { get; set; } = string.Empty;
    [ObservableProperty] public partial string Query { get; set; } = string.Empty;
    [ObservableProperty] public partial string? SearchResult { get; set; }
    [ObservableProperty] public partial int PeriodIndex { get; set; } = 1;
    [ObservableProperty] public partial int TabIndex { get; set; }
    [ObservableProperty] public partial int DeliveryIndex { get; set; }
    [ObservableProperty] public partial string? Category { get; set; } = "All";
    [ObservableProperty] public partial IReadOnlyList<string> SelectedInterests { get; set; } = ["Music", "Tech"];
    [ObservableProperty] public partial int Quantity { get; set; } = 2;
    [ObservableProperty] public partial bool PushEnabled { get; set; } = true;
    [ObservableProperty] public partial bool DarkMaps { get; set; }

    public string? EmailError => Core.Validation.Validate.Email(Email);
    partial void OnEmailChanged(string value) => OnPropertyChanged(nameof(EmailError));
    public string InterestsSummary => $"Selected: {string.Join(", ", SelectedInterests)}";
    partial void OnSelectedInterestsChanged(IReadOnlyList<string> value) => OnPropertyChanged(nameof(InterestsSummary));

    // ── Organisms ───────────────────────────────────────────────────────
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(DemoState))]
    public partial int StateIndex { get; set; } = 1;

    public ScreenState DemoState => StateIndex switch
    {
        0 => ScreenState.Loading,
        2 => ScreenState.Empty,
        3 => ScreenState.Error,
        _ => ScreenState.Content,
    };

    [ObservableProperty] public partial bool IsSheetOpen { get; set; }
    [ObservableProperty] public partial string? Status { get; set; } = "All";
    [ObservableProperty] public partial string RegName { get; set; } = string.Empty;
    [ObservableProperty] public partial string RegEmail { get; set; } = string.Empty;
    [ObservableProperty] public partial string RegPassword { get; set; } = string.Empty;
    [ObservableProperty] public partial string RegConfirm { get; set; } = string.Empty;
    [ObservableProperty] public partial bool RegTerms { get; set; }
    [ObservableProperty] public partial string? RegNameError { get; set; }
    [ObservableProperty] public partial string? RegEmailError { get; set; }
    [ObservableProperty] public partial string? RegPasswordError { get; set; }
    [ObservableProperty] public partial string? RegConfirmError { get; set; }
    [ObservableProperty] public partial string? RegTermsError { get; set; }

    // ── Commands ────────────────────────────────────────────────────────
    [RelayCommand]
    private async Task SaveAsync()
    {
        IsSaving = true;
        await Task.Delay(1500);
        IsSaving = false;
        await toast.ShowAsync("Saved");
    }

    [RelayCommand]
    private Task SearchAsync(string? text)
    {
        SearchResult = string.IsNullOrWhiteSpace(text) ? null : $"Searched for \"{text}\" (debounced)";
        return Task.CompletedTask;
    }

    [RelayCommand]
    private Task ToastAsync(string? message) => toast.ShowAsync(message ?? "Hello from IToastService");

    [RelayCommand]
    private async Task ConfirmAsync()
    {
        var ok = await dialogs.ConfirmAsync("Delete item?", "This cannot be undone.", "Delete", "Cancel");
        await toast.ShowAsync(ok ? "Deleted" : "Kept");
    }

    [RelayCommand]
    private void VerifyOtp(string code) => OtpInvalid = code != "123456";

    partial void OnOtpCodeChanged(string value) { if (value.Length < 6) OtpInvalid = false; }

    [RelayCommand]
    private void Retry() => StateIndex = 1;

    [RelayCommand]
    private void ToggleSheet() => IsSheetOpen = !IsSheetOpen;

    [RelayCommand]
    private void BumpUnread() => Unread = Unread >= 120 ? 0 : Unread + 9;

    [RelayCommand]
    private async Task RegisterAsync()
    {
        RegNameError = Core.Validation.Validate.Required(RegName, "Name");
        RegEmailError = Core.Validation.Validate.First(Core.Validation.Validate.Required(RegEmail, "Email"), Core.Validation.Validate.Email(RegEmail));
        RegPasswordError = Core.Validation.Validate.First(Core.Validation.Validate.Required(RegPassword, "Password"), Core.Validation.Validate.MinLength(RegPassword, 8, "Password"));
        RegConfirmError = Core.Validation.Validate.Matches(RegConfirm, RegPassword, "Passwords do not match.");
        RegTermsError = RegTerms ? null : "Please accept the terms.";
        if (Core.Validation.Validate.AllValid(RegNameError, RegEmailError, RegPasswordError, RegConfirmError, RegTermsError))
            await toast.ShowAsync("Account created (demo)");
    }
}
