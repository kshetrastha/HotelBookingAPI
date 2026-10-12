using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Destination.Queries.PopularDestinationPaginated;
using hotelBooking.Application.Features.Destination.Queries.PopularDestinationPaginated.Dto;
using hotelBooking.Domain.Entities.Destination.DatabaseModel;
using hotelBooking.Domain.Entities.Destination.DataTransferObjects;

namespace hotelBooking.Application.Contracts.Persistence.Destination
{
    public interface IPopularDestinationRepository : IRepositoryBase<PopularDestiation>
    {
        Task<PopularDestinationPaginationDto> GetListAsync(PopularDestinationPaginatedQuery model);
        Task<PopularDestinationDto> GetDetail(Guid Id);
        Task<Guid> AddUpdate(PopularDestiation model);
        Task<List<TopDestinationDto>> GetTopDestination(string Origin);
    }
}
