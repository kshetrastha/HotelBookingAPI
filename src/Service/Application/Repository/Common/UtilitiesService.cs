using Application.Interface.Common;
using Application.Models.Common;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Application.Repository.Common
{
    public class UtilitiesService : IUtilitiesService
    {

        public List<SelectListItem> AmountTypeList = new List<SelectListItem>()
        {
                new SelectListItem() { Text = "%", Value = "1" },
                new SelectListItem() { Text = "$", Value = "2"}
        };

        public List<SelectListItem> CutOffDurationType = new List<SelectListItem>()
        {
                new SelectListItem() { Text = "Day", Value = "1" },
                new SelectListItem() { Text = "Hour", Value = "2"}
        };

        public List<SelectListItem> AllotmentList = new List<SelectListItem>()
        {
            new SelectListItem() { Text = "Normal", Value = "1" },
                new SelectListItem() { Text = "Committed", Value = "2"}
        };

        public List<SelectListItem> MonthList = new List<SelectListItem>()
        {
                new SelectListItem() { Text = "JAN", Value = "1"},
                new SelectListItem() { Text = "FEB", Value = "2"},
                new SelectListItem() { Text = "MAR", Value = "3"},
                new SelectListItem() { Text = "APR", Value = "4"},
                new SelectListItem() { Text = "MAY", Value = "5"},
                new SelectListItem() { Text = "JUN", Value = "6"},
                new SelectListItem() { Text = "JUL", Value = "7"},
                new SelectListItem() { Text = "AUG", Value = "8"},
                new SelectListItem() { Text = "SEP", Value = "9"},
                new SelectListItem() { Text = "OCT", Value = "10"},
                new SelectListItem() { Text = "NOV", Value = "11"},
                new SelectListItem() { Text = "DEC", Value = "12"},
        };

        public List<DocumentDetailModel> DocList = new List<DocumentDetailModel>()
        {
                new DocumentDetailModel() { Id = 1,Name = "Passport", IsBackRequired = true},
                new DocumentDetailModel() { Id =2, Name = "Driver's license", IsBackRequired = false},
                new DocumentDetailModel() { Id =3, Name= "National ID card", IsBackRequired = false},
        };

        public List<SelectListItem> MarkupDropdown(bool selected = true)
        {
            return new List<SelectListItem>()
            {
                new SelectListItem() { Text = "%", Value = "True" },
                new SelectListItem() { Text = "$", Value = "False", Selected = !selected}
            };
        }

        public List<SelectListItem> AmountTypeDropdown()
        {
            return AmountTypeList;
        }

        public string AmountTypeValue(int value)
        {
            return AmountTypeList.FirstOrDefault(x => x.Value == value.ToString()).Text;
        }

        public string FormatAmountWithValue(int value, decimal Amount)
        {
            var type = AmountTypeValue(value);
            return type == "$" ? $"MYR {Amount}" : $"{Amount}%";
        }

        public List<SelectListItem> AllotmentType()
        {
            return AllotmentList;
        }

        public List<SelectListItem> CutOffDurationTypes()
        {
            return CutOffDurationType;
        }

        public List<SelectListItem> BooleanDropdown(bool selected = true)
        {
            return new List<SelectListItem>()
            {
                new SelectListItem() { Text = "Yes", Value = "True" },
                new SelectListItem() { Text = "No", Value = "False", Selected = !selected}
            };
        }

        public List<SelectListItem> HotelStarDropdown(int star)
        {
            return new List<SelectListItem>()
            {
                new SelectListItem() { Text = "1", Value = "1", Selected = star == 1 },
                new SelectListItem() { Text = "2", Value = "2", Selected = star == 2 },
                new SelectListItem() { Text = "3", Value = "3", Selected = star == 3 },
                new SelectListItem() { Text = "4", Value = "4", Selected = star == 4 },
                new SelectListItem() { Text = "5", Value = "5", Selected = star == 5 },
            };
        }

        public List<SelectListItem> MonthDropdown()
        {
            return MonthList;
        }

        public List<DocumentDetailModel> DocumentList()
        {
            return DocList;
        }

        public bool CheckBackRequiredDocument(int Id)
        {
            return DocList.Where(x => x.Id == Id).FirstOrDefault().IsBackRequired;
        }

    }
}
