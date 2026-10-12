using FluentValidation;

namespace Application.Models.SuperAdmin.Hotel.HotelAddress.Validators
{
    public class HotelAddressCreateModelValidator : AbstractValidator<HotelAddressCreateModel>
    {
        public HotelAddressCreateModelValidator()
        {
            RuleFor(x => x.CountryId)
                .GreaterThan(0).WithMessage("Please select country.");

            RuleFor(x => x.AddressLine1)
                .NotEmpty().WithMessage("Address Line 1 required.");

            RuleFor(x => x.City)
                .NotEmpty().WithMessage("City required.");          
            
            RuleFor(x => x.StateId)
                .GreaterThan(0).WithMessage("Please select state.");            
            
            RuleFor(x => x.Zip)
                .Must(x => x == null || x.Length >= 4).WithMessage("Invalid zip code.");
        }
    }
}
