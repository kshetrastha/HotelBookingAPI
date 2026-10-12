using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.GetPhotoCategoryDetail
{
    public class GetPhotoCategoryDetailQuery : IRequest<ResponseModel<PhotoCategoryDto>>
    {
        public Guid Id { get; set; }
    }
}
