using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Authentication;
using hotelBooking.Application.Models.Authentication;
using hotelBooking.Application.Contracts.Persistence.Region;
using hotelBooking.Application.Features.Users.Queries.GetLoyaltyPoint;

namespace hotelBooking.API.Controllers.Authorization
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : BaseController
    {
        private readonly IAuthenticationRepository _authenticationRepository;
        private readonly IRegionRepository _regionRepository;
        public AccountController(IAuthenticationRepository authenticationRepository, IRegionRepository regionRepository)
        {
            _authenticationRepository = authenticationRepository;
            _regionRepository = regionRepository;
        }

        [HttpPost("Token")]
        [AllowAnonymous]
        public async Task<ResponseModel<TokenResponseModel>> GetTokenAsync([FromForm] LoginModel model)
        {
            return await _authenticationRepository.GenerateTokenAsync(model);
        }

        [HttpPost("refresh")]
        [AllowAnonymous]
        public Task<ResponseModel<TokenResponseModel>> RefreshAsync(RefreshTokenRequest request)
        {
            return _authenticationRepository.RefreshTokenAsync(request);
        }

        [HttpGet("LoyaltyPoint")]
        public async Task<IActionResult> LoyaltyPoint([FromQuery] Guid userId)
        {
            return Ok(await Mediator.Send(new GetLoyaltyPointQuery() { UserId = userId }));
        }
        //[HttpGet("fetchCountries")]
        //[Authorize]
        //public async Task<ResponseModel<String>> PopulateCountriesData()
        //{
        //    return await _regionRepository.PopulateCountriesData();
        //}
    }
}
