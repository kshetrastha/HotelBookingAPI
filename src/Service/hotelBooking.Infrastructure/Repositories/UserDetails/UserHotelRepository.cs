using Azure.Core;
using hotelBooking.Application.Contracts.Persistence.UserDetails;
using hotelBooking.Application.Features.Users.Commands.AssignHotel;
using hotelBooking.Domain.Entities.UserDetails.DatabaseModel;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Repositories.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace hotelBooking.Infrastructure.Repositories.UserDetails
{
    public class UserHotelRepository : RepositoryBase<UserHotel>, IUserHotelRepository
    {
        RepositoryContext _repositoryContext;
        public UserHotelRepository(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext)
        {
            _repositoryContext = repositoryContext;
        }

        public async Task<List<string>> GetAssignedHotel(Guid userId)
        {
            var data = await FindByCondition(x => x.AspNetUserId == userId, true).ToListAsync();
            return data.Select(x => x.HotelDetailsId.ToString()).ToList();
        }

        public async Task<bool> AssignHotel(AssignHotelCommand request)
        {
            try
            {
                var data = FindByCondition(x => x.AspNetUserId == request.UserId, true).ToList();
                DeleteRange(data);
                List<UserHotel> userHotel = new();
                foreach (var item in request.HotelId)
                {
                    userHotel.Add(new UserHotel()
                    {
                        AspNetUserId = request.UserId,
                        HotelDetailsId = item
                    });
                }
                await AddRangeAsync(userHotel);
                await _repositoryContext.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
    }
}
