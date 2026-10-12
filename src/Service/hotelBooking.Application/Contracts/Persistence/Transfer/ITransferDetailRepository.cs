using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Client.Queries.ClientTransferDetail;
using hotelBooking.Application.Features.Client.Queries.TransferSearch;
using hotelBooking.Application.Features.Client.Queries.TransferSearch.Dto;
using hotelBooking.Application.Features.Transfer.Queries.TransferDetailList;
using hotelBooking.Application.Features.Transfer.Queries.TransferDetailList.Dto;
using hotelBooking.Domain.Entities.Client.DataTransferObjects;
using hotelBooking.Domain.Entities.Transfer.DatabaseModel;
using hotelBooking.Domain.Entities.Transfer.DataTransferObjects;

namespace hotelBooking.Application.Contracts.Persistence.Transfer;
public interface ITransferDetailRepository : IRepositoryBase<TransferDetail>
{
    Task<TransferDetail> GetById(Guid id);
    Task<TransferDetailPaginationDto> GetList(TransferDetailListQuery Id);
    Task<List<TransferVehicleTypeDto>> VechicleTypes(Guid Id);
    Task<List<Guid>> Search(ClientTransferSearchQuery model);
    Task<TransferSearchPaginationDto> SearchDeail(ClientTransferSearchQuery model, List<Guid> ids);
    Task<ClientTransferListModel> SearchDeail(string Origin, Guid Id);

    Task<TransferDetailClientDto> ClientDetail(ClientTransferDetailQuery model);
}
