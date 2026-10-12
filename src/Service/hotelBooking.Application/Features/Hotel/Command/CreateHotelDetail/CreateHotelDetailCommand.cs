using hotelBooking.Application.Common.Model;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Command.CreateHotelDetail
{
    public class CreateHotelDetailCommand : IRequest<ResponseModel<string>>
    {
        public string Name { get; set; } = null!;
        public string? TimeZone { get; set; }
        public int EstablishedYear { get; set; }
        public int? LastRenovationDate { get; set; }
        public string Telephone { get; set; } = string.Empty;
        public Guid? HotelChainId { get; set; }
        public Guid? HotelSubChainId { get; set; }
        public Guid? PropertyId { get; set; }
        public string? Description { get; set; }
        public int? Star { get; set; }
        public string? ImportantNotes { get; set; }
        public string? HotelStrength { get; set; }
        public string? Website { get; set; }
    }
}
