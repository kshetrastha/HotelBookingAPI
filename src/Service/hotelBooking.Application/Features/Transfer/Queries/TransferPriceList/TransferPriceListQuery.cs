using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Transfer.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Transfer.Queries.TransferPriceList;
public class TransferPriceListQuery : IRequest<ResponseModel<TransferPriceDetailListDto>>
{
    public Guid Id { get; set; }
}

public class TransferPriceListQueryHandler : IRequestHandler<TransferPriceListQuery, ResponseModel<TransferPriceDetailListDto>>
{
    private readonly IRepositoryManager _repository;
    private readonly IMapper _mapper;

    public TransferPriceListQueryHandler(IRepositoryManager repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<ResponseModel<TransferPriceDetailListDto>> Handle(TransferPriceListQuery request, CancellationToken cancellationToken)
    {
        var data = _mapper.Map<List<TransferPriceDetailDto>>(await _repository.transferDetailPriceRepository.List(request.Id));
        return new ResponseModel<TransferPriceDetailListDto>()
        {
            Data = new TransferPriceDetailListDto() { PriceList = data },
            Succeeded = true,
        };
    }
}
