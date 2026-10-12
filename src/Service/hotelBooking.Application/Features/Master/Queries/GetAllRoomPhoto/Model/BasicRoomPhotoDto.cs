using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.Master.Queries.GetAllRoomPhoto.Model
{
    public class BasicRoomPhotoDto
    {
        public Guid Id { get; set; }
        public required string Name { get; set; }
    }
}
