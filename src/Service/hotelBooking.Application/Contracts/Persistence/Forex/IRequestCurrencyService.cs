using hotelBooking.Shared.Currency;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Contracts.Persistence.Forex
{
    public interface IRequestCurrencyService
    {
        RequestCurrencyContext Current { get; }

        Task InitializeAsync(string? currency);

        Task<decimal> ConvertToCurrent(string FromCurrency, decimal? amount);
        decimal ConvertBack(decimal Amount);
    }
}
