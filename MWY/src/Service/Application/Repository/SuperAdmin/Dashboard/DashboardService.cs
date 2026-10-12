using Application.Interface;
using Application.Interface.SuperAdmin.Dashboard;
using Application.Models.Common;
using Application.Models.SuperAdmin.Dashboard;
using Application.Models.SuperAdmin.Destination.PopularDestination;

namespace Application.Repository.SuperAdmin.Dashboard;

public class DashboardService : IDashboardService
{
    private readonly IClientService _client;

    public DashboardService(IClientService client)
    {
        _client = client;
    }

    public async Task<DashboardInfoModel> GetDashboardData()
    {
        var data = await _client.GetAsync<ResponseModel<DashboardInfoModel>>("Dashboard");
        return data.Data;
    }
}
