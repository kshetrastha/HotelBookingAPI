using hotelBooking.Application.Common.Model;
using hotelBooking.Shared.CommonModel;
using MediatR;

namespace hotelBooking.Application.Features.Media.Queries.GetFileList
{
    public class GetFileListQuery : IRequest<ResponseModel<List<FileDetailDto>>>
    {
        public Guid TargetId { get; set; }
        public string? Origin { get; set; }
    }
}
