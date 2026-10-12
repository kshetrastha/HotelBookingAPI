using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.HotelRoom.Command.UpdateHotelBeddingType;
using hotelBooking.Application.Features.HotelRoom.Command.UpdateHotelRoomAmenities.Dto;
using hotelBooking.Application.Features.HotelRoom.Command.UpdateHotelRoomFacilities.Dto;
using MediatR;

namespace hotelBooking.Application.Features.HotelRoom.Command.UpdateHotelRoomType
{
    public class UpdateHotelRoomTypeCommand : IRequest<ResponseModel<string>>
    {
        public Guid Id { get; set; }
        public Guid RoomTypeId { get; set; }
        public Guid HotelDetailsId { get; set; }
        public int? RoomNumber { get; set; }
        public int? AvailableRooms { get; set; }
        public bool IsProvided { get; set; }
        public string? Description { get; set; }
        public List<HotelBeddingTypeUpdateModel>? BeddingList { get; set; }
        public List<HotelRoomFacilitiesUpdateModal>? FacilitiesList { get; set; }
        public List<HotelRoomAmenitiesUpdateModal>? AmenitiesList { get; set; }
    }

    public class RoomTypeUpdateDto
    {
        public Guid Id { get; set; }
        public Guid RoomTypeId { get; set; }
        public Guid HotelDetailsId { get; set; }
        public int? RoomNumber { get; set; }
        public int? AvailableRooms { get; set; }
        public bool IsProvided { get; set; }
        public string? Description { get; set; }
    }
}
