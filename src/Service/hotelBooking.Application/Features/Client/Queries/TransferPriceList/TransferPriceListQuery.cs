using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Common.Client;
using hotelBooking.Domain.Entities.Client.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace hotelBooking.Application.Features.Client.Queries.TransferPriceList;
public class TransferPriceListQuery : BasicSearchModel, IRequest<ResponseModel<TransferPriceListDto>>
{
    public Guid Id { get; set; }
}

public class TransferPriceListQueryHandler : IRequestHandler<TransferPriceListQuery, ResponseModel<TransferPriceListDto>>
{
    private readonly IRepositoryManager _repository;

    public TransferPriceListQueryHandler(IRepositoryManager repository)
    {
        _repository = repository;
    }

    public async Task<ResponseModel<TransferPriceListDto>> Handle(TransferPriceListQuery request, CancellationToken cancellationToken)
    {
        var data = await _repository.transferDetailPriceRepository.FindByCondition(x => x.TransferDetailId == request.Id, false)
            .Include(x => x.TransferSICPrice).Include(x => x.TransferPriceRange).Include(x => x.TransferPricePerService).ThenInclude(x => x.TransferVehicleType).ThenInclude(x => x.VehicleType)
            .Select(x => new TransferPriceListDto()
            {
                PerService = x.TransferPricePerService.Select(x => new ClientPerServicePrice()
                {
                    Id = x.Id,
                    Name = x.TransferVehicleType.VehicleType.Name,
                    MaxPax = x.TransferVehicleType.VehicleType.MaxPax,
                    MinPax = x.TransferVehicleType.VehicleType.MinPax,
                    Price = x.SellingPrice ?? 0,
                    TransferVehicleTypeId = x.TransferVehicleTypeId
                }).ToList(),
                SICPrice = x.TransferSICPrice.Where(x => x.CostPerAdult > 0).Select(x => new ClientSICPrice()
                {
                    Id = x.Id,
                    PerAdult = x.SellingPerAdult ?? 0,
                    PerChild = x.SellingPerChild ?? 0,
                    TransferVehicleTypeId = x.TransferVehicleTypeId
                }).FirstOrDefault(),
                PriceRange = x.TransferPriceRange.Where(x => !x.IsDeleted && x.MinRange == 1)
                .Select(x => new ClientPriceRange()
                {
                    Id = x.Id,
                    PerAdult = x.SellingPerAdult ?? 0,
                    PerChild1 = x.SellingPerChild1 ?? 0,
                    PerChild2 = x.SellingPerChild2 ?? 0,
                    TransferVehicleTypeId = x.TransferVehicleTypeId
                }).FirstOrDefault()
            }).FirstOrDefaultAsync();
        return new ResponseModel<TransferPriceListDto>()
        {
            Data = data,
            Succeeded = true,
            Message = MessageConstants.Fetched
        };
    }
}
