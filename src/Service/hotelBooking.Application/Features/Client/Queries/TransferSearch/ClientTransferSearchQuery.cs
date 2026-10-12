using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Client.Queries.TransferSearch.Dto;
using hotelBooking.Domain.Common.Client;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Client.Queries.TransferSearch;
public class ClientTransferSearchQuery : BasicSearchModel, IRequest<ResponseModel<TransferSearchPaginationDto>>
{
    public int PageNum { get; set; } = 1;
    public string? Origin { get; set; }
    public Guid From { get; set; }
    public Guid To { get; set; }
    public TimeOnly CheckInTime { get; set; }
}

public class ClientTransferSearchQueryHandler : IRequestHandler<ClientTransferSearchQuery, ResponseModel<TransferSearchPaginationDto>>
{
    private readonly IRepositoryManager _repository;

    public ClientTransferSearchQueryHandler(IRepositoryManager repository)
    {
        _repository = repository;
    }

    public async Task<ResponseModel<TransferSearchPaginationDto>> Handle(ClientTransferSearchQuery request, CancellationToken cancellationToken)
    {
        TransferSearchPaginationDto data = new();
        var idList = await _repository.transferDetailRepository.Search(request);
        if (idList != null && idList.Any())
            data = await _repository.transferDetailRepository.SearchDeail(request, idList);
        return new ResponseModel<TransferSearchPaginationDto>()
        {
            Succeeded = true,
            Data= data,
            Message = MessageConstants.Fetched
        };
    }
}
