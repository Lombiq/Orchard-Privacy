using Lombiq.Privacy.Services;
using Lombiq.Privacy.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Localization;
using OrchardCore.Users;
using OrchardCore.Users.Events;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Lombiq.Privacy.Handlers;

public class RegistrationFormEventHandler : RegistrationFormEventsBase
{
    private const string RegistrationCheckbox = nameof(PrivacyRegistrationConsentCheckboxViewModel.RegistrationCheckbox);

    private readonly IHttpContextAccessor _hca;
    private readonly IStringLocalizer T;
    private readonly IPrivacyConsentService _consentService;

    public RegistrationFormEventHandler(
        IHttpContextAccessor hca,
        IStringLocalizer<RegistrationFormEventHandler> stringLocalizer,
        IPrivacyConsentService consentService)
    {
        _hca = hca;
        T = stringLocalizer;
        _consentService = consentService;
    }

    public override Task RegisteredAsync(IUser user) => _consentService.StoreUserConsentAsync(user);

    public override Task RegistrationValidationAsync(Action<string, string> reportError)
    {
        var registrationCheckboxUnchecked = _hca
            .HttpContext?
            .Request
            .Form["RegisterUserForm." + RegistrationCheckbox]
            .Any(value => !bool.TryParse(value, out var isChecked) || !isChecked);

        if (registrationCheckboxUnchecked == true)
        {
            reportError(RegistrationCheckbox, T["You have to accept the privacy policy."]);
        }

        return Task.CompletedTask;
    }
}
