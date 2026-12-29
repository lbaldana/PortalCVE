using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

public static class HtmlHelperExtensions
{
    public static string GetDescriptionFor<TModel>(this IHtmlHelper<TModel> htmlHelper, string propertyName)
    {
        var prop = typeof(TModel).GetProperty(propertyName);
        if (prop == null) return null;

        var displayAttr = prop.GetCustomAttributes(typeof(DisplayAttribute), false)
                              .Cast<DisplayAttribute>()
                              .FirstOrDefault();

        return displayAttr?.GetDescription() ?? "";
    }
}
