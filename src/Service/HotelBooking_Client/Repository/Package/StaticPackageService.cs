using HotelBooking_Client.Interface;
using HotelBooking_Client.Interface.Package;
using HotelBooking_Client.Models.Common;
using HotelBooking_Client.Models.Package;
using HotelBooking_Client.Models.Payment.SenangPayModels;

namespace HotelBooking_Client.Repository.Package;

public class StaticPackageService : IStaticPackageService
{
    private readonly IClientService _client;

    public StaticPackageService(IClientService client)
    {
        _client = client;
    }

    public async Task<ResponseModel<string>> CreateBooking(PackageSearchModel model)
    {
        var request = new PackageCreateModel()
        {
            CheckInDate = model.CheckInDate,
            Child = model.Child,
            StaticDetailId = model.PackageId,
            ContactPerson = model.ContactPerson,
            LoyaltyPoint = model.LoyaltyPoint,
            Nationality = model.Nationality,
            Room = model.Room,
            RoomsSelected = model.RoomsSelected,
            TotalAmount = model.RoomsSelected.Sum(x => x.TotalPrice),
            Adult = model.Adult,
            UseLoyaltyPoint = model.UseLoyaltyPoint
        };
        var data = await _client.PostAsync<ResponseModel<string>>($"PackageSearch/Book", request);
        return data;
    }

    public async Task<StaticPackageDetailModel> Detail(StaticPackageDetailSearchModel model)
    {
        var data = (await _client.GetAsync<ResponseModel<StaticPackageDetailModel>>($"PackageSearch/Detail?Id={model.Id}")).Data;
        data.CheckInDate = model.CheckInDate;
        data.Room = model.Room;
        data.Adult = model.Adult;
        data.Child = model.Child;
        return data;
    }

    public async Task<PackageListModel> GetList(string? Keyword, int PageNum, bool isFeatured, int Room, int Adult, int Child, DateOnly CheckInDate,
        bool IsRecommendation, string? Destination, Guid? Id)
    {
        var data = await _client.GetAsync<ResponseModel<PackageListModel>>($"PackageSearch/GetList?Keyword={Keyword}&PageNum={PageNum}" +
            $"&IsFeatured={isFeatured}&Room={Room}&Adult={Adult}&Child={Child}&CheckInDate={CheckInDate}&IsRecommendation={IsRecommendation}&Destination={Destination}&Id={Id}");
        return data.Data;
    }

    public async Task<ResponseModel<CreateSenangPayModel>> GetPaymentURL(string Id)
    {
        var data = await _client.GetAsync<ResponseModel<CreateSenangPayModel>>($"PackageSearch/PaymentUrl?BookingNumber={Id}");
        return data;
    }

    public async Task<FeaturedPackageDto> ListSingle(Guid Id)
    {
        var data = await _client.GetAsync<ResponseModel<PackageListModel>>($"PackageSearch/GetList?Keyword=&PageNum={1}&IsFeatured={false}&Id={Id}");
        return data.Data.DataList.FirstOrDefault();
    }

    public async Task<List<StaticPriceDto>> PriceDetail(Guid Id)
    {
        var data = await _client.GetAsync<ResponseModel<List<StaticPriceDto>>>($"PackageSearch/PriceDetail?&Id={Id}");
        return data.Data;
    }

    public async Task<ResponseModel<string>> CompleteBooking(SenangPayResponseModel model)
    {
        var data = await _client.PostAsync<ResponseModel<string>>($"PackageSearch/CompleteBooking", model);
        return data;
    }

    public async Task<PackageBookingDetailModel> BookingDetail(string Id)
    {
        var data = await _client.GetAsync<ResponseModel<PackageBookingDetailModel>>($"PackageSearch/BookingDetail?BookingNumber={Id}");
        return data.Data;
    }
}
