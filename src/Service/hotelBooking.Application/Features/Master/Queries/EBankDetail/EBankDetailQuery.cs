using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.EBankDetail
{
    public class EBankDetailQuery : IRequest<ResponseModel<EBankCodeDto>>
    {
        public Guid Id { get; set; }
    }
}
