using hotelBooking.Application.Common.Model;
using MediatR;

namespace hotelBooking.Application.Features.Region.Command.AddUpdateState
{
    public class AddUpdateStateCommand : IRequest<ResponseModel<string>>
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? StateCode { get; set; }
        public int CountryId { get; set; }
    }
}
