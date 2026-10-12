using hotelBooking.Application.Common.Model;
using MediatR;

namespace hotelBooking.Application.Features.Region.Command.AddUpdateCountry
{
    public class AddUpdateCountryCommand : IRequest<ResponseModel<string>>
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Alpha2Code { get; set; }
        public string Alpha3Code { get; set; }
        public string DialCode { get; set; }
        public string Currency { get; set; }
    }
}
