using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Infrastructure.Email;
using MediatR;

namespace hotelBooking.Application.Features.Utilities.Command.CheckWkhtmltopdf
{
    public class CheckWkhtmltopdfRequestHandler : IRequestHandler<CheckWkhtmltopdfRequest, ResponseModel<byte[]>>
    {
        private readonly IBookingEmailService _emailService;
        public CheckWkhtmltopdfRequestHandler(IBookingEmailService emailService)
        {
            _emailService = emailService;
        }
        public async Task<ResponseModel<byte[]>> Handle(CheckWkhtmltopdfRequest request, CancellationToken cancellationToken)
        {
            var data = await _emailService.Checking();
            return new ResponseModel<byte[]>() 
            {
                Data = data,
                Succeeded = true,
            };
        }
    }
}
