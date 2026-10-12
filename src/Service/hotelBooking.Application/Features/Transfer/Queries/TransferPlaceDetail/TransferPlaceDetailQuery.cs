using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Transfer.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Transfer.Queries.TransferPlaceDetail;
public class TransferPlaceDetailQuery : IRequest<ResponseModel<TransferPlaceDto>>
{
    public Guid Id { get; set; }
}

public class TransferPlaceDetailQueryHandler : IRequestHandler<TransferPlaceDetailQuery, ResponseModel<TransferPlaceDto>>
{
    private readonly IRepositoryManager _repository;
    private readonly IMapper _mapper;
    public TransferPlaceDetailQueryHandler(IRepositoryManager repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }
    public async Task<ResponseModel<TransferPlaceDto>> Handle(TransferPlaceDetailQuery request, CancellationToken cancellationToken)
    {
        var data = await _repository.transferPlaceRepository.Detail(request.Id);
        return new ResponseModel<TransferPlaceDto>()
        {
            Succeeded = true,
            Data = data
        };
    }
}