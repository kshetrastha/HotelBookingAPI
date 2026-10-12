using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Transfer.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Transfer.Queries.TransferPriceDetail;
public class TransferPriceDetailQuery : IRequest<ResponseModel<TransferPriceDetailDto>>
{
    public Guid Id { get; set; }
}

public class TransferPriceDetailQueryHandler : IRequestHandler<TransferPriceDetailQuery, ResponseModel<TransferPriceDetailDto>>
{
    private readonly IRepositoryManager _repository;
    private readonly IMapper _mapper;

    public TransferPriceDetailQueryHandler(IRepositoryManager repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<ResponseModel<TransferPriceDetailDto>> Handle(TransferPriceDetailQuery request, CancellationToken cancellationToken)
    {
        var data = _mapper.Map<TransferPriceDetailDto>(await _repository.transferDetailPriceRepository.Detail(request.Id));
        return new ResponseModel<TransferPriceDetailDto>()
        {
            Succeeded = true,
            Data = data,
            Message = MessageConstants.Fetched
        };
    }
}
