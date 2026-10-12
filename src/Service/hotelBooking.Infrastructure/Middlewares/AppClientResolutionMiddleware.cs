using hotelBooking.Application.Common.Caching;
using hotelBooking.Application.Contracts.Persistence.AppClients;
using hotelBooking.Infrastructure.Common.AppClients;
using hotelBooking.Infrastructure.Persistence.Configuration;
using hotelBooking.Infrastructure.Persistence.Context;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;

namespace hotelBooking.Infrastructure.Middlewares
{
    public class AppClientResolutionMiddleware : IMiddleware
    {

        private IAppClientContext appClientContext;
        private readonly IOptions<AppClientOptions> _appClient;
        private readonly RepositoryContext _dbContext;
        private readonly ICacheService _cacheService;
        public AppClientResolutionMiddleware(IOptions<AppClientOptions> appClient, IAppClientContext appClientContext, RepositoryContext dbContext, ICacheService cacheService)
        {
            _appClient = appClient;
            this.appClientContext = appClientContext;
            _dbContext = dbContext;
            _cacheService = cacheService;
        }

        public async Task InvokeAsync(HttpContext ctx, RequestDelegate next)
        {
            var origin = ctx.Request.Headers["X-APP-KEY"].FirstOrDefault();
            AppClientResolver resolver = new AppClientResolver(_cacheService, _dbContext);
            var client = await resolver.Resolve(origin);
            if (client == null || client.Id == Guid.Empty)
            {
                await next(ctx);
                return;
            }

            ((AppClientContext)appClientContext).SetClient(client.Id, client.Name);
            await next(ctx);
        }
    }
}
