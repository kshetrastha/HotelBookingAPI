using hotelBooking.Application.Contracts.Infrastructure.TravelPrologue;
using hotelBooking.Application.Contracts.Persistence.TravelPrologues;
using hotelBooking.Domain.Entities.TravelPrologue;
using hotelBooking.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace hotelBooking.Infrastructure.Repositories.TravelPrologues
{
    public class TravelAffiliateSyncRunRepository : ITravelAffiliateSyncRunRepository
    {
        private readonly RepositoryContext _context;

        public TravelAffiliateSyncRunRepository(RepositoryContext context)
        {
            _context = context;
        }

        public async Task<TravelAffiliateSyncPage<TravelAffiliateSyncRun>> GetRuns(int pageNumber, int pageSize, string? status, string? triggerSource, DateTime? from, DateTime? to)
        {
            (pageNumber, pageSize) = Normalize(pageNumber, pageSize);
            var query = _context.TravelAffiliateSyncRuns.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(status)) query = query.Where(r => r.Status == status);
            if (!string.IsNullOrWhiteSpace(triggerSource)) query = query.Where(r => r.TriggerSource == triggerSource);
            if (from.HasValue) query = query.Where(r => r.QueuedAt >= from.Value);
            if (to.HasValue) query = query.Where(r => r.QueuedAt < to.Value.Date.AddDays(1));

            return new TravelAffiliateSyncPage<TravelAffiliateSyncRun>
            {
                TotalCount = await query.CountAsync(),
                Items = await query.OrderByDescending(r => r.QueuedAt).Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync(),
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public Task<TravelAffiliateSyncRun?> GetRun(Guid id) =>
            _context.TravelAffiliateSyncRuns.AsNoTracking().FirstOrDefaultAsync(r => r.Id == id);

        public Task<List<TravelAffiliateSyncItemSummary>> GetItemSummary(Guid runId) =>
            _context.TravelAffiliateSyncRunItems.AsNoTracking()
                .Where(i => i.SyncRunId == runId)
                .GroupBy(i => new { i.Step, i.Action })
                .Select(g => new TravelAffiliateSyncItemSummary { Step = g.Key.Step, Action = g.Key.Action, Count = g.Count() })
                .OrderBy(s => s.Step).ThenBy(s => s.Action)
                .ToListAsync();

        public async Task<TravelAffiliateSyncPage<TravelAffiliateSyncRunItem>> GetItems(Guid runId, string? step, string? action, string? search, int pageNumber, int pageSize)
        {
            (pageNumber, pageSize) = Normalize(pageNumber, pageSize);
            var query = _context.TravelAffiliateSyncRunItems.AsNoTracking().Where(i => i.SyncRunId == runId);
            if (!string.IsNullOrWhiteSpace(step)) query = query.Where(i => i.Step == step);
            if (!string.IsNullOrWhiteSpace(action)) query = query.Where(i => i.Action == action);
            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim();
                query = query.Where(i => (i.HotelName != null && i.HotelName.Contains(s)) || i.TpHotelId == s
                                         || (i.CityName != null && i.CityName.Contains(s)) || (i.Message != null && i.Message.Contains(s)));
            }

            return new TravelAffiliateSyncPage<TravelAffiliateSyncRunItem>
            {
                TotalCount = await query.CountAsync(),
                Items = await query.OrderBy(i => i.Id).Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync(),
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public Task<bool> HasActiveRun() =>
            _context.TravelAffiliateSyncRuns.AnyAsync(r => r.Status == TravelAffiliateSyncStatus.Queued || r.Status == TravelAffiliateSyncStatus.Running);

        private static (int, int) Normalize(int pageNumber, int pageSize) => (Math.Max(1, pageNumber), Math.Clamp(pageSize, 1, 500));
    }
}
