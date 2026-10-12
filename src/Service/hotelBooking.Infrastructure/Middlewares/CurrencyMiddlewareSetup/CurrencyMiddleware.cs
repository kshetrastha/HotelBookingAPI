using hotelBooking.Application.Contracts.Persistence.Forex;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Infrastructure.Middlewares.CurrencyMiddlewareSetup
{
    public class CurrencyMiddleware
    {
        private readonly RequestDelegate _next;
        public CurrencyMiddleware(RequestDelegate next)
        {
            _next = next;
        }
        public async Task InvokeAsync(
        HttpContext context,
        IRequestCurrencyService requestCurrencyService)
        {
            var currency = context.Request.Headers["X-Currency"].FirstOrDefault();

            await requestCurrencyService.InitializeAsync( currency);

            await _next(context);
        }

    }
}
