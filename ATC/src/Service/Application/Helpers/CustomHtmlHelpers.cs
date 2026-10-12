using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using System.Linq.Expressions;

namespace Application.Helpers
{
    public static class CustomHtmlHelpers
    {
        /// <summary>
        /// returns null value if the value is 0
        /// </summary>
        /// <typeparam name="TModel"></typeparam>
        /// <typeparam name="TValue"></typeparam>
        /// <param name="htmlHelper"></param>
        /// <param name="expression"></param>
        /// <returns></returns>
        public static IHtmlContent CustomInputFor<TModel, TValue>(this IHtmlHelper<TModel> htmlHelper, Expression<Func<TModel, TValue>> expression)
        {
            var value = expression.Compile()(htmlHelper.ViewData.Model);
            string stringValue = ConvertToString(value);
            return htmlHelper.TextBoxFor(expression, new { @value = stringValue });
        }

        private static string ConvertToString<TValue>(TValue value)
        {
            if (value == null)
                return string.Empty;

            Type type = Nullable.GetUnderlyingType(typeof(TValue)) ?? typeof(TValue);

            if (type == typeof(decimal) || type == typeof(float) || type == typeof(double))
            {
                var numericValue = Convert.ToDouble(value);
                return Math.Abs(numericValue) < double.Epsilon ? string.Empty : numericValue.ToString();
            }
            else if (type == typeof(int))
            {
                var intValue = Convert.ToInt32(value);
                return intValue == 0 ? string.Empty : intValue.ToString();
            }
            else
            {
                return value.ToString();
            }
        }

        public static IEnumerable<SelectListItem> GetEnumSelectListWithDescription<TEnum>(this IHtmlHelper htmlHelper) where TEnum : struct, IConvertible
        {
            var enumType = typeof(TEnum);

            if (!enumType.IsEnum)
            {
                throw new ArgumentException("TEnum must be an enumerated type");
            }

            var enumValues = System.Enum.GetValues(enumType).Cast<System.Enum>();

            var items = enumValues.Select(e => new SelectListItem
            {
                Text = e.GetDescription(),
                Value = ((int)(object)e).ToString()
            }).ToList();

            return items;
        }

    }
}
