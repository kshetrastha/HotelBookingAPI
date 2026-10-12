using DinkToPdf;
using DinkToPdf.Contracts;
using MediatR;

namespace hotelBooking.Application.Features.Utilities.GeneratePdf
{
    public class GeneratePdfRequestHandler : IRequestHandler<GeneratePdfRequest, byte[]>
    {
        private readonly IConverter _converter;

        public GeneratePdfRequestHandler(IConverter converter)
        {
            _converter = converter;
        }

        public Task<byte[]> Handle(GeneratePdfRequest request, CancellationToken cancellationToken)
        {
            var pdfDocument = new HtmlToPdfDocument()
            {
                GlobalSettings = {
                ColorMode = ColorMode.Color,
                Orientation = Orientation.Portrait,
                PaperSize = PaperKind.A4,
            },
                Objects = {
                new ObjectSettings()
                {
                    PagesCount = true,
                    HtmlContent = request.HtmlContent,
                    WebSettings = { DefaultEncoding = "utf-8" }
                }
            }
            };

            byte[] pdf = _converter.Convert(pdfDocument);
            return Task.FromResult(pdf);
        }
    }
}
