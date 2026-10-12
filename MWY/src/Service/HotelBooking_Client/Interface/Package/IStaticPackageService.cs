using HotelBooking_Client.Interface.Common;
using HotelBooking_Client.Models.Common;
using HotelBooking_Client.Models.Package;
using HotelBooking_Client.Models.Payment.SenangPayModels;

namespace HotelBooking_Client.Interface.Package;

public interface IStaticPackageService : ITransientService
{
    Task<PackageListModel> GetList(string? Keyword, int PageNum, bool isFeatured, int Room, int Adult, int Child, DateOnly CheckInDate, bool IsRecommendation = false, string? Destination = null, Guid? Id = null);
    Task<FeaturedPackageDto> ListSingle(Guid Id);
    Task<StaticPackageDetailModel> Detail(StaticPackageDetailSearchModel model);
    Task<List<StaticPriceDto>> PriceDetail(Guid Id);
    Task<ResponseModel<string>> CreateBooking(PackageSearchModel model);
    Task<ResponseModel<CreateSenangPayModel>> GetPaymentURL(string Id);
    Task<ResponseModel<string>> CompleteBooking(SenangPayResponseModel model);
    Task<PackageBookingDetailModel> BookingDetail(string Id);
}
