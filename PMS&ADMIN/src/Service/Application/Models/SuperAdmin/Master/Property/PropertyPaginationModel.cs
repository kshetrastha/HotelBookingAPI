using Application.Models.Common;
using Application.Models.SuperAdmin.Master.Common;

namespace Application.Models.SuperAdmin.Master.Property
{
    public class PropertyPaginationModel
    {
        public PropertyPaginationModel() => PaginationSetting = new PaginationModel();

        public PaginationModel PaginationSetting { get; set; }
        public string? Keyword { get; set; }
        public int ActiveStatus { get; set; }
        public List<PropertyDto> PropertyList { get; set; }
    }
    public class PropertyDto : MasterDetailDto
    {
    }
}
