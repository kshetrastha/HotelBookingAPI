using hotelBooking.Domain.Entities.TravelPrologue;

namespace hotelBooking.Application.Contracts.Persistence.TravelPrologues
{
    public class TravelAffiliateSyncPage<T>
    {
        public List<T> Items { get; set; } = new();
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public int TotalPages => PageSize <= 0 ? 0 : (int)Math.Ceiling((double)TotalCount / PageSize);
    }

    public class TravelAffiliateSyncItemSummary
    {
        public string Step { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public int Count { get; set; }
    }

    public interface ITravelAffiliateSyncRunRepository
    {
        Task<TravelAffiliateSyncPage<TravelAffiliateSyncRun>> GetRuns(int pageNumber, int pageSize, string? status, string? triggerSource, DateTime? from, DateTime? to);
        Task<TravelAffiliateSyncRun?> GetRun(Guid id);
        Task<List<TravelAffiliateSyncItemSummary>> GetItemSummary(Guid runId);
        Task<TravelAffiliateSyncPage<TravelAffiliateSyncRunItem>> GetItems(Guid runId, string? step, string? action, string? search, int pageNumber, int pageSize);
        Task<bool> HasActiveRun();
    }
}
