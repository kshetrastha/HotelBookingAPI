using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Forex.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Forex.Queries.CurrencyRateDetail;

public class CurrencyRateDetailQuery : IRequest<ResponseModel<CurrencyRateDto>>
{
    public Guid Id { get; set; }
}

public class CurrencyRateDetailQueryHandler : IRequestHandler<CurrencyRateDetailQuery, ResponseModel<CurrencyRateDto>>
{
    private readonly IRepositoryManager _repository;
    private readonly IMapper _mapper;

    public CurrencyRateDetailQueryHandler(IRepositoryManager repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<ResponseModel<CurrencyRateDto>> Handle(CurrencyRateDetailQuery request, CancellationToken cancellationToken)
    {
        var currencyRate = await _repository.currencyRateRepository.GetById(request.Id, false);
        if (currencyRate == null)
        {
            return new ResponseModel<CurrencyRateDto>
            {
                Succeeded = false,
                Message = MessageConstants.NotFoundExceptionMessage("Currency rate")
            };
        }

        return new ResponseModel<CurrencyRateDto>
        {
            Succeeded = true,
            Data = _mapper.Map<CurrencyRateDto>(currencyRate),
            Message = MessageConstants.Fetched
        };
    }
}
