using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using hotelBooking.Domain.Entities.HotelRoom.DatabaseModel;
using hotelBooking.Domain.Entities.Master.DatabaseModel;

namespace hotelBooking.Domain.Entities.Hotel.DatbaseModel
{
    [Table("HotelDetails", Schema = "Hotel")]
    public class HotelDetails : EntityBase
    {
        [MaxLength(150)]
        public string Name { get; set; } = null!;
        [MaxLength(250)]
        public string? TimeZone { get; set; } = null;
        public int EstablishedYear { get; set; }
        public int? LastRenovationDate { get; set; }
        [MaxLength(50)]
        public string Telephone { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int? Star { get; set; }
        public string? ImportantNotes { get; set; }
        public string? HotelStrength { get; set; }
        public string? Website { get; set; }

        [ForeignKey("HotelChainId")]
        public Guid? HotelChainId { get; set; }
        public virtual HotelChain? HotelChain { get; set; }
        
        [ForeignKey("HotelSubChainId")]
        public Guid? HotelSubChainId { get; set; }
        public virtual HotelSubChain? HotelSubChain { get; set; }

        [ForeignKey("PropertyId")]
        public Guid? PropertyId { get; set; }
        public virtual Property? Property { get; set; }

        public virtual ICollection<HotelAmenities>? HotelAmenities { get; set; }
        public virtual ICollection<HotelContactPerson>? HotelContactPerson { get; set; }
        public virtual ICollection<HotelAddress>? HotelAddress { get; set; }
        public virtual ICollection<BeddingRoomTypeMatrix>? BeddingRoomTypeMatrix { get; set; }
        public virtual ICollection<PopularLandmark>? PopularLandmarks { get; set; }
        public virtual HotelConfiguration? HotelConfiguration { get; set; }
    }
}
