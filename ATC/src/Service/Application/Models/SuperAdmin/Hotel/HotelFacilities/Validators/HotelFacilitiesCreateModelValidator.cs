using FluentValidation;

namespace Application.Models.SuperAdmin.Hotel.HotelFacilities.Validators
{
    public class HotelFacilitiesCreateModelValidator : AbstractValidator<HotelFacilitiesCreateModel>
    {
        public HotelFacilitiesCreateModelValidator()
        {
        }
    }
    public class HotelFacilitiesCreateListModelValidator : AbstractValidator<HotelFacilitiesCreateListModel>
    {
        public HotelFacilitiesCreateListModelValidator()
        {
            RuleForEach(x => x.FacilitiesList).SetValidator(new HotelFacilitiesCreateModelValidator());
        }
    }
}
