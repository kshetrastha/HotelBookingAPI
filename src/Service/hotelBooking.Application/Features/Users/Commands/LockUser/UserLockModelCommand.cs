using hotelBooking.Application.Common.Model;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.Users.Commands.LockUser
{
    public class UserLockModelCommand : IRequest<ResponseModel<string>>
    {
        public required string AspNetUserId { get; set; }
        public bool IsLocked { get; set; } = false;
    }
}
