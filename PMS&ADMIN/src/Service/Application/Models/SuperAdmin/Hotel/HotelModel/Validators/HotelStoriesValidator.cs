using FluentValidation;

namespace Application.Models.SuperAdmin.Hotel.HotelModel.Validators
{
    public class HotelStoriesValidator<T> : AbstractValidator<T> where T : StoresCreateModel
    {
        public HotelStoriesValidator()
        {
            RuleFor(x => x.FloorNo).NotEmpty().WithMessage("Floor Number required").GreaterThan(0).WithMessage("Value cannot be 0");
            RuleFor(x => x.Name).NotEmpty().WithMessage("Name is required");
        }
    }

    public class StoresCreateModelValidator : HotelStoriesValidator<StoresCreateModel>
    {
        public StoresCreateModelValidator()
        {
        }
    }    
    
    public class StoresUpdateModelValidator : HotelStoriesValidator<StoresUpdateModel>
    {
        public StoresUpdateModelValidator()
        {
        }
    }
    
}
