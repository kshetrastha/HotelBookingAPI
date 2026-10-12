using hotelBooking.Application.Contracts.Persistence.Dashboard;
using hotelBooking.Application.Features.Dashboard.Queries.GetDashboardInfo.Dto;
using hotelBooking.Infrastructure.Persistence;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Shared.Enumerations.BookingEnumerations;
using Microsoft.Extensions.Configuration;

namespace hotelBooking.Infrastructure.Repositories.Dashboard;
public class DashboardService : DbConnector, IDashboardService
{
    private readonly RepositoryContext repositoryContext;

    public DashboardService(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext)
    {
        this.repositoryContext = repositoryContext;
    }

    public DashboardInfoModel DashboardInfo()
    {
        DashboardInfoModel model = new();
        model.Hotel = this.repositoryContext.HotelDetails.Count(x => !x.IsDeleted && x.IsActive);
        model.Package = this.repositoryContext.StaticDetail.Count(x => !x.IsDeleted && x.IsActive);
        model.Transfer = this.repositoryContext.TransferDetail.Count(x => !x.IsDeleted && x.IsActive);
        model.Booking = this.repositoryContext.BookingDetail.Count(x => x.BookingStatus == BookingStatusEnum.Confirmed && x.PaymentStatus == PaymentStatusEnum.Paid);
        return model;
    }
}
