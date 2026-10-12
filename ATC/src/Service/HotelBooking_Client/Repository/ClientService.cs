using HotelBooking_Client.Constant;
using HotelBooking_Client.Exceptions;
using HotelBooking_Client.Interface;
using HotelBooking_Client.Models.Account;
using HotelBooking_Client.Models.APISettings;
using HotelBooking_Client.Models.Common;
using HotelBooking_Client.ServiceExtension;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using RestSharp;
using RestSharp.Serializers.NewtonsoftJson;
using System.Net;
using System.Security.Claims;

namespace HotelBooking_Client.Repository
{
    public class ClientService : IClientService
    {
        private readonly APISettingsOptions _options;
        private readonly ApplicationSettings _applicationOptions;
        protected IRestClient Client;
        protected IHttpContextAccessor _httpContextAccessor;

        public ClientService(IHttpContextAccessor httpContextAccessor, IOptions<APISettingsOptions> options, IOptions<ApplicationSettings> appOptions)
        {
            _options = options.Value;
            _applicationOptions = appOptions.Value;
            var Options = new RestClientOptions(_options.BaseURL)
            {
                ThrowOnAnyError = true,
                MaxTimeout = Timeout.Infinite,
            };
            Client = new RestClient(Options, configureSerialization: s => s.UseNewtonsoftJson());
            Client.AddDefaultHeader("X-Currency", _applicationOptions.Currency);
            Client.AddDefaultHeader("X-APP-KEY", _options.APIKey);
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<T> GetAsync<T>(string endpoint)
        {
            ResponseModel<dynamic> data = new();
            try
            {
                var request = new RestRequest(endpoint)
                    .AddHeader("Authorization", $"Bearer {_httpContextAccessor.HttpContext.User.GetBearerToken()}");
                data = await Client.GetAsync<ResponseModel<dynamic>>(request);
            }
            catch (TokenExpiredException ex)
            {
                throw ex;
            }
            catch (Exception)
            {
                throw new Exception("Internal server error. Please try again later!");
            }

            if (!data.Succeeded && string.IsNullOrWhiteSpace(data.Message))
            {
                var errorModel = JsonConvert.DeserializeObject<ErrorResult>(JsonConvert.SerializeObject(data.Data));
                if (errorModel.ErrorCode == 403)
                    throw new TokenExpiredException(errorModel.Detail);
                throw new CustomServerException(errorModel.Detail);
            }

            return JsonConvert.DeserializeObject<T>(JsonConvert.SerializeObject(data)); ;
        }

        public async Task<T> DeleteAsync<T>(string endpoint)
        {
            ResponseModel<dynamic> data = new();
            try
            {
                var request = new RestRequest(endpoint)
                    .AddHeader("Authorization", $"Bearer {_httpContextAccessor.HttpContext.User.GetBearerToken()}");
                data = await Client.DeleteAsync<ResponseModel<dynamic>>(request);
            }
            catch (TokenExpiredException ex)
            {
                throw ex;
            }
            catch (Exception)
            {
                throw new Exception("Internal server error. Please try again later!");
            }
            if (!data.Succeeded && string.IsNullOrWhiteSpace(data.Message))
            {
                var errorModel = JsonConvert.DeserializeObject<ErrorResult>(JsonConvert.SerializeObject(data.Data));
                if (errorModel.ErrorCode == 403)
                    throw new TokenExpiredException(errorModel.Detail);
                throw new CustomServerException(errorModel.Detail);
            }

            return JsonConvert.DeserializeObject<T>(JsonConvert.SerializeObject(data));
        }

        public async Task<T> PostAsync<T>(string endpoint, object model)
        {
            ResponseModel<dynamic> data = new();
            try
            {
                var request = new RestRequest(endpoint)
                    .AddHeader("Content-Type", "application/json")
                    .AddHeader("Authorization", $"Bearer {_httpContextAccessor.HttpContext.User.GetBearerToken()}")
                    .AddJsonBody(model);
                data = await Client.PostAsync<ResponseModel<dynamic>>(request);
            }
            catch (TokenExpiredException ex)
            {
                throw ex;
            }
            catch (Exception ex)
            {
                throw new Exception("Internal server error. Please try again later!");
            }
            if (!data.Succeeded && string.IsNullOrWhiteSpace(data.Message))
            {
                var errorModel = JsonConvert.DeserializeObject<ErrorResult>(JsonConvert.SerializeObject(data.Data));
                if (errorModel.ErrorCode == 403)
                    throw new TokenExpiredException(errorModel.Detail);
                throw new CustomServerException(errorModel.Detail);
            }
            var test = JsonConvert.SerializeObject(data);
            return JsonConvert.DeserializeObject<T>(JsonConvert.SerializeObject(data));
        }


        public async Task<T> PutAsync<T>(string endpoint, object model)
        {
            ResponseModel<dynamic> data = new();
            try
            {
                var request = new RestRequest(endpoint)
                    .AddHeader("Authorization", $"Bearer {_httpContextAccessor.HttpContext.User.GetBearerToken()}")
                    .AddJsonBody(model);
                data = await Client.PutAsync<ResponseModel<dynamic>>(request);
            }
            catch (TokenExpiredException ex)
            {
                throw ex;
            }
            catch (Exception)
            {
                throw new Exception("Internal server error. Please try again later!");
            }
            if (!data.Succeeded && string.IsNullOrWhiteSpace(data.Message))
            {
                var errorModel = JsonConvert.DeserializeObject<ErrorResult>(JsonConvert.SerializeObject(data.Data));
                if (errorModel.ErrorCode == 403)
                    throw new TokenExpiredException(errorModel.Detail);
                throw new CustomServerException(errorModel.Detail);
            }

            return JsonConvert.DeserializeObject<T>(JsonConvert.SerializeObject(data));
        }

        #region Token Data
        public async Task GetTokenAsync(string endpoint, LoginModel model)
        {
            ResponseModel<dynamic> data = new();
            var request = new RestRequest(endpoint)
                .AddHeader("Accept", "text/plain")
                .AddHeader("Content-Type", "multipart/form-data");
            request.AlwaysMultipartFormData = true;
            request.AddParameter("Password", model.Password);
            request.AddParameter("UserName", model.UserName);
            request.AddParameter("RememberMe", model.RememberMe);
            request.AddParameter("IsFromAdmin", model.IsFromAdmin);
            try
            {
                data = await Client.PostAsync<ResponseModel<dynamic>>(request);
            }
            catch (TokenExpiredException ex)
            {
                throw ex;
            }
            catch (Exception)
            {
                throw new Exception("Internal server error. Please try again later!");
            }
            if (!data.Succeeded)
            {
                var errorModel = JsonConvert.DeserializeObject<ErrorResult>(JsonConvert.SerializeObject(data.Data));
                if (errorModel.ErrorCode == 403)
                    throw new TokenExpiredException(errorModel.Detail);
                throw new TokenExpiredException(errorModel.Detail);
            }
            var tokenModel = JsonConvert.DeserializeObject<TokenResponse>(JsonConvert.SerializeObject(data.Data));

            var claimsIdentity = new ClaimsIdentity(GetClaims(tokenModel), CookieAuthenticationDefaults.AuthenticationScheme);
            var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);
            await _httpContextAccessor.HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, claimsPrincipal);
            _httpContextAccessor.HttpContext.User = claimsPrincipal;
        }

