using Application.Interface;
using Application.Interface.SuperAdmin.Package;
using Application.Models.Common;
using Application.Models.SuperAdmin.Hotel.Common;
using Application.Models.SuperAdmin.Hotel.HotelModel;
using Application.Models.SuperAdmin.Package;

namespace Application.Repository.SuperAdmin.Package;

public class PackageService : IPackageService
{
    private readonly IClientService _client;

    public PackageService(IClientService client)
    {
        _client = client;
    }

    public async Task<StaticPackageDto> GetDetail(Guid Id)
    {
        var data = await _client.GetAsync<ResponseModel<StaticPackageDto>>($"StaticPackage/Detail?Id={Id}");
        return data.Data;
    }

    public async Task<StaticPackagePaginationModel> GetList(StaticPackagePaginationModel model)
    {
        var data = await _client.PostAsync<ResponseModel<StaticPackagePaginationModel>>("StaticPackage/GetList", model);
        if (data.Succeeded)
        {
            return data.Data;
        }
        return model;
    }

    public async Task<ResponseModel<string>> Update(StaticPackageDto model)
    {
        var data = await _client.PutAsync<ResponseModel<string>>("StaticPackage/Update", model);
        return data;
    }

    public async Task<ResponseModel<Guid>> Create(StaticPackageCreateModel model)
    {
        var data = await _client.PostAsync<ResponseModel<Guid>>("StaticPackage/Create", model);
        return data;
    }

    public async Task<List<PackageCancelationDto>> CancellationList(Guid Id)
    {
        var data = await _client.GetAsync<ResponseModel<List<PackageCancelationDto>>>($"StaticPackage/Cancellation/List?Id={Id}");
        return data.Data;
    }

    public async Task<ResponseModel<string>> CreateCancellation(PackageCancelationCreateModel model)
    {
        var data = await _client.PostAsync<ResponseModel<string>>("StaticPackage/Cancellation/Create", model);
        return data;
    }

    public async Task<ResponseModel<string>> UpdateCancellation(PackageCancelationDto model)
    {
        var data = await _client.PutAsync<ResponseModel<string>>("StaticPackage/Cancellation/Update", model);
        return data;
    }

    public async Task<PackageCancelationDto> CancellationDetail(Guid Id)
    {
        var data = await _client.GetAsync<ResponseModel<PackageCancelationDto>>($"StaticPackage/Cancellation/Detail?Id={Id}");
        return data.Data;
    }


    public async Task<List<DayToDayItineraryCreateUpdateModel>> DayToDayItinerary(Guid Id)
    {
        var data = await _client.GetAsync<ResponseModel<List<DayToDayItineraryCreateUpdateModel>>>($"StaticPackage/DayByDayItinerary?StaticDetailId={Id}");
        return data.Data;
    }

    public async Task<DayToDayItineraryCreateUpdateModel> DayToDayItineraryDetail(Guid Id)
    {
        var data = await _client.GetAsync<ResponseModel<DayToDayItineraryCreateUpdateModel>>($"StaticPackage/DayByDayItineraryDetail?Id={Id}");
        return data.Data;
    }

    public async Task<ResponseModel<string>> CreateUpdateDayToDayItinerary(DayToDayItineraryCreateUpdateModel model)
    {
        if (model.File != null && model.File.Length > 0)
        {
            var imageModel = new SingleFileUploadModel()
            {
                FileLocation = $"Package/{model.StaticDetailId}/DayToDayItinerary",
                File = model.File
            };
            var imgResponse = await _client.SingleUpload(imageModel);
            model.FileDetailId = imgResponse;
        }

        var data = await _client.PostAsync<ResponseModel<string>>($"StaticPackage/DayByDayItinerary", model);
        return data;
    }



    public async Task<PackageItineraryDto> GetItinerary(Guid Id)
    {
        var data = await _client.GetAsync<ResponseModel<PackageItineraryDto>>($"StaticPackage/Itinerary?Id={Id}");
        return data.Data;
    }

    public async Task<ResponseModel<string>> CreateItinerary(CreateUpdateItineraryModel model)
    {
        var data = await _client.PostAsync<ResponseModel<string>>($"StaticPackage/CreateItinerary", model);
        return data;
    }

    public async Task<List<FileDetailModel>> GetFiles(Guid Id)
    {
        var data = await _client.GetAsync<ResponseModel<List<FileDetailModel>>>($"Media/FileList?TargetId={Id}");
        return data.Data;
    }

    public async Task<List<MasterPriceFieldDto>> MasterPrice(Guid Id)
    {
        var data = await _client.GetAsync<ResponseModel<List<MasterPriceFieldDto>>>($"StaticPackage/MasterPriceList");
        return data.Data;
    }

    public async Task<List<CreateUpdateStaticPriceModel>> PriceList(Guid Id)
    {
        var data = await _client.GetAsync<ResponseModel<List<CreateUpdateStaticPriceModel>>>($"StaticPackage/Price/Detail?Id={Id}");
        return data.Data;
    }

    public async Task<ResponseModel<string>> UpdatePrice(StaticPackagePriceModel model)
    {
        var data = await _client.PostAsync<ResponseModel<string>>($"StaticPackage/Price/CreateUpdate", new { StaticDetailId = model.Id, PriceList = model.PriceList });
        return data;
    }

    public async Task<List<HotelDropdownWithSelection>> Hotel(Guid Id, string? Keyword)
    {
        var data = await _client.GetAsync<ResponseModel<List<HotelDropdownWithSelection>>>($"StaticPackage/Hotel?PackageId={Id}&Keyword={Keyword}");
        return data.Data;
    }

    public async Task<ResponseModel<string>> AddUpdateHotel(PackageHotelCreateUpdateModel data)
    {
        var response = await _client.PostAsync<ResponseModel<string>>($"StaticPackage/AddUpdateHotel", data);
        return response;
    }

}
