using Application.Models.SuperAdmin.Hotel.HotelAddress;
using Application.Models.SuperAdmin.Hotel.HotelAmenities;
using Application.Models.SuperAdmin.Hotel.HotelFacilities;
using Application.Models.SuperAdmin.Hotel.HotelModel;
using Application.Models.SuperAdmin.HotelRoom.HotelBedding;
using Application.Models.SuperAdmin.HotelRoom.HotelRoomAmenities;
using Application.Models.SuperAdmin.HotelRoom.HotelRoomFacilities;
using AutoMapper;

namespace Application.Models.SuperAdmin.Hotel.Common
{
    public class HotelMappingProfile : Profile
    {
        public HotelMappingProfile() {

            CreateMap<HotelAddressDetailModel, HotelAddressCreateModel>().ReverseMap();
            CreateMap<HotelAddressAPICreateModel, HotelAddressCreateModel>().ReverseMap();
            CreateMap<HotelAddressAPIUpdateModel, HotelAddressCreateModel>().ReverseMap();

            CreateMap<HotelFacilitiesCreateModel, HotelFacilitiesDetail>().ReverseMap();

            CreateMap<HotelAmenitiesCreateModel, HotelAmenitiesDetail>().ReverseMap();

            CreateMap<HotelBeddingCreateModel, HotelBeddingDetail>().ReverseMap();

            CreateMap<HotelConfigurationDetailModel, HotelConfigurationCreateModel>().ReverseMap();
            CreateMap<HotelConfigurationDetailModel, HotelConfigurationUpdateModel>().ReverseMap();

            CreateMap<HotelRoomAmenitiesCreateModel, HotelRoomAmenitiesDto>().ReverseMap();

            CreateMap<HotelRoomFacilitiesCreateModel, HotelRoomFacilitiesDto>().ReverseMap();

        }
    }
}
