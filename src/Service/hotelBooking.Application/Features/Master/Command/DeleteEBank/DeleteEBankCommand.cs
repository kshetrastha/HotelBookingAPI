using hotelBooking.Application.Common.Model;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.DeleteEBank
{
    public class DeleteEBankCommand : IRequest<ResponseModel<string>>
    {
        public Guid Id { get; set; }
    }
}
