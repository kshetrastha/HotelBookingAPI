using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Transfer.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Transfer.Queries.TransferZoneDetail;
public class TransferZoneDetailQuery : IRequest<ResponseModel<TransferZoneDto>>
{
    public Guid Id { get; set; }
}

public class TransferZoneDetailQueryHandler : IRequestHandler<TransferZoneDetailQuery, ResponseModel<TransferZoneDto>>
{
    private readonly IRepositoryManager _repository;
    public TransferZoneDetailQueryHandler(IRepositoryManager repository)
    {
        _repository = repository;
    }

    public async Task<ResponseModel<TransferZoneDto>> Handle(TransferZoneDetailQuery request, CancellationToken cancellationToken)
    {
        var data = await _repository.transferZoneRepository.Detail(request.Id);
        return new ResponseModel<TransferZoneDto>()
        {
            Succeeded = true,
            Data = data
        };
    }
}
