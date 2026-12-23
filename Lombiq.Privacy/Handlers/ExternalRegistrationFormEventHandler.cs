using Lombiq.Privacy.Helpers;
using Lombiq.Privacy.Services;
using Lombiq.Privacy.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Localization;
using OrchardCore.Users;
using OrchardCore.Users.Events;
using System;
using System.Threading.Tasks;

namespace Lombiq.Privacy.Handlers;

public class ExternalRegistrationFormEventHandler : RegistrationFormEventsBase
{
    private const string RegistrationCheckbox = nameof(PrivacyRegistrationConsentCheckboxViewModel.RegistrationCheckbox);

    private readonly IHttpContextAccessor _hca;
    private readonly IStringLocalizer T;
    private readonly IPrivacyConsentService _consentService;

    public ExternalRegistrationFormEventHandler(
        IHttpContextAccessor hca,
        IStringLocalizer<ExternalRegistrationFormEventHandler> stringLocalizer,
        IPrivacyConsentService consentService)
    {
        _hca = hca;
        T = stringLocalizer;
        _consentService = consentService;
    }

    public override Task RegisteredAsync(IUser user) => _consentService.StoreUserConsentAsync(user);

    public override Task RegistrationValidationAsync(Action<string, string> reportError)
    {
        if (FormHelpers.IsAnyChecked(_hca.HttpContext, RegistrationCheckbox) == false)
        {
            reportError(RegistrationCheckbox, T["You have to accept the privacy policy."]);
        }

        return Task.CompletedTask;
    }
}
