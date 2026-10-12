using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Transfer.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Client.Queries.TransferSingleDetail;
public class TransferSingleDetailQuery : IRequest<ResponseModel<ClientTransferListModel>>
{
    public Guid Id { get; set; }
    public string? Origin { get; set; }
}

public class TransferSingleDetailQueryHandler : IRequestHandler<TransferSingleDetailQuery, ResponseModel<ClientTransferListModel>>
{
    private readonly IRepositoryManager _repository;

    public TransferSingleDetailQueryHandler(IRepositoryManager repository)
    {
        _repository = repository;
    }

    public async Task<ResponseModel<ClientTransferListModel>> Handle(TransferSingleDetailQuery request, CancellationToken cancellationToken)
    {
        var data = await _repository.transferDetailRepository.SearchDeail(request.Origin, request.Id);
        return new ResponseModel<ClientTransferListModel>()
        {
            Data = data,
            Succeeded = true,
            Message = MessageConstants.Fetched
        };
    }
}
