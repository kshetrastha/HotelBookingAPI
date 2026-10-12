using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FrontDesk.ServiceExtension.Helper;

public static class HtmlFromHelper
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

    public static int GetLowerPageCount(int pageNum, int pageCount)
    => pageNum <= 2 ? 1 : pageNum > pageCount - 2 ? Math.Max(1, pageCount - 4) : pageNum - 2;

    public static int GetUpperPageCount(int pageNum, int pageCount)
        => pageNum <= 2 ? 5 : pageNum > pageCount - 2 ? pageCount : pageNum + 2;

    public static IHtmlContent RenderPager(this IHtmlHelper helper, int pageNum, int pageCount, string ulClass)
    {
        var buildLi = new Func<string, string, string, string, IHtmlContent>(
            (liClass, aClass, page, text) =>
            {
                var li = new TagBuilder("li");
                li.AddCssClass(liClass);
                var a = new TagBuilder("a");
                a.InnerHtml.Append(text);
                a.MergeAttribute("data-page", page);
                a.MergeAttribute("href", "javascript:void(0);");
                a.AddCssClass(aClass);
                li.InnerHtml.AppendHtml(a);
                return li;
            });

        var ul = new TagBuilder("ul");
        ul.AddCssClass(ulClass);

        // First
        ul.InnerHtml.AppendHtml(buildLi("paginate_button page-item first " + (pageNum == 1 ? "disabled" : string.Empty), "page-link", "first", "«"));

        // Prev
        ul.InnerHtml.AppendHtml(buildLi("paginate_button page-item prev " + (pageNum - 1 <= 0 ? "disabled" : string.Empty), "page-link", "prev", "<"));

        // Indexes
        int lower = GetLowerPageCount(pageNum, pageCount);
        int upper = GetUpperPageCount(pageNum, pageCount);
        for (int i = lower; i <= upper && i <= pageCount; i++)
        {
            ul.InnerHtml.AppendHtml(buildLi("paginate_button page-item page-" + i + (pageNum == i ? " active" : string.Empty), "page-link", i.ToString(), i.ToString()));
        }

        // Next
        ul.InnerHtml.AppendHtml(buildLi("paginate_button page-item next " + (pageNum + 1 > pageCount ? "disabled" : string.Empty), "page-link", "next", ">"));

        // Last
        ul.InnerHtml.AppendHtml(buildLi("paginate_button page-item last " + (pageNum == pageCount ? "disabled" : string.Empty), "page-link", "last", "»"));

        return ul;
    }


    public static IHtmlContent DisplayRecordRange(this IHtmlHelper helper, int currentPage, int pageSize, int totalRecords)
    {
        int startRecord = (currentPage - 1) * pageSize + 1;
        int endRecord = Math.Min(currentPage * pageSize, totalRecords);
        string displayText = $"Showing {startRecord} to {endRecord} of {totalRecords} records";

        var p = new TagBuilder("div");
        p.AddCssClass("pager-info");
        p.InnerHtml.Append(displayText);
        return p;
    }
}