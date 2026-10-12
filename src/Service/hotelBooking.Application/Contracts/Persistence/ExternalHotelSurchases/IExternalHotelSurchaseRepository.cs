using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.ExternalHotelSurcharges.Query.GetPaginated;
using hotelBooking.Application.Features.ExternalHotelSurcharges.Query.GetPaginated.DTO;
using hotelBooking.Domain.Entities.ExternalHotelSurcharges.DatabaseModel;

namespace hotelBooking.Application.Contracts.Persistence.ExternalHotelSurchases
{
    public interface IExternalHotelSurchaseRepository : IRepositoryBase<ExternalHotelSurcharge>
    {
       Task<ExternalSurchargePaginationModel> GetPaginatedAsync(GetPaginatedQuery query);
        Task<List<ExternalHotelSurcharge>> GetAllActive();
    }
}
