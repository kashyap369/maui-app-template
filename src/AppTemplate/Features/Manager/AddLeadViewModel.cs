using AppTemplate.Common;
using AppTemplate.Core.Resources;
using AppTemplate.Core.Validation;
using AppTemplate.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AppTemplate.Features.Manager;

/// <summary>Demo form behind a permission. A real one sends the lead through a facade (docs/guide.md §7).</summary>
public sealed partial class AddLeadViewModel(IToastService toast) : ViewModelBase
{
    [ObservableProperty]
    public partial string Company { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Contact { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string? CompanyError { get; set; }

    [ObservableProperty]
    public partial string? ContactError { get; set; }

    partial void OnCompanyChanged(string value) => CompanyError = null;
    partial void OnContactChanged(string value) => ContactError = null;

    [RelayCommand]
    private async Task SaveAsync()
    {
        CompanyError = Validate.Required(Company, Strings.AddLead_Company);
        ContactError = Validate.First(Validate.Required(Contact, Strings.AddLead_Contact), Validate.Email(Contact));
        if (!Validate.AllValid(CompanyError, ContactError)) return;

        Company = Contact = string.Empty;
        CompanyError = ContactError = null;
        await toast.ShowAsync(Strings.AddLead_Saved);
    }
}
