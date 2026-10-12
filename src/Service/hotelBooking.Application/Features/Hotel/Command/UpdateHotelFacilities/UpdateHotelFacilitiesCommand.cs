using hotelBooking.Application.Common.Model;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Command.UpdateHotelFacilities
{
    public class UpdateHotelFacilitiesCommand : IRequest<ResponseModel<string>>
    {
        public List<UpdateHotelFacilitiesModel> FacilitiesList { get; set; }
    }
    public class UpdateHotelFacilitiesModel
    {
        public Guid Id { get; set; }
        public Guid FacilitiesId { get; set; }
        public bool IsProvided { get; set; }
        public bool IsPaid { get; set; }
        public double? Price { get; set; }
        public Guid HotelDetailsId { get; set; }
    }
}