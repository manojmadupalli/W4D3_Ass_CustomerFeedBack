using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Linq.Expressions;

namespace CustomerFeedbackPortal.Helpers
{
    public static class HtmlHelpers
    {
        public static IHtmlContent StyledInputFor<TModel, TValue>(
            this IHtmlHelper<TModel> htmlHelper,
            Expression<Func<TModel, TValue>> expression, string placeholder, string cssClass)
        {
            return htmlHelper.TextBoxFor(expression, new { placeholder = placeholder, @class = cssClass });
        }
    }
}
