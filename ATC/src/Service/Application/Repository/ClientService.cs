using Application.Constants;
using Application.Exceptions;
using Application.Interface;
using Application.Models.Account;
using Application.Models.AppSetting;
using Application.Models.Common;
using Application.Models.SuperAdmin.Hotel.HotelModel;
using Application.ServiceExtension;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using RestSharp;
using RestSharp.Serializers.NewtonsoftJson;
using System.Net;
using System.Security.Claims;

namespace Application.Repository
{
    public class ClientService : IClientService
    {
        private readonly APISettings _options;
        protected IRestClient Client;
        protected IHttpContextAccessor _httpContextAccessor;

        public ClientService(IHttpContextAccessor httpContextAccessor, IOptions<APISettings> options)
        {
            _options = options.Value;
            var Options = new RestClientOptions(_options.BaseURL)
            {
                ThrowOnAnyError = true,
                MaxTimeout = Timeout.Infinite,
            };
            Client = new RestClient(Options, configureSerialization: s => s.UseNewtonsoftJson());
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<T> GetAsync<T>(string endpoint)
        {
            ResponseModel<dynamic> data = new();
            try
            {
                //await Renewtoken();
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
                throw new CustomServerException(errorModel.Detail);
            }

            return JsonConvert.DeserializeObject<T>(JsonConvert.SerializeObject(data)); ;
        }

        public async Task<T> DeleteAsync<T>(string endpoint)
        {
            ResponseModel<dynamic> data = new();
            try
            {
                //await Renewtoken();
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
                throw new CustomServerException(errorModel.Detail);
            }

            return JsonConvert.DeserializeObject<T>(JsonConvert.SerializeObject(data));
        }

        public async Task<T> PostAsync<T>(string endpoint, object model)
        {
            ResponseModel<dynamic> data = new();
            try
            {
                //await Renewtoken();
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
            catch (Exception)
            {
                throw new Exception("Internal server error. Please try again later!");
            }
            if (!data.Succeeded && string.IsNullOrWhiteSpace(data.Message))
            {
                var errorModel = JsonConvert.DeserializeObject<ErrorResult>(JsonConvert.SerializeObject(data.Data));
                throw new CustomServerException(errorModel.Detail);
            }

            return JsonConvert.DeserializeObject<T>(JsonConvert.SerializeObject(data));
        }

        public async Task<T> PostAsync<T>(string endpoint, FileUploadModel model)
        {
            ResponseModel<dynamic> data = new();
            try
            {
                //await Renewtoken();
                var request = new RestRequest(endpoint)
                    .AddHeader("Authorization", $"Bearer {_httpContextAccessor.HttpContext.User.GetBearerToken()}");
                request.AddHeader("Content-Type", "multipart/form-data");
                request.AlwaysMultipartFormData = true;

                foreach (var file in model.Files)
                {
                    // Convert IFormFile to byte array
                    byte[] fileBytes;
                    using (var ms = new MemoryStream())
                    {
                        file.CopyTo(ms);
                        fileBytes = ms.ToArray();
                    }

                    // Add file as a parameter to the request
                    request.AddFile("Files", fileBytes, file.FileName);
                }
                request.AddParameter("FileLocation", model.FileLocation);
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
            if (!data.Succeeded && string.IsNullOrWhiteSpace(data.Message))
            {
                var errorModel = JsonConvert.DeserializeObject<ErrorResult>(JsonConvert.SerializeObject(data.Data));
                throw new CustomServerException(errorModel.Detail);
            }

            return JsonConvert.DeserializeObject<T>(JsonConvert.SerializeObject(data));
        }

        public async Task<Guid> SingleUpload(SingleFileUploadModel model)
        {
            ResponseModel<Guid> data = new();
            try
            {
                //await Renewtoken();
                var request = new RestRequest("Media/UploadSingle")
                    .AddHeader("Authorization", $"Bearer {_httpContextAccessor.HttpContext.User.GetBearerToken()}");
                request.AddHeader("Content-Type", "multipart/form-data");
                request.AlwaysMultipartFormData = true;

                // Convert IFormFile to byte array
                byte[] fileBytes;
                using (var ms = new MemoryStream())
                {
                    model.File.CopyTo(ms);
                    fileBytes = ms.ToArray();
                }
                // Add file as a parameter to the request
                request.AddFile("File", fileBytes, model.File.FileName);
                request.AddParameter("FileLocation", model.FileLocation);

                data = await Client.PostAsync<ResponseModel<Guid>>(request);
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
                throw new CustomServerException(errorModel.Detail);
            }
            return data.Data;
        }

        public async Task<T> PutAsync<T>(string endpoint, object model)
        {
            ResponseModel<dynamic> data = new();
            try
            {
                //await Renewtoken();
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
                new(ClaimConstants.IsSuperAdmin, value: tokenModel.IsSuperAdmin ? "Y" :"N"),
                new(ClaimConstants.UserType, value: ((int)tokenModel.UserType).ToString()),
                new(ClaimConstants.Roles, value: tokenModel.Roles),
                new(ClaimConstants.Permission, value: string.Join(',',tokenModel.Permissions)),
                new(ClaimConstants.AssignedHotels, value: string.Join(',',tokenModel.Hotels)),
                new(ClaimConstants.IsShowAdminSidebar, value: tokenModel.IsShowAdminSidebar ?"Y" :"N"),
                new(ClaimConstants.IsFrontDesk, value: tokenModel.IsFrontDesk ?"Y" :"N")
            };
            return claims;
        }

        #endregion
    }
}