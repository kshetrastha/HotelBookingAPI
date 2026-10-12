using MediatR;
using hotelBooking.Domain.Entities;
using hotelBooking.Domain.Entities.UserDetails.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.Users.Queries.GetUserList
{
    public class GetUserListQuery :IRequest<List<UserDetailsDtos>>
    {
        public GetUserListQuery() { }

    }
}
