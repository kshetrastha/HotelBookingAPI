using Application.Interface.Common;
using Application.Models.SuperAdmin.Dashboard;

namespace Application.Interface.SuperAdmin.Dashboard;

public interface IDashboardService : ITransientService
{
    Task<DashboardInfoModel> GetDashboardData();
}
