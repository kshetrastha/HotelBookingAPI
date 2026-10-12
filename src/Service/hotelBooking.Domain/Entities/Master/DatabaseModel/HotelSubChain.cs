using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Master.DatabaseModel
{
    [Table("HotelSubChain", Schema = "Master")]
    public class HotelSubChain : MasterEntityBase
    {
        [ForeignKey("HotelChainId")]
        public Guid? HotelChainId { get; set; }
        public virtual HotelChain? HotelChain { get; set; }
    }
}
