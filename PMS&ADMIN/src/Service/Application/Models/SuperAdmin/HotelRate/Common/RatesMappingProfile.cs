using Application.Models.Common;
using Application.Models.SuperAdmin.HotelRate.RatePlan;
using AutoMapper;

namespace Application.Models.SuperAdmin.HotelRate.Common
{
    public class RatesMappingProfile : Profile
    {
        public RatesMappingProfile()
        {
            CreateMap<CalendarDetailsModel, RatesDetailModel>().ReverseMap();

        }
    }
}