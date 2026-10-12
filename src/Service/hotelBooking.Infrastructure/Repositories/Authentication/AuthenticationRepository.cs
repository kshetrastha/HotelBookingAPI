using hotelBooking.Application.Common.Helper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Authentication;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Contracts.Persistence.UserDetails;
using hotelBooking.Application.Exceptions;
using hotelBooking.Application.Models.Authentication;
using hotelBooking.Application.Models.Users;
using hotelBooking.Domain.Entities;
using hotelBooking.Domain.Entities.UserDetails.DatabaseModel;
using hotelBooking.Domain.Entities.UserDetails.DataTransferObjects;
using hotelBooking.Shared.Authorization;
using hotelBooking.Shared.Enumerations;
using hotelBooking.Shared.Extensions;
using hotelBooking.Shared.ResponseMessage;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace hotelBooking.Infrastructure.Repositories.Authentication
{
    public class AuthenticationRepository : IAuthenticationRepository
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly IConfiguration _configuration;
        private readonly IRepositoryManager _repository;
        private readonly JwtSettings _jwtSettings;
        private readonly IApplicationRefreshTokenRepository _applicationRefreshTokenRepository;

        public AuthenticationRepository(UserManager<ApplicationUser> userManager, IOptions<JwtSettings> jwtSettings,
            RoleManager<ApplicationRole> roleManager, IConfiguration configuration, IRepositoryManager repository, IApplicationRefreshTokenRepository applicationRefreshTokenRepository)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _jwtSettings = jwtSettings.Value;
            _configuration = configuration;
            _repository = repository;
            _applicationRefreshTokenRepository = applicationRefreshTokenRepository;
        }

        public async Task<ResponseModel<TokenResponseModel>> GenerateTokenAsync(LoginModel model)
        {
            ApplicationUser user;
            user = await _userManager.FindByNameAsync(model.UserName.Trim().Normalize());
            if (user is null)
                user = await _userManager.FindByEmailAsync(model.UserName.Trim().Normalize());
            if (user is null)
                throw new NotFoundException(MessageConstants.UserInvalidError);

            if (!model.IsFromAdmin && user.UserType != UserType.Client)
                throw new UnauthorizedAccessException("Unauthorized Access");

            if (!model.IsFromAdmin && (user.UserType == UserType.Admin || user.UserType == UserType.Hotel))
                throw new UnauthorizedAccessException("Unauthorized Access");

            if (!await _userManager.CheckPasswordAsync(user, model.Password))
                throw new NotFoundException(MessageConstants.UserInvalidError);

            return await GenerateTokens(user);
        }

        public async Task<ResponseModel<string>> CreateAsync(UserRegisterModel request, string origin)
        {
            ApplicationUser? Existing = await _userManager.FindByEmailAsync(request.Email);
            if (Existing != null)
            {
                return new ResponseModel<string>
                {
                    Message = "User with same email Already Exists. Try another email",
                    Succeeded = false
                };
            }

            var user = new ApplicationUser
            {
                Email = request.Email,
                FirstName = request.FirstName,
                MiddleName = request.MiddleName,
                LastName = request.LastName,
                Organization = request.Organization,
                UserName = request.UserName,
                PhoneNumber = request.PhoneNumber,
                IsActive = true,
                UserType = request.UserType,
                IsAcceptExclusiveEmail = request.IsAcceptExclusiveEmail,
                Status = Status.Inactive
            };
            var result = await _userManager.CreateAsync(user, request.Password);
            if (!result.Succeeded)
                return new ResponseModel<string>
                {
                    Message = result.Errors.FirstOrDefault()?.Description??"Error creating User",
                    Succeeded = false
                };
            var userDetail = await _userManager.FindByNameAsync(user.UserName);
            return new ResponseModel<string>()
            {
                Succeeded = true,
                Message = result.ToString(),
                Data = userDetail?.Id.ToString()
            };
        }

        public async Task<ResponseModel<string>> CreateAsync(UserCreateModel request, string origin)
        {


            var user = new ApplicationUser
            {
                Email = request.Email,
                FirstName = request.FirstName,
                MiddleName = request.MiddleName,
                LastName = request.LastName,
                Organization = request.Organization,
                UserName = request.UserName,
                PhoneNumber = request.PhoneNumber,
                IsActive = true,
                Status = Status.Inactive,
                UserType = request.UserType
            };
            var result = await _userManager.CreateAsync(user, "hotel_mwy@123");
            if (result.Succeeded)
            {

                var userDetail = await _userManager.FindByNameAsync(user.UserName);
                return new ResponseModel<string>()
                {
                    Succeeded = true,
                    Message = result.ToString(),
                    Data = userDetail?.Id.ToString()
                };
            }

            return new ResponseModel<string>()
            {
                Succeeded = false,
                Message = string.Join(", ", result.Errors.Select(e => e.Description)),
            };

        }

        public async Task<ResponseModel<TokenResponseModel>> RefreshTokenAsync(RefreshTokenRequest request)
        {
            var userPrincipal = GetPrincipalFromExpiredToken(request.Token);
            string? userEmail = userPrincipal.GetEmail();
            var refreshToken = await _applicationRefreshTokenRepository.GetRefreshToken(userPrincipal.GetUserId().Trim(), request.RefreshToken);
            var user = await _userManager.FindByEmailAsync(userEmail);
            if (user is null)
                throw new InvalidTokenException(407, "Authentication failed");

            if (refreshToken.RefreshToken != request.RefreshToken || refreshToken.ExpireDate <= DateTime.UtcNow)
                throw new InvalidTokenException(407, "Invalid Refresh token");

            var refreshTokenData = await GenerateTokensAndUpdateUser(user, request, refreshToken.Token);
            return new ResponseModel<TokenResponseModel>() { Succeeded = true, Data = refreshTokenData };
        }

        private async Task<TokenResponseModel> GenerateTokensAndUpdateUser(ApplicationUser user, RefreshTokenRequest refreshToken, string tokenid)
        {
            var tokenModel = new ApplicationRefreshToken();
            var assignedHotels = await _repository.userHotelRepository.GetAssignedHotel(Guid.Parse(user.Id));
            var userDetail = await _repository.userDetailsRepository.GetUserDetailByIdAsync(Guid.Parse(user.Id));
            string token = GenerateJwt(user, assignedHotels, userDetail);
            tokenModel.UserId = user.Id;
            tokenModel.RefreshToken = user.RefreshToken = GenerateRefreshToken();
            tokenModel.ExpireDate = user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationInDays);
            tokenModel.Jwtid = token;
            _applicationRefreshTokenRepository.UpdateToken(tokenModel, tokenid);
            return await TokenResponseData(user, token, assignedHotels, userDetail);
        }

        private ClaimsPrincipal GetPrincipalFromExpiredToken(string token)
        {
            if (string.IsNullOrEmpty(_jwtSettings.Key))
            {
                throw new InvalidOperationException("No Key defined in JwtSettings config.");
            }

            var tokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key)),
                ValidateIssuer = false,
                ValidateAudience = false,
                ClockSkew = TimeSpan.Zero,
                ValidateLifetime = false
            };
            var tokenHandler = new JwtSecurityTokenHandler();
            var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out var securityToken);
            if (securityToken is not JwtSecurityToken jwtSecurityToken ||
                !jwtSecurityToken.Header.Alg.Equals(
                    SecurityAlgorithms.HmacSha256,
                    StringComparison.InvariantCultureIgnoreCase))
            {
                throw new InvalidTokenException(407, "Invalid Token");
            }

            return principal;
        }

        private async Task<ResponseModel<TokenResponseModel>> GenerateTokens(ApplicationUser user)
        {
            var tokenModel = new ApplicationRefreshToken();
            var assignedHotels = await _repository.userHotelRepository.GetAssignedHotel(Guid.Parse(user.Id));
            var userDetail = await _repository.userDetailsRepository.GetUserDetailByIdAsync(Guid.Parse(user.Id));
            string token = GenerateJwt(user, assignedHotels, userDetail);
            tokenModel.UserId = user.Id;
            tokenModel.Token = Guid.NewGuid().ToString("N");
            tokenModel.RefreshToken = user.RefreshToken = GenerateRefreshToken();
            tokenModel.ExpireDate = user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationInDays);
            tokenModel.Jwtid = token;
            _applicationRefreshTokenRepository.CreateToken(tokenModel);

            var tokenData = await TokenResponseData(user, token, assignedHotels, userDetail);
            return new ResponseModel<TokenResponseModel>() { Succeeded = true, Data = tokenData };
        }

        private async Task<TokenResponseModel> TokenResponseData(ApplicationUser user, string token, List<string> assignedHotels, UserDetail userDetail)
        {
            bool isShowAdminSidebar = false;
            bool isFrontDesk = false;
            var userRoles = await _userManager.GetRolesAsync(user);
            List<string> permissions = new();
            foreach (var role in userRoles)
            {
                var roleDetail = _roleManager.Roles.FirstOrDefault(x => x.Name == role);
                var roleClaims = await _roleManager.GetClaimsAsync(roleDetail);
                permissions.AddRange(roleClaims.Select(x => x.Value));
                isShowAdminSidebar = isShowAdminSidebar ? isShowAdminSidebar : roleDetail.IsShowAdminSidebar;
                isFrontDesk = isFrontDesk ? isFrontDesk : roleDetail.IsFrontDesk;
            }
            return new TokenResponseModel(token, user.RefreshToken, user.RefreshTokenExpiryTime,
                 DateTime.UtcNow.AddMinutes(_jwtSettings.TokenExpirationInMinutes), user.Id, user.UserName, user.IsSuperAdmin, user.UserType,
                 string.Join(',', userRoles), permissions, assignedHotels, isShowAdminSidebar, isFrontDesk, userDetail.LoyaltyPoint);
        }

        private string GenerateRefreshToken()
        {
            byte[] randomNumber = new byte[32];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }

        private string GenerateJwt(ApplicationUser user, List<string> assignedHotels, UserDetail userDetail) =>
          GenerateEncryptedToken(GetSigningCredentials(), GetClaims(user, assignedHotels, userDetail));

        private string GenerateEncryptedToken(SigningCredentials signingCredentials, IEnumerable<Claim> claims)
        {
            var token = new JwtSecurityToken(
               claims: claims,
               expires: DateTime.UtcNow.AddMinutes(_jwtSettings.TokenExpirationInMinutes),
               signingCredentials: signingCredentials);
            var tokenHandler = new JwtSecurityTokenHandler();
            return tokenHandler.WriteToken(token);
        }

        private IEnumerable<Claim> GetClaims(ApplicationUser user, List<string> assignedHotels, UserDetail userDetail)
        {
            return new List<Claim>
            {
                    new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new(ClaimTypes.Email, user.Email),
                    new(ClaimTypes.Name, user.FirstName ?? string.Empty),
                    new(ClaimTypes.Surname, user.LastName?? string.Empty),
                    new(ClaimTypes.MobilePhone, user.PhoneNumber ?? string.Empty),
                    new(ClaimConstants.IsSuperAdmin, user.IsSuperAdmin ? "Y" : "N"),
                    new(ClaimConstants.AssignedHotels, string.Join(',',assignedHotels)),
                    new(ClaimConstants.LoyaltyPoint, userDetail.LoyaltyPoint.ToString()),
            };
        }

        private SigningCredentials GetSigningCredentials()
        {
            if (string.IsNullOrEmpty(_jwtSettings.Key))
                throw new InvalidOperationException("No Key defined in JwtSettings config.");
            byte[] secret = Encoding.UTF8.GetBytes(_jwtSettings.Key);
            return new SigningCredentials(new SymmetricSecurityKey(secret), SecurityAlgorithms.HmacSha256);
        }

        public async Task UpdateAsync(UserUpdateModel request, string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            _ = user ?? throw new NotFoundException(MessageConstants.NotFoundExceptionMessage("User"));
            if (request.AspNetUserId.ToString() != userId)
                throw new ForbiddenException();

            user.FirstName = request.FirstName;
            user.MiddleName = request.MiddleName;
            user.LastName = request.LastName;
            user.Email = request.Email;
            user.PhoneNumber = request.PhoneNumber ?? user.PhoneNumber;
            user.Organization = request.Organization ?? user.Organization;
            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
            {
                throw new InternalServerException(500, "Update profile update failed.");
            }
        }

        public async Task UpdateUser(UserUpdateModel request, string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            _ = user ?? throw new NotFoundException(MessageConstants.NotFoundExceptionMessage("User"));
            if (request.AspNetUserId.ToString() != userId)
                throw new ForbiddenException();

            user.FirstName = request.FirstName;
            user.MiddleName = request.MiddleName;
            user.LastName = request.LastName;
            user.Email = request.Email;
            user.PhoneNumber = request.PhoneNumber ?? user.PhoneNumber;
            user.Organization = request.Organization ?? user.Organization;
            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                throw new InternalServerException(500, "Update profile update failed.");
            }
        }

    }
}
