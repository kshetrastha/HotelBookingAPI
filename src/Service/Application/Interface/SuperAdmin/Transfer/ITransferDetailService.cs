using Application.Interface.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.Hotel.HotelModel;
using Application.Models.SuperAdmin.Transfer.TransferCancellation;
using Application.Models.SuperAdmin.Transfer.TransferDetail;
using Application.Models.SuperAdmin.Transfer.TransferPrice;

namespace Application.Interface.SuperAdmin.Transfer;

public interface ITransferDetailService : ITransientService
{
    Task<TransferDetailPaginationModel> GetList(TransferDetailPaginationModel model);
    Task<TransferDetailDto> GetDetail(Guid Id);
    Task<ResponseModel<string>> Create(TransferDetailCreateModel model);
    Task<ResponseModel<string>> Update(TransferDetailUpdateModel model);
    Task<List<TransferVehicleTypeDto>> VehicleList(Guid Id);

    #region Cancellation
    Task<List<TransferCancellationDto>> CancellationList(Guid Id);
    Task<ResponseModel<string>> CreateCancellation(TransferCancellationCreateModel model);
    Task<ResponseModel<string>> UpdateCancellation(TransferCancellationDto model);
    Task<TransferCancellationDto> CancellationDetail(Guid Id);
    #endregion

    #region Images
    Task<List<FileDetailModel>> GetFiles(Guid Id);
    #endregion

    #region Price
    Task<ResponseModel<string>> CreatePrice(TransferDetailPriceCreateModel model);
    Task<TransferPriceWithVehicleTypeDto> PriceDetail(Guid Id);
    Task<TransferPriceDetailListDto> PriceList(Guid Id);
    Task<ResponseModel<string>> UpdatePrice(TransferPriceDetailDto model);
    #endregion
}
