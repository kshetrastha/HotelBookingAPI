using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Domain.Entities.Master.DatabaseModel
{
    [Table("RoomPhoto", Schema = "Master")]
    public class RoomPhoto: MasterEntityBase
    {
    }
}
