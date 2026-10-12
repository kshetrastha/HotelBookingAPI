using hotelBooking.Application.Common.Model;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.Users.Commands.ChangePassword
{
    public class ChangePasswordCommand : IRequest<ResponseModel<string>>
    {
        public string Id { get; set; } = null!;
        public string Password { get; set; } = null!;
    }
}
