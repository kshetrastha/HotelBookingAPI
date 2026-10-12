using hotelBooking.Application.Common.Model;
using MediatR;

namespace hotelBooking.Application.Features.Region.Command.AddUpdateCity
{
    public class AddUpdateCityCommand : IRequest<ResponseModel<string>>
    {
        public int Id { get; set; }
        public string CityName { get; set; }
        public int StateId { get; set; }
        public int? TravelAffiliatesId { get; set; }
}
}
