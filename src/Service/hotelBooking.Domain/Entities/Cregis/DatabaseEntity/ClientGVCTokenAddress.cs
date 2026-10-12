using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Domain.Entities.Cregis.DatabaseEntity
{
    [Table("ClientGVCTokenAddress", Schema = "Users")]
    public class ClientGVCTokenAddress : EntityBase
    {   

        [Required]
        public string ClientId { get; set; }

        [Required]
        public int ChainId { get; set; }

        [Required]
        [MaxLength(100)]
        public string GvcTokenAddress { get; set; } = null!;
    }
}
