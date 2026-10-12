using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Forex.Queries.CurrencyRateList.Dto;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Forex.Queries.CurrencyRateList;

public class CurrencyRateListQuery : PaginationModel, IRequest<ResponseModel<CurrencyRatePaginationDto>>
{
    public string? Keyword { get; set; }
}

public class CurrencyRateListQueryHandler : IRequestHandler<CurrencyRateListQuery, ResponseModel<CurrencyRatePaginationDto>>
{
    private readonly IRepositoryManager _repository;

    public CurrencyRateListQueryHandler(IRepositoryManager repository)
    {
        _repository = repository;
    }

    public async Task<ResponseModel<CurrencyRatePaginationDto>> Handle(CurrencyRateListQuery request, CancellationToken cancellationToken)
    {
        return new ResponseModel<CurrencyRatePaginationDto>
        {
            Succeeded = true,
            Message = MessageConstants.Fetched,
            Data = await _repository.currencyRateRepository.GetList(request)
        };
    }
}
