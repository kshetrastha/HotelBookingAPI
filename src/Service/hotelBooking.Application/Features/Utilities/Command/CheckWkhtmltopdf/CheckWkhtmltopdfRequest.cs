using hotelBooking.Application.Common.Model;
using MediatR;

namespace hotelBooking.Application.Features.Utilities.Command.CheckWkhtmltopdf
{
    public class CheckWkhtmltopdfRequest : IRequest<ResponseModel<byte[]>>
    {
    }
}
