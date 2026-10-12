using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.GetBeddingTypeDetail
{
    public class GetBeddingTypeDetailQuery : IRequest<ResponseModel<BeddingTypeDto>>
    {
        public Guid Id { get; set; }
    }
}
