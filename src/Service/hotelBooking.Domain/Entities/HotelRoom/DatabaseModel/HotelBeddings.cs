using hotelBooking.Domain.Entities.Hotel.DatbaseModel;
using hotelBooking.Domain.Entities.Master.DatabaseModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.HotelRoom.DatabaseModel
{
    [Table("HotelBeddings", Schema = "Hotel")]
    public class HotelBeddings : EntityBase
    {
        public bool IsProvided { get; set; }

        [ForeignKey("BeddingTypeId")]
        public BeddingType BeddingType { get; set; }
        public Guid BeddingTypeId { get; set; }

        [ForeignKey("HotelDetailsId")]
        public HotelDetails HotelDetails { get; set; }
        public Guid HotelDetailsId { get; set; }
    }
}
