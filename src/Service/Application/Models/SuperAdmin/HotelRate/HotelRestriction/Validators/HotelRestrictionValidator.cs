using FluentValidation;

namespace Application.Models.SuperAdmin.HotelRate.HotelRestriction.Validators
{
    public class HotelRestrictionValidator<T> : AbstractValidator<T> where T : HotelRestrictionCreateModel
    {
        public HotelRestrictionValidator()
        {
            RuleFor(p => p.Name)
         .NotNull().WithMessage("Name is required.");

            RuleFor(p => p.SelectedDays)
                .NotEmpty().WithMessage("Days is required.");

            RuleFor(p => p.StartDate)
                .NotEmpty().WithMessage("Start date is required.")
                .GreaterThan(new DateOnly(DateTime.Now.Year - 1, 1, 1)).WithMessage($"Year {DateTime.Now.Year} is already ended.");

            RuleFor(p => p.EndDate)
                .NotEmpty().WithMessage("End date is required.")
                .GreaterThan(p => p.StartDate).WithMessage("Must be greater than start date.");
        }
    }
    public class HotelRestrictionCreateModalValidator : HotelRestrictionValidator<HotelRestrictionCreateModel>
    {
        public HotelRestrictionCreateModalValidator()
        {
            RuleFor(p => p.HotelRoomTypeIds)
               .NotEmpty().WithMessage("Hotel RoomType Type is required.");
        }
    }
    public class HotelRestrictionUpdateModalValidator : HotelRestrictionValidator<UpdateHotelRestrictionModel>
    {
        public HotelRestrictionUpdateModalValidator()
        {

            RuleFor(p => p.HotelRoomTypeId)
               .NotEmpty().WithMessage("Hotel RoomType Type is required.");
        }
    }
    public class HotelRestrictionUpdateListModalValidator : HotelRestrictionValidator<UpdateRestrictionListModel>
    {
        public HotelRestrictionUpdateListModalValidator()
        {
            RuleFor(p => p.HotelRoomTypeIds)
                   .NotEmpty().WithMessage("Hotel RoomType Type is required.");

            RuleFor(p => p.Name)
              .NotNull()
              .OverridePropertyName("data.Name")
              .WithName("Name")
              .WithMessage("Name is required.");
        }
    }
}
