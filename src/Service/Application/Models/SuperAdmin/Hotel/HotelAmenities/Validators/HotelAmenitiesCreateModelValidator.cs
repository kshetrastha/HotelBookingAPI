using FluentValidation;

namespace Application.Models.SuperAdmin.Hotel.HotelAmenities.Validators
{
    public class HotelAmenitiesCreateModelValidator : AbstractValidator<HotelAmenitiesCreateModel>
    {
        public HotelAmenitiesCreateModelValidator()
        {
        }
    }
    public class HotelAmenitiesCreateListModelValidator : AbstractValidator<HotelAmenitiesCreateListModel>
    {
        public HotelAmenitiesCreateListModelValidator()
        {
            RuleForEach(x => x.AmenitiesList).SetValidator(new HotelAmenitiesCreateModelValidator());
        }
    }
}
