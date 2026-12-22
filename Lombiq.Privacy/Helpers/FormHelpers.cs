using Lombiq.HelpfulLibraries.Common.Utilities;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Linq;

namespace Lombiq.Privacy.Helpers;

public static class FormHelpers
{
    /// <summary>
    /// Returns a value indicating if any of the provided values parse as <see langword="true"/>. If there were no
    /// values, <see langword="null"/> is returned.
    /// </summary>
    public static bool? IsAnyChecked(IEnumerable<string>? checkboxValues)
    {
        var values = checkboxValues?.AsList();
        return values is null || values.Count == 0
            ? null
            : values.Any(ConversionHelpers.IsTrue);
    }

    /// <summary>
    /// Returns a value indicating if any of the values in the form identified by <paramref name="formName"/> parse as
    /// <see langword="true"/>. If there were no values, <see langword="null"/> is returned.
    /// </summary>
    public static bool? IsAnyChecked(HttpContext? httpContext, string formName) =>
        httpContext is null ? null : IsAnyChecked(httpContext.Request.Form[formName]);
}
