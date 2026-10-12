using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Domain.Entities.Master.DatabaseModel
{
    [Table("RestrictionType", Schema = "Master")]

    public class RestrictionType :MasterEntityBase
    {
    }
}
