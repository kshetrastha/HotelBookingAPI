using hotelBooking.Application.Common.Caching;
using hotelBooking.Application.Contracts.Persistence.Forex;
using hotelBooking.Domain.Entities.Forex;
using hotelBooking.Domain.Entities.Forex.DataTransferObjects;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Shared.Currency;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Infrastructure.Repositories.Forex
{
    public class RequestCurrencyService : IRequestCurrencyService
    {
        private readonly RepositoryContext _dbContext;
        private readonly ICacheService _cacheService;
        private string CacheKey => $"Db_CurrencyRate";
        public RequestCurrencyService(ICacheService cacheService, RepositoryContext dbContext)
        {
            _cacheService = cacheService;
            _dbContext = dbContext;
        }

        public RequestCurrencyContext Current { get; private set; } = new();


        public async Task InitializeAsync(string? currency)
        {            

            Current.Currency = string.IsNullOrWhiteSpace(currency)
                ? "MYR"
                : currency.ToUpper();

           
            var cacheRequest = await _cacheService.GetAsync<List<CurrencyRate>?>(CacheKey);
            if (cacheRequest == null || cacheRequest.Count == 0)
            {
                cacheRequest = await _dbContext.CurrencyRate.Include(a => a.Country).AsNoTracking().Where(a => a.IsActive && !a.IsDeleted).ToListAsync(); ;
                await _cacheService.SetAsync(CacheKey, cacheRequest, TimeSpan.FromDays(1));
            }
            var rate = cacheRequest?.FirstOrDefault(x =>
                    x.Currency == Current.Currency);

            Current.Symbol = Current.Currency;
            Current.ConversionRate = rate?.Rate ?? 1;
        }

        public async Task<decimal> ConvertToCurrent(string FromCurrency, decimal? amount)
        {
            var amt = amount ??0;
            if (FromCurrency == Current.Currency) // request and from currency are same
            {
                return (int)Math.Round((amt ), MidpointRounding.AwayFromZero);
            }
            
            var cacheRequest = await _cacheService.GetAsync<List<CurrencyRate>?>(CacheKey);
            var currencyToUSDRate = cacheRequest?.FirstOrDefault(a => a.Currency == FromCurrency); // rate of from currency to USD
            if(currencyToUSDRate != null)
            {
                var TotalInUSD = amt * (currencyToUSDRate.Rate);
                var currentToUSDRate = cacheRequest?.FirstOrDefault(a => a.Currency == Current.Currency);
                var totalinCurrent = TotalInUSD /((currentToUSDRate?.Rate)??1);

                return (int)Math.Round((totalinCurrent), MidpointRounding.AwayFromZero);
            }
            return (int)Math.Round((amt), MidpointRounding.AwayFromZero);
        }

        public decimal ConvertBack(decimal Amount)
        {
            return Math.Round(
                Amount / Current.ConversionRate,
                2);
        }
    }
}
