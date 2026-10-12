using hotelBooking.Domain.Entities.Media.DatabaseModel;
using hotelBooking.Shared.CommonModel;

namespace hotelBooking.Application.Contracts.Persistence.Media
{
    public interface IMediaRepository
    {
        Task<Guid> Create(FileDetail model);
        void Update(FileDetail model);
        Task<bool> AddOrUpdate(List<FileMapping> model);
        Task<bool> Delete(Guid Id);
        Task<List<FileDetailDto>> GetAll(Guid TargetId, string Origin);
    }
}
