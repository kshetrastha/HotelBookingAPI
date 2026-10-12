using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace Application.Helpers
{
    public static class EnumHelper
    {
        public static string GetDescription<T>(this T e) where T : IConvertible
        {
            return
                e.GetType()
                    .GetMember(e.ToString())
                    .FirstOrDefault()
                    ?.GetCustomAttribute<DescriptionAttribute>()
                    ?.Description ?? e.ToString();
        }

        public static string GetDisplayName(this System.Enum enumValue)
        {
            var memberInfo = enumValue.GetType().GetMember(enumValue.ToString());
            if (memberInfo != null && memberInfo.Length > 0)
            {
                var attributes = memberInfo[0].GetCustomAttributes(typeof(DisplayAttribute), false);
                if (attributes != null && attributes.Length > 0)
                {
                    return ((DisplayAttribute)attributes[0]).Name;
                }
            }
            return enumValue.ToString(); // Fallback to default name if no Display attribute is found
        }

        public static string GetDisplayPrompt(this System.Enum enumValue)
        {
            var memberInfo = enumValue.GetType().GetMember(enumValue.ToString());
            if (memberInfo != null && memberInfo.Length > 0)
            {
                var attributes = memberInfo[0].GetCustomAttributes(typeof(DisplayAttribute), false);
                if (attributes != null && attributes.Length > 0)
                {
                    return ((DisplayAttribute)attributes[0]).Prompt;
                }
            }
            return enumValue.ToString(); // Fallback to default name if no Display attribute is found
        }

        public static SelectListItem ToSelectListItem(this System.Enum enumValue)
        {
            return new SelectListItem
            {
                Value = Convert.ToInt32(enumValue).ToString(),
                Text = enumValue.GetDescription()
            };
        }

        public static List<SelectListItem> ToSelectList<T>() where T : System.Enum
        {
            return System.Enum.GetValues(typeof(T))
                .Cast<T>()
                .Select(e => new SelectListItem
                {
                    Value = Convert.ToInt32(e).ToString(),
                    Text = e.GetDescription()
                })
                .ToList();
        }

    }
}
