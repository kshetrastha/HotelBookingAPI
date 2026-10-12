using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.GetMealTypeDetail
{
    public class GetMealTypeDetailQuery : IRequest<ResponseModel<MealTypeDto>>
    {
        public Guid Id { get; set; }
    }
}
