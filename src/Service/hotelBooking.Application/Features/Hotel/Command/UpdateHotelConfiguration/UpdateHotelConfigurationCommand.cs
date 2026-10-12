using hotelBooking.Application.Common.Model;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Command.UpdateHotelConfiguration
{
    public class UpdateHotelConfigurationCommand : IRequest<ResponseModel<string>>
    {
        public Guid Id { get; set; }
        public Guid HotelDetailsId { get; set; }
        public int TotalStories { get; set; }
        public int? ChildAge { get; set; }
        public int? InfantAge { get; set; }
        public int? GroupNumber { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsAllowOverBooking { get; set; }
        public required string HotelCurrency { get; set; }
        //public List<StoresUpdateModel> HotelStories { get; set; }
        public List<ChildUpdateModel> ChildConfig { get; set; }
    }
    public class StoresUpdateModel
    {
        public Guid Id { get; set; }
        public int FloorNo { get; set; }
        public string? Name { get; set; }
        public bool IsActive { get; set; } = true;
    }
    
    public class ChildUpdateModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public int FromAge { get; set; }
        public int ToAge { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