        public async Task<ClaimsPrincipal?> Renewtoken(ClaimsPrincipal user)
        {
            var currentTime = DateTime.UtcNow.AddMinutes(3);

            var renewTokenExpirationTime = DateTime.Parse(user.GetRefreshTokenExpiryTime());

            //Refresh token timeout
            if (renewTokenExpirationTime < currentTime)
                return null;

            var tokenExpirationTime = DateTime.Parse(user.GetTokenExpiryTime());

            //Token timeout
            if (currentTime <= tokenExpirationTime)
                return null;

            var request = new RestRequest("Account/refresh")
                            .AddJsonBody(new
                            {
                                token = user.GetBearerToken(),
                                refreshToken = user.GetRefreshToken()
                            });
            var data = await Client.PostAsync<ResponseModel<TokenResponse>>(request);
            if (!data.Succeeded)
            {
                //throw new TokenExpiredException(data.Message);
                await _httpContextAccessor?.HttpContext?.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                _httpContextAccessor?.HttpContext?.Response.Redirect("/Account");
                return null;
            }
            var claims = GetClaims(data.Data);
            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);
            return claimsPrincipal;
        }

        private List<Claim> GetClaims(TokenResponse tokenModel)
        {
            var claims = new List<Claim>()
            {
                new(ClaimTypes.Name, tokenModel.UserName),
                new(ClaimTypes.NameIdentifier, tokenModel.UserId),
                new(ClaimTypes.Hash, tokenModel.Token),
                new(ClaimConstants.RefreshToken, tokenModel.RefreshToken),
                new(ClaimConstants.RefreshTokenExp, tokenModel.RefreshTokenExpiryTime.ToString()),
                new(ClaimConstants.TokenExp, value: tokenModel.TokenExpiryTime.ToString()),
                new(ClaimConstants.UserType, value: ((int)tokenModel.UserType).ToString()),
                new(ClaimConstants.LoyaltyPoint, value: (tokenModel.LoyaltyPoint).ToString()),
            };
            return claims;
        }

        public async Task UpdateLoyaltyPoint(string userId)
        {
            var data = await GetAsync<ResponseModel<string>>($"Account/LoyaltyPoint?userId={userId}");
            var user = _httpContextAccessor.HttpContext?.User;
            if (user?.Identity is ClaimsIdentity identity)
            {
                // Find and remove the old claim
                var oldClaim = identity.FindFirst(ClaimConstants.LoyaltyPoint);
                if (oldClaim != null)
                {
                    identity.RemoveClaim(oldClaim);
                }

                // Add the updated claim
                identity.AddClaim(new Claim(ClaimConstants.LoyaltyPoint, data.Data));

                // Re-sign the user to update the authentication cookie
                await _httpContextAccessor.HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(identity));
            }
        }

        #endregion


    }
}
