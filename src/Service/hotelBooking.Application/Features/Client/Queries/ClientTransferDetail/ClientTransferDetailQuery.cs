using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Client.Queries.TransferPriceList;
using hotelBooking.Domain.Common.Client;
using hotelBooking.Domain.Entities.Client.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Client.Queries.ClientTransferDetail;
public class ClientTransferDetailQuery : BasicSearchModel, IRequest<ResponseModel<TransferDetailClientDto>>
{
    public Guid Id { get; set; }
    public Guid From { get; set; }
    public Guid To { get; set; }
    public TimeOnly CheckInTime { get; set; }
}

public class ClientTransferDetailQueryHandler : IRequestHandler<ClientTransferDetailQuery, ResponseModel<TransferDetailClientDto>>
{
    private readonly IRepositoryManager _repository;
    private readonly IMediator _mediator;

    public ClientTransferDetailQueryHandler(IRepositoryManager repository, IMediator mediator)
    {
        _repository = repository;
        _mediator = mediator;
    }

    public async Task<ResponseModel<TransferDetailClientDto>> Handle(ClientTransferDetailQuery request, CancellationToken cancellationToken)
    {
        var data = await _repository.transferDetailRepository.ClientDetail(request);
        data.Price = (await _mediator.Send(new TransferPriceListQuery()
        {
            Adult = request.Adult,
            Child = request.Child,
            Id = request.Id,
            CheckInDate = request.CheckInDate,
        })).Data;
        return new ResponseModel<TransferDetailClientDto>()
        {
            Data = data,
            Succeeded = true,
            Message = MessageConstants.Fetched
        };
    }
}
