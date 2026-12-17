using Lombiq.HelpfulLibraries.Common.Utilities;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Linq;

namespace Lombiq.Privacy.Helpers;

public static class FormHelpers
{
    public static bool IsUnchecked(IEnumerable<string> checkboxValues) =>
        checkboxValues.Any(value => !ConversionHelpers.IsTrue(value));

    public static bool IsUnchecked(HttpContext? httpContext, string formName) =>
        httpContext != null && IsUnchecked(httpContext.Request.Form[formName]);
}
