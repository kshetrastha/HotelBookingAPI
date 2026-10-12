using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Transfer.Queries.TransferZoneList.Dto;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Transfer.Queries.TransferZoneList;
public class TransferZoneListQuery : PaginationModel, IRequest<ResponseModel<TransferZonePaginationDto>>
{
    public string? Keyword { get; set; }
}

public class TransferZoneListQueryHandler : IRequestHandler<TransferZoneListQuery, ResponseModel<TransferZonePaginationDto>>
{
    private readonly IRepositoryManager _repository;
    public TransferZoneListQueryHandler(IRepositoryManager repository)
    {
        _repository = repository;
    }
    public async Task<ResponseModel<TransferZonePaginationDto>> Handle(TransferZoneListQuery request, CancellationToken cancellationToken)
    {
        var data = await _repository.transferZoneRepository.GetList(request);
        return new ResponseModel<TransferZonePaginationDto>
        {
            Succeeded = true,
            Message = MessageConstants.Fetched,
            Data = data
        };
    }
}