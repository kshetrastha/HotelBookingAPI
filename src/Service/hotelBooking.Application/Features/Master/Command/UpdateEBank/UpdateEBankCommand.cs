using hotelBooking.Application.Common.Model;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.UpdateEBank
{
    public class UpdateEBankCommand : IRequest<ResponseModel<string>>
    {
        public Guid Id { get; set; }
        public string Bank { get; set; }
        public string Code { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
