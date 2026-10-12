using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Dashboard.Queries.GetDashboardInfo.Dto;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Dashboard.Queries.GetDashboardInfo;
public class GetDashboardInfoQuery : IRequest<ResponseModel<DashboardInfoModel>>
{
}

public class GetDashboardInfoQueryHandler : IRequestHandler<GetDashboardInfoQuery, ResponseModel<DashboardInfoModel>>
{
    private readonly IRepositoryManager _repositoryManager;

    public GetDashboardInfoQueryHandler(IRepositoryManager repositoryManager)
    {
        _repositoryManager = repositoryManager;
    }

    public async Task<ResponseModel<DashboardInfoModel>> Handle(GetDashboardInfoQuery request, CancellationToken cancellationToken)
    {
        var data = _repositoryManager.dashboardService.DashboardInfo();
        return new ResponseModel<DashboardInfoModel>()
        {
            Succeeded = true,
            Data = data,
            Message = MessageConstants.Fetched
        };
    }
}
