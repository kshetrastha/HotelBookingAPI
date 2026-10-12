using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Hotel.Command.DeleteHotelDetail;
using hotelBooking.Application.Features.Hotel.Command.DeleteHotelFile;
using hotelBooking.Application.Features.Hotel.Command.DeleteHotelStories;
using hotelBooking.Application.Features.Hotel.Queries.GetHotelDropdown;
using hotelBooking.Application.Features.Hotel.Queries.GetHotelFileList;
using hotelBooking.Application.Features.Hotel.Queries.GetHotelList;
using hotelBooking.Application.Features.Hotel.Queries.GetHotelList.Dto;
using hotelBooking.Application.Features.Hotel.Queries.GetHotelSubChainDropDown;
using hotelBooking.Application.Features.Hotel.Queries.GetParentHotelDropDown;
using hotelBooking.Application.Features.Hotel.Queries.GetParentHotelDropDown.Dto;
using hotelBooking.Domain.Entities.Hotel.DataTransferObjects;
using hotelBooking.Domain.Entities.Hotel.DatbaseModel;

namespace hotelBooking.Application.Contracts.Persistence.Hotel
{
    public interface IHotelDetailRepository : IRepositoryBase<HotelDetails>
    {
        void Create(HotelDetails basicDetail);
        void Update(HotelDetails basicDetail);
        Task<HotelPaginationModel> GetAll(GetHotelListQuery model);
        Task<List<HotelFileDto>> GetAll(GetHotelFileListQuery model);
        Task<DetailHotelModel> GetHotelDetailByIdAsync(Guid id);
        Task<List<ParentDropdownModelWithSelection>> GetDropdown(GetParentHotelDropDownQuery model);
        Task<List<ParentDropdownModel>> GetDropdown(GetHotelSubChainDropDownQuery model);
        Task<List<ParentDropdownModel>> GetDropdown(GetHotelDropdownQuery model);
        Task<int> Delete(DeleteHotelStoriesCommand model);
        Task<int> Delete(DeleteHotelDetailCommand model);
        Task<int> Delete(DeleteHotelFileCommand model);
    }
}
