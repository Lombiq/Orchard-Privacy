using Lombiq.Privacy.Helpers;
using Lombiq.Privacy.Models;
using Lombiq.Privacy.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Localization;
using OrchardCore.DisplayManagement.ModelBinding;
using OrchardCore.Workflows.Abstractions.Models;
using OrchardCore.Workflows.Activities;
using OrchardCore.Workflows.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Lombiq.Privacy.Activities;

public class ValidatePrivacyConsentCheckboxTask : TaskActivity
{
    private const string Valid = nameof(Valid);
    private const string Invalid = nameof(Invalid);
    private const string Done = nameof(Done);

    private readonly IUpdateModelAccessor _updateModelAccessor;
    private readonly IStringLocalizer T;
    private readonly IHttpContextAccessor _hca;
    private readonly IPrivacyConsentService _consentService;

    public ValidatePrivacyConsentCheckboxTask(
        IUpdateModelAccessor updateModelAccessor,
        IStringLocalizer<ValidatePrivacyConsentCheckboxTask> stringLocalizer,
        IHttpContextAccessor hca,
        IPrivacyConsentService consentService)
    {
        _updateModelAccessor = updateModelAccessor;
        _hca = hca;
        _consentService = consentService;
        T = stringLocalizer;
    }

    public override string Name => nameof(ValidatePrivacyConsentCheckboxTask);

    public override LocalizedString DisplayText => T["Validate Consent Checkbox Task"];

    public override LocalizedString Category => T["Validation"];

    public override bool HasEditor => false;

    public override IEnumerable<Outcome> GetPossibleOutcomes(
        WorkflowExecutionContext workflowContext,
        ActivityContext activityContext) =>
        Outcomes(T["Done"], T["Valid"], T["Invalid"]);

    public override async Task<ActivityExecutionResult> ExecuteAsync(
        WorkflowExecutionContext workflowContext,
        ActivityContext activityContext)
    {
        // If the user has already accepted the privacy statement, it doesn't need to validate that form again.
        if (_hca.HttpContext == null || await _consentService.IsUserAcceptedConsentAsync(_hca.HttpContext))
            return Outcomes(Done, Valid);

        const string consentCheckboxName = $"{nameof(PrivacyConsentCheckboxPart)}.{nameof(PrivacyConsentCheckboxPart.ConsentCheckbox)}";
        var isChecked = FormHelpers.IsAnyChecked(_hca.HttpContext, consentCheckboxName) == true;
        var outcome = isChecked ? Valid : Invalid;

        if (!isChecked)
        {
            var updater = _updateModelAccessor.ModelUpdater;

            updater?.ModelState.TryAddModelError(consentCheckboxName, T["You have to accept the privacy policy."]);
        }

        return Outcomes(Done, outcome);
    }
}
