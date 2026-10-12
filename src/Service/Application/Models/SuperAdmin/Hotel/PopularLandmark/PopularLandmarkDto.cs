using Application.Enum;
using Application.Helpers;

namespace Application.Models.SuperAdmin.Hotel.PopularLandmark
{
    public class PopularLandmarkDto
    {
        public Guid Id { get; set; }
        public Guid HotelDetailId { get; set; }
        public int Type { get; set; }
        public string TypeText
        {
            get
            {
                return ((LandmarkEnum)this.Type).GetDescription();
            }
        }
        public string Name { get; set; }
        public double Distance { get; set; } //---> always in KM
    }
}
