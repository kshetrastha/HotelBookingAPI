using hotelBooking.Application.Common.Caching;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Forex;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Forex.Command.DeleteCurrencyRate;

public class DeleteCurrencyRateCommand : IRequest<ResponseModel<string>>
{
    public Guid Id { get; set; }
}

public class DeleteCurrencyRateCommandHandler : IRequestHandler<DeleteCurrencyRateCommand, ResponseModel<string>>
{
    private readonly IRepositoryManager _repository;
    private readonly ICacheService _cacheService;
    private string CacheKey => $"Db_CurrencyRate";
    public DeleteCurrencyRateCommandHandler(IRepositoryManager repository, ICacheService cacheService)
    {
        _repository = repository;
        _cacheService = cacheService;
    }

    public async Task<ResponseModel<string>> Handle(DeleteCurrencyRateCommand request, CancellationToken cancellationToken)
    {
        var data = await _repository.currencyRateRepository.GetById(request.Id, true);
        if (data == null)
        {
            return new ResponseModel<string>
            {
                Succeeded = false,
                Message = MessageConstants.NotFoundExceptionMessage("Currency rate")
            };
        }

        data.IsDeleted = true;
        _repository.currencyRateRepository.Update(data);
        await _repository.SaveAsync();
        await _cacheService.RemoveAsync(CacheKey, cancellationToken);
        var cacheRequest = await _repository.currencyRateRepository.GetAsync(expression: a => a.IsActive && !a.IsDeleted, includes: new List<System.Linq.Expressions.Expression<Func<CurrencyRate, object>>> { a => a.Country });


        await _cacheService.SetAsync(CacheKey, cacheRequest, TimeSpan.FromDays(1));

        return new ResponseModel<string>
        {
            Succeeded = true,
            Message = MessageConstants.Deleted
        };
    }
}
