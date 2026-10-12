using Application.Models.Common;
using Application.Models.SuperAdmin.Master.Common;

namespace Application.Models.SuperAdmin.Master.RoomAttribute
{
    public class RoomAttributePaginationModel
    {
        public RoomAttributePaginationModel() => PaginationSetting = new PaginationModel();

        public PaginationModel PaginationSetting { get; set; }
        public string? Keyword { get; set; }
        public int ActiveStatus { get; set; }
        public List<RoomAttributeDto> AttributeList { get; set; }
        
    }

    public class RoomAttributeDto : MasterDetailDto
    {
    }
}
