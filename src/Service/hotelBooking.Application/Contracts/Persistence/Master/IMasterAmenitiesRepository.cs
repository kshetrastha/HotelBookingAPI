using hotelBooking.Application.Features.Master.Command.DeleteMasterAmenities;
using hotelBooking.Application.Features.Master.Queries.GetAmenitiesDetail;
using hotelBooking.Application.Features.Master.Queries.GetMasterAmenitiesList;
using hotelBooking.Application.Features.Master.Queries.GetMasterAmenitiesList.Dto;
using hotelBooking.Domain.Entities.Master.DatabaseModel;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;

namespace hotelBooking.Application.Contracts.Persistence.Master
{
    public interface IMasterAmenitiesRepository
    {
        void Create(Amenities model);
        void Update(Amenities model);
        Task<AmenitiesPaginationDto> GetListAsync(GetMasterAmenitiesListQuery model);
        Task<AmenitiesDto> GetAmenitiesDetail(GetAmenitiesDetailQuery model);
        Task<int> DeleteAmenities(DeleteMasterAmenitiesCommand model);
    }
}
