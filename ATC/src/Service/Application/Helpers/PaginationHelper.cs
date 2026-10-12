using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Application.Helpers
{
    public static class PaginationHelper
    {
        public static int GetLowerPageCount(int pageNum, int pageCount)
            => pageNum <= 2 ? 1 : pageNum > pageCount - 2 ? Math.Max(1, pageCount - 4) : pageNum - 2;

        public static int GetUpperPageCount(int pageNum, int pageCount)
            => pageNum <= 2 ? 5 : pageNum > pageCount - 2 ? pageCount : pageNum + 2;

        public static IHtmlContent RenderPageSize(this IHtmlHelper htmlHelper, string name, int selectedValue)
        {
            var selectTag = new TagBuilder("select");
            selectTag.MergeAttribute("name", name);
            selectTag.Attributes.Add("class", "form-control");
            var divTag = new TagBuilder("div");
            divTag.MergeAttribute("class", "select-custom");


            foreach (var item in htmlHelper.PageSizes(selectedValue))
            {
                var optionTag = new TagBuilder("option");
                optionTag.MergeAttribute("value", item.Value);
                optionTag.InnerHtml.SetHtmlContent(item.Text);
                if (int.Parse(item.Value) == selectedValue)
                {
                    optionTag.MergeAttribute("selected", "Selected");
                }
                selectTag.InnerHtml.AppendHtml(optionTag);
            }
            divTag.InnerHtml.AppendHtml(selectTag);
            return divTag;
        }
        public static IEnumerable<SelectListItem> PageSizes(this IHtmlHelper helper, int? val)
        {
            var list = new List<SelectListItem>
            {
                new SelectListItem{ Text="10", Value="10",Selected=val==10 },
                new SelectListItem{ Text="15", Value="15", Selected=val==15 },
                new SelectListItem{ Text="30", Value="30",Selected=val==30 },
                new SelectListItem{ Text="50", Value="50",Selected=val==50 },
                new SelectListItem{ Text="View All", Value =int.MaxValue.ToString(),Selected=val == int.MaxValue }
            };
            return list;
        }

        public static IHtmlContent RenderPageSizeForCard(this IHtmlHelper htmlHelper, string name, int selectedValue)
        {
            var selectTag = new TagBuilder("select");
            selectTag.MergeAttribute("name", name);
            selectTag.Attributes.Add("class", "");

            foreach (var item in htmlHelper.PageSizeForCard(selectedValue))
            {
                var optionTag = new TagBuilder("option");
                optionTag.MergeAttribute("value", item.Value);
                optionTag.InnerHtml.SetHtmlContent(item.Text);
                if (int.Parse(item.Value) == selectedValue)
                {
                    optionTag.MergeAttribute("selected", "Selected");
                }
                selectTag.InnerHtml.AppendHtml(optionTag);
            }
            return selectTag;
        }
       
        public static IEnumerable<SelectListItem> PageSizeForCard(this IHtmlHelper helper, int? val)
        {
            var list = new List<SelectListItem>
            {
                new SelectListItem{ Text="12", Value="12",Selected=val==12 },
                new SelectListItem{ Text="24", Value="24", Selected=val==24 },
                new SelectListItem{ Text="48", Value="48",Selected=val==48 },
                new SelectListItem{ Text="72", Value="72",Selected=val==72 },
                new SelectListItem{ Text="View All", Value =int.MaxValue.ToString(),Selected=val == int.MaxValue }
            };
            return list;
        }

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
            ul.InnerHtml.AppendHtml(buildLi("page-item first " + (pageNum == 1 ? "disabled" : string.Empty), "page-link", "first", "«"));

            // Prev
            ul.InnerHtml.AppendHtml(buildLi("page-item prev " + (pageNum - 1 <= 0 ? "disabled" : string.Empty), "page-link", "prev", "<"));

            // Indexes
            int lower = GetLowerPageCount(pageNum, pageCount);
            int upper = GetUpperPageCount(pageNum, pageCount);
            for (int i = lower; i <= upper && i <= pageCount; i++)
            {
                ul.InnerHtml.AppendHtml(buildLi("page-item page-" + i + (pageNum == i ? " active" : string.Empty), "page-link", i.ToString(), i.ToString()));
            }

            // Next
            ul.InnerHtml.AppendHtml(buildLi("page-item next " + (pageNum + 1 > pageCount ? "disabled" : string.Empty), "page-link", "next", ">"));

            // Last
            ul.InnerHtml.AppendHtml(buildLi("page-item last " + (pageNum == pageCount ? "disabled" : string.Empty), "page-link", "last", "»"));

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
}
