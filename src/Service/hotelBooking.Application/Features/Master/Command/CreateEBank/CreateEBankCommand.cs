using hotelBooking.Application.Common.Model;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.CreateEBank
{
    public class CreateEBankCommand : IRequest<ResponseModel<string>>
    {
        public string Bank { get; set; }
        public string Code { get; set; }
    }
}
