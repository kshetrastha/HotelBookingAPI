using Application.Models.Common;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Application.Interface.Common
{
    public interface IUtilitiesService : ITransientService
    {
        List<SelectListItem> MarkupDropdown(bool selected = true);
        List<SelectListItem> AmountTypeDropdown();
        string AmountTypeValue(int value);
        string FormatAmountWithValue(int value, decimal Amount);
        List<SelectListItem> AllotmentType();
        List<SelectListItem> CutOffDurationTypes();
        List<SelectListItem> BooleanDropdown(bool selected = true);
        List<SelectListItem> HotelStarDropdown(int star);
        List<SelectListItem> MonthDropdown();
        List<DocumentDetailModel> DocumentList();
        bool CheckBackRequiredDocument(int Id);
    }
}
