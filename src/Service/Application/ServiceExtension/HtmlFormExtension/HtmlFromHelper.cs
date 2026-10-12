using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Application.ServiceExtension.HtmlFormExtension
{
    public static  class HtmlFromHelper
    {
        public static IHtmlContent EnumDropDownList<TEnum>(this IHtmlHelper htmlHelper, string name, TEnum selectedValue, string optionLabel = null, object htmlAttributes = null)
        {
            var enumType = typeof(TEnum);
            var values = System.Enum.GetValues(enumType)
                             .Cast<TEnum>()
                             .Select(e => new SelectListItem
                             {
                                 Value = Convert.ChangeType(e, System.Enum.GetUnderlyingType(enumType)).ToString(),
                                 Text = e.ToString(),
                                 Selected = (e.Equals(selectedValue))
                             });

            var attributes = Microsoft.AspNetCore.Mvc.ViewFeatures.HtmlHelper.AnonymousObjectToHtmlAttributes(htmlAttributes);
            var tagBuilder = new TagBuilder("select");
            tagBuilder.MergeAttributes(attributes);
            tagBuilder.MergeAttribute("name", name, true);

            if (optionLabel != null)
            {
                var optionTag = new TagBuilder("option");
                optionTag.MergeAttribute("value", string.Empty);
                optionTag.InnerHtml.AppendHtml(optionLabel);
                tagBuilder.InnerHtml.AppendHtml(optionTag);
            }

            foreach (var value in values)
            {
                var optionTag = new TagBuilder("option");
                optionTag.MergeAttribute("value", value.Value);
                optionTag.InnerHtml.AppendHtml(value.Text);
                if (value.Selected)
                    optionTag.MergeAttribute("selected", "selected");
                tagBuilder.InnerHtml.AppendHtml(optionTag);
            }

            return tagBuilder;
        }

    }
}
