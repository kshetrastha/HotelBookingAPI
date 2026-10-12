using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Common.Client;
using hotelBooking.Domain.Entities.Client.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace hotelBooking.Application.Features.Client.Queries.TransferPriceRangeSingle;
public class TransferPriceRangeSingleQuery : BasicSearchModel, IRequest<ResponseModel<ClientPriceRange>>
{
    public Guid Id { get; set; }
}

public class TransferPriceRangeSingleQueryHandler : IRequestHandler<TransferPriceRangeSingleQuery, ResponseModel<ClientPriceRange>>
{
    private readonly IRepositoryManager _repository;
    public TransferPriceRangeSingleQueryHandler(IRepositoryManager repository)
    {
        _repository = repository;
    }
    public async Task<ResponseModel<ClientPriceRange>> Handle(TransferPriceRangeSingleQuery request, CancellationToken cancellationToken)
    {
        var data = await _repository.transferDetailPriceRepository.FindByCondition(x => x.TransferDetailId == request.Id, false)
                    .Include(x => x.TransferPriceRange)
                    .Select(x => new TransferPriceListDto()
                    {
                        PriceRange = x.TransferPriceRange.Where(x => !x.IsDeleted && x.MinRange == (request.Adult + request.Child))
                        .Select(x => new ClientPriceRange()
                        {
                            Id = x.Id,
                            PerAdult = x.SellingPerAdult ?? 0,
                            PerChild1 = x.SellingPerChild1 ?? 0,
                            PerChild2 = x.SellingPerChild2 ?? 0,
                            TransferVehicleTypeId = x.TransferVehicleTypeId
                        }).FirstOrDefault()
                    }).FirstOrDefaultAsync();

        return new ResponseModel<ClientPriceRange>()
        {
            Data = data.PriceRange,
            Succeeded = true,
            Message = MessageConstants.Fetched
        };
    }
}
