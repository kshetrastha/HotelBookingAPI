using Application.Interface.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.Hotel.Common;
using Application.Models.SuperAdmin.Hotel.HotelModel;
using Application.Models.SuperAdmin.Package;

namespace Application.Interface.SuperAdmin.Package;

public interface IPackageService : ITransientService
{
    Task<StaticPackagePaginationModel> GetList(StaticPackagePaginationModel request);
    Task<StaticPackageDto> GetDetail(Guid Id);
    Task<ResponseModel<string>> Update(StaticPackageDto model);
    Task<ResponseModel<Guid>> Create(StaticPackageCreateModel model);

    Task<List<PackageCancelationDto>> CancellationList(Guid Id);
    Task<ResponseModel<string>> CreateCancellation(PackageCancelationCreateModel model);
    Task<ResponseModel<string>> UpdateCancellation(PackageCancelationDto model);
    Task<PackageCancelationDto> CancellationDetail(Guid Id);


    Task<ResponseModel<string>> CreateUpdateDayToDayItinerary(DayToDayItineraryCreateUpdateModel model);
    Task<DayToDayItineraryCreateUpdateModel> DayToDayItineraryDetail(Guid Id);
    Task<List<DayToDayItineraryCreateUpdateModel>> DayToDayItinerary(Guid Id);

    Task<PackageItineraryDto> GetItinerary(Guid Id);
    Task<ResponseModel<string>> CreateItinerary(CreateUpdateItineraryModel model);

    Task<List<FileDetailModel>> GetFiles(Guid Id);

    Task<List<MasterPriceFieldDto>> MasterPrice(Guid Id);
    Task<List<CreateUpdateStaticPriceModel>> PriceList(Guid Id);
    Task<ResponseModel<string>> UpdatePrice(StaticPackagePriceModel model);

    Task<List<HotelDropdownWithSelection>> Hotel(Guid Id, string? Keyword);
    Task<ResponseModel<string>> AddUpdateHotel(PackageHotelCreateUpdateModel data);
}
