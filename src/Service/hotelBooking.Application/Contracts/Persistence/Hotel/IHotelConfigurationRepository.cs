using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Hotel.Command.DeleteChildConfiguration;
using hotelBooking.Application.Features.Hotel.Command.UpdateHotelPayment;
using hotelBooking.Application.Features.Hotel.Queries.GetChildAgeDropdown;
using hotelBooking.Application.Features.Hotel.Queries.GetHotelConfiguration;
using hotelBooking.Application.Features.Hotel.Queries.GetHotelConfiguration.Dto;
using hotelBooking.Application.Features.Hotel.Queries.GetHotelPaymentConfig;
using hotelBooking.Application.Features.Hotel.Queries.GetParentHotelDropDown.Dto;
using hotelBooking.Domain.Entities.Hotel.DataTransferObjects;
using hotelBooking.Domain.Entities.Hotel.DatbaseModel;

namespace hotelBooking.Application.Contracts.Persistence.Hotel
{
    public interface IHotelConfigurationRepository : IRepositoryBase<HotelConfiguration>
    {
        Task<HotelConfigurationDetailModel> GetDetails(GetHotelConfigurationQuery request);
        Task<int> Delete(DeleteChildConfigurationCommand model);
        Task<List<ParentDropdownModel>> GetChildAgeDropdown(GetChildAgeDropdownQuery request);
        Task<HotelPaymentConfigDto> GetPaymentDetails(GetHotelPaymentConfigQuery request);
        Task<ResponseModel<string>> UpdateHotelPayments(UpdateHotelPaymentCommand request);
    }
}
