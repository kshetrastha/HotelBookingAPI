using AutoMapper;
using hotelBooking.Application.Common.Caching;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Forex;
using hotelBooking.Domain.Entities.Forex.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace hotelBooking.Application.Features.Forex.Command.CreateCurrencyRate;

public class CreateCurrencyRateCommand : CurrencyRateCreateModel, IRequest<ResponseModel<string>>
{
}

public class CreateCurrencyRateCommandHandler : IRequestHandler<CreateCurrencyRateCommand, ResponseModel<string>>
{
    private readonly IRepositoryManager _repository;
    private readonly IMapper _mapper;
    private readonly ICacheService _cacheService;
    private string CacheKey => $"Db_CurrencyRate";

    public CreateCurrencyRateCommandHandler(IRepositoryManager repository, IMapper mapper, ICacheService cacheService)
    {
        _repository = repository;
        _mapper = mapper;
        _cacheService = cacheService;
    }

    public async Task<ResponseModel<string>> Handle(CreateCurrencyRateCommand request, CancellationToken cancellationToken)
    {
        var data = _mapper.Map<CurrencyRate>(request);
        _repository.currencyRateRepository.Create(data);
        await _repository.SaveAsync();
         await _cacheService.RemoveAsync(CacheKey,cancellationToken);
        var cacheRequest = await _repository.currencyRateRepository.GetAsync(expression: a => a.IsActive && !a.IsDeleted, includes: new List<System.Linq.Expressions.Expression<Func<CurrencyRate, object>>> { a => a.Country });
            
          
        await _cacheService.SetAsync(CacheKey, cacheRequest, TimeSpan.FromDays(1));
        return new ResponseModel<string>
        {
            Succeeded = true,
            Data = data.Id.ToString(),
            Message = MessageConstants.CreatedSuccess("Currency rate")
        };
    }
}
