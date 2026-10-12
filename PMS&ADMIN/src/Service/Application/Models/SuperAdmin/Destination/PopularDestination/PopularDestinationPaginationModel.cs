using Application.Models.Common;

namespace Application.Models.SuperAdmin.Destination.PopularDestination
{
    public class PopularDestinationPaginationModel
    {
        public PaginationModel PaginationSetting { get; set; } = new();
        public List<PopularDestinationDto> DataList { get; set; }
    }
}
