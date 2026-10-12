using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Transfer.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace hotelBooking.Application.Features.Transfer.Queries.TransferCancellationList;
public class TransferCancellationListQuery : IRequest<ResponseModel<List<TransferCancellationDto>>>
{
    public Guid Id { get; set; }
}

public class TransferCancellationListQueryHandler : IRequestHandler<TransferCancellationListQuery, ResponseModel<List<TransferCancellationDto>>>
{
    private readonly IRepositoryManager _repository;

    public TransferCancellationListQueryHandler(IRepositoryManager repository)
    {
        _repository = repository;
    }
    public async Task<ResponseModel<List<TransferCancellationDto>>> Handle(TransferCancellationListQuery request, CancellationToken cancellationToken)
    {
        var data = await _repository.transferCancellationRepository.FindByCondition(x => x.TransferDetailId == request.Id, false)
            .Select(x => new TransferCancellationDto()
            {
                Id = x.Id,
                TransferDetailId = x.TransferDetailId,
                Amount = x.Amount,
                AmountType = x.AmountType,
                ApplyDate = x.ApplyDate,
                DaysAfterBooking = x.DaysAfterBooking,
                DaysBeforeBooking = x.DaysBeforeBooking
            }).ToListAsync(cancellationToken);
        return new ResponseModel<List<TransferCancellationDto>>()
        {
            Data = data,
            Succeeded = true,
            Message = MessageConstants.Fetched
        };
    }
}
