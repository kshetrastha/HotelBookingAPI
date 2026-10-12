using MediatR;

namespace hotelBooking.Application.Features.Utilities.GeneratePdf
{
    public class GeneratePdfRequest : IRequest<byte[]>
    {
        public string HtmlContent { get; set; }

        public GeneratePdfRequest(string htmlContent)
        {
            HtmlContent = htmlContent;
        }
    }
}
