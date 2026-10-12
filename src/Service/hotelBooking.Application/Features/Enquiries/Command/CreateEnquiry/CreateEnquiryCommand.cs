using hotelBooking.Application.Common.Model;
using MediatR;

namespace hotelBooking.Application.Features.Enquiries.Command.CreateEnquiry
{
    public class CreateEnquiryCommand : IRequest<ResponseModel<string>>
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Subject { get; set; }
        public string Message { get; set; }
    }
}
