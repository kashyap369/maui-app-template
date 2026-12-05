using AppTemplate.Common;
using AppTemplate.Components;
using AppTemplate.Components.Molecules.Cards;
using AppTemplate.Components.Molecules.Data;
using AppTemplate.Components.Organisms.Overlays;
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
    // SideNav demo (Organisms page)
    public IReadOnlyList<Components.Organisms.Navigation.SideNavItem> SideNavItems { get; } =
    [
        new("dashboard", "Dashboard", Components.Atoms.Iconography.Icons.LayoutDashboard),
        new("team", "Team", Components.Atoms.Iconography.Icons.Users),
        new("lead", "Add lead", Components.Atoms.Iconography.Icons.UserPlus),
    ];

    public IReadOnlyList<Components.Organisms.Navigation.SideNavItem> SideNavFooter { get; } =
    [
        new("switch", "Switch to Accountant", Components.Atoms.Iconography.Icons.ArrowLeftRight),
        new("sign-out", "Sign out", Components.Atoms.Iconography.Icons.LogOut),
    ];

    [ObservableProperty]
    public partial string SelectedNavKey { get; set; } = "dashboard";

    [RelayCommand]
    private void SelectNav(string key)
    {
        if (SideNavItems.Any(i => i.Key == key)) SelectedNavKey = key;
    }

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

    // ── Phase 5 molecules ───────────────────────────────────────────────
    public IReadOnlyList<TimelineStep> OrderSteps { get; } =
    [
        new("Order placed", "Paid with UPI", "09:12", TimelineState.Done, Components.Atoms.Iconography.Icons.ShoppingBag),
        new("Packed", "Warehouse Pune", "11:40", TimelineState.Done, Components.Atoms.Iconography.Icons.Package),
        new("Out for delivery", "Courier: Ravi", "14:05", TimelineState.Current, Components.Atoms.Iconography.Icons.Truck),
        new("Delivered", null, null, TimelineState.Pending, Components.Atoms.Iconography.Icons.House),
    ];
    public IReadOnlyList<TimelineStep> ActivitySteps { get; } =
    [
        new("Priya commented", "\"Looks good to me\"", "2m"),
        new("Alex changed the status to Review", null, "1h"),
        new("Task created", null, "Yesterday"),
    ];
    public IReadOnlyList<DateTime> MarkedDays { get; } = [DateTime.Today, DateTime.Today.AddDays(2), DateTime.Today.AddDays(5)];
    [ObservableProperty] public partial DateTime CalendarDay { get; set; } = DateTime.Today;
    public string CalendarSummary => $"Selected: {CalendarDay:D}";
    partial void OnCalendarDayChanged(DateTime value) => OnPropertyChanged(nameof(CalendarSummary));
    [ObservableProperty] public partial bool BannerHidden { get; set; }
    [ObservableProperty] public partial string Draft { get; set; } = string.Empty;
    [ObservableProperty] public partial string? LastSent { get; set; } = "Type below and tap send: your text shows up here.";

    [RelayCommand]
    private void ShowBanner() => BannerHidden = false;

    // ── Phase 5: charts ─────────────────────────────────────────────────
    public IReadOnlyList<ChartPoint> RevenuePoints { get; } =
        [new("Mon", 1200), new("Tue", 1850), new("Wed", 1400), new("Thu", 2300), new("Fri", 2100), new("Sat", 2900), new("Sun", 2480)];
    public IReadOnlyList<ChartPoint> OrderPoints { get; } =
        [new("Jan", 42), new("Feb", 58), new("Mar", 51), new("Apr", 73), new("May", 66), new("Jun", 88)];
    public IReadOnlyList<ChartPoint> TrafficPoints { get; } =
        [new("Search", 2140), new("Direct", 1180), new("Social", 640), new("Email", 290)];
    public IReadOnlyList<ChartPoint> GoalPoints { get; } =
        [new("Q1", 30), new("Q2", 45, Microsoft.Maui.Graphics.Color.FromArgb("#F97316")), new("Q3", 38), new("Q4", 52)];

    // ── Phase 5: overlays (through the services, like a real ViewModel) ──
    [RelayCommand]
    private Task AlertAsync() => dialogs.AlertAsync("Saved", "Your changes are saved. This is IDialogService.AlertAsync.");

    [RelayCommand]
    private async Task ActionsAsync()
    {
        var choice = await dialogs.ActionSheetAsync("Order #1042", "Cancel", "Share", "Duplicate", "Archive");
        await toast.ShowAsync(choice is null ? "Cancelled" : $"Picked: {choice}");
    }

    [ObservableProperty] public partial bool IsActionsOpen { get; set; }
    public IReadOnlyList<ActionSheetItem> OrderActions { get; } =
    [
        new("Share", Components.Atoms.Iconography.Icons.Share2),
        new("Edit", Components.Atoms.Iconography.Icons.Pencil),
        new("Delete", Components.Atoms.Iconography.Icons.Trash2, IsDestructive: true),
    ];

    [RelayCommand]
    private void OpenActions() => IsActionsOpen = true;

    [RelayCommand]
    private Task ToastToneAsync(string tone) => tone switch
    {
        "Success" => toast.ShowAsync("Profile updated", Tone.Success),
        "Danger" => toast.ShowAsync("Order deleted", Tone.Danger, "Undo", () => _ = toast.ShowAsync("Restored", Tone.Success)),
        "Warning" => toast.ShowAsync("You're offline. Changes will sync later.", Tone.Warning),
        _ => toast.ShowAsync("Copied to clipboard"),
    };

    // ── Phase 5: carousel ───────────────────────────────────────────────
    public IReadOnlyList<Components.Organisms.Sections.CarouselSlide> Promos { get; } =
    [
        new(ImageSource.FromFile("sample_slide_1.png"), "Summer sale", "Up to 40% off home and kitchen"),
        new(ImageSource.FromFile("sample_slide_2.png"), "New arrivals", "Fresh picks every week"),
        new(ImageSource.FromFile("sample_slide_3.png"), "Free delivery", "On orders over ₹999"),
    ];
    public IReadOnlyList<string> Photos { get; } = ["sample_slide_2.png", "sample_slide_3.png", "sample_slide_1.png"];
    [ObservableProperty] public partial int PromoIndex { get; set; }

    // ── Phase 5: search results with paging ─────────────────────────────
    private static readonly string[] AllOrders = Enumerable.Range(1001, 60)
        .Select(n => $"Order #{n} · {(n % 4) switch { 0 => "Pending", 1 => "Paid", 2 => "Shipped", _ => "Cancelled" }}").ToArray();
    public System.Collections.ObjectModel.ObservableCollection<string> Results { get; } = new(AllOrders.Take(15));
    [ObservableProperty] public partial string ResultsQuery { get; set; } = string.Empty;
    [ObservableProperty] public partial string? ResultsFilter { get; set; } = "All";
    [ObservableProperty] public partial ScreenState ResultsState { get; set; } = ScreenState.Content;
    [ObservableProperty] public partial bool IsLoadingMore { get; set; }

    private IEnumerable<string> Matching => AllOrders.Where(o =>
        (string.IsNullOrWhiteSpace(ResultsQuery) || o.Contains(ResultsQuery, StringComparison.OrdinalIgnoreCase)) &&
        (ResultsFilter is null or "All" || o.EndsWith(ResultsFilter, StringComparison.Ordinal)));

    [RelayCommand]
    private void SearchResults()
    {
        Results.Clear();
        foreach (var o in Matching.Take(15)) Results.Add(o);
        ResultsState = Results.Count == 0 ? ScreenState.Empty : ScreenState.Content;
    }

    [RelayCommand]
    private async Task LoadMoreAsync()
    {
        var next = Matching.Skip(Results.Count).Take(15).ToList();
        if (next.Count == 0) return;
        IsLoadingMore = true;
        await Task.Delay(700);   // pretend network
        foreach (var o in next) Results.Add(o);
        IsLoadingMore = false;
    }

    partial void OnResultsFilterChanged(string? value) => SearchResults();

    // ── Phase 5: split layout ───────────────────────────────────────────
    public IReadOnlyList<string> Contacts { get; } = ["Alex Morgan", "Priya Shah", "Jamie Fox"];
    [ObservableProperty] public partial string? SelectedContact { get; set; }
    [ObservableProperty] public partial bool IsContactOpen { get; set; }
    [ObservableProperty] public partial bool IsWide { get; set; }

    [RelayCommand]
    private void OpenContact(string name) { SelectedContact = name; IsContactOpen = true; }

    [RelayCommand]
    private void CloseContact() => IsContactOpen = false;

    [RelayCommand]
    private void SendMessage(string text) => LastSent = text;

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
        var ok = await dialogs.ConfirmAsync("Delete item?", "This cannot be undone.", "Delete", "Cancel", destructive: true);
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
