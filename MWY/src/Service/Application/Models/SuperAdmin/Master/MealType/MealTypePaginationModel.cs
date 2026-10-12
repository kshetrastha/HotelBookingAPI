using Application.Models.Common;
using Application.Models.SuperAdmin.Master.Common;

namespace Application.Models.SuperAdmin.Master.MealType
{
    public class MealTypePaginationModel
    {
        public MealTypePaginationModel() => PaginationSetting = new PaginationModel();

        public PaginationModel PaginationSetting { get; set; }
        public string? Keyword { get; set; }
        public int ActiveStatus { get; set; }

        public List<MealTypeDto> MealList { get; set; } 

    }
    public class MealTypeDto : MasterDetailDto
    {

    }
}
