using System.ComponentModel.DataAnnotations;
using System.Reflection;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Portfolio.Helpers;

public static class EnumExtensions
{
    /// <summary>
    /// The value's [Display(Name = "…")] text, falling back to the member name.
    /// Lets views render "Full-time" instead of "FullTime".
    /// </summary>
    public static string GetDisplayName(this Enum value)
    {
        var member = value.GetType().GetMember(value.ToString()).FirstOrDefault();
        var display = member?.GetCustomAttribute<DisplayAttribute>();

        return display?.GetName() ?? SplitPascalCase(value.ToString());
    }

    /// <summary>Options for a &lt;select&gt;, with the supplied value pre-selected.</summary>
    public static IEnumerable<SelectListItem> ToSelectList<TEnum>(TEnum? selected = null)
        where TEnum : struct, Enum =>
        Enum.GetValues<TEnum>().Select(value => new SelectListItem
        {
            Value = Convert.ToInt32(value).ToString(),
            Text = ((Enum)(object)value).GetDisplayName(),
            Selected = selected.HasValue && selected.Value.Equals(value)
        });

    /// <summary>"InProgress" → "In progress", for enum members with no Display attribute.</summary>
    private static string SplitPascalCase(string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return value;
        }

        var builder = new System.Text.StringBuilder(value.Length + 4);
        builder.Append(value[0]);

        for (var i = 1; i < value.Length; i++)
        {
            if (char.IsUpper(value[i]))
            {
                builder.Append(' ').Append(char.ToLowerInvariant(value[i]));
            }
            else
            {
                builder.Append(value[i]);
            }
        }

        return builder.ToString();
    }
}
