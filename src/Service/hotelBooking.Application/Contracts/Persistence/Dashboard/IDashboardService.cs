using hotelBooking.Application.Features.Dashboard.Queries.GetDashboardInfo.Dto;

namespace hotelBooking.Application.Contracts.Persistence.Dashboard;
public interface IDashboardService
{
    DashboardInfoModel DashboardInfo();
}
