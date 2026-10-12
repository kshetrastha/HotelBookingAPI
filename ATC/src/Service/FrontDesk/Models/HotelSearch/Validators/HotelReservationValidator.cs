using FluentValidation;
using FrontDesk.Interface.Common;

namespace FrontDesk.Models.HotelSearch.Validators;

public class HotelReservationValidator : AbstractValidator<HotelReservationModel>
{
    public HotelReservationValidator(IUtilitiesService utilities)
    {
        RuleFor(x => x.CheckInDate)
            .NotNull()
            .WithMessage("Check-in date is required.")
            .GreaterThan(DateOnly.FromDateTime(DateTime.Now.AddDays(-1)))
            .WithMessage("Check-in date must be in the future.");
        RuleFor(x => x.CheckOutDate)
            .NotNull()
            .WithMessage("Check-out date is required.")
            .GreaterThan(x => x.CheckInDate)
            .WithMessage("Check-out date must be greater than check-in date.");
        RuleFor(x => x.HotelDetailsId)
            .NotEmpty()
            .WithMessage("Hotel details ID is required.");
        RuleFor(x => x.Room)
            .GreaterThan(0)
            .WithMessage("Room count must be greater than 0.");
        RuleFor(x => x.ContactPerson)
            .NotNull()
            .SetValidator(new ContactPersonDetailValidator(utilities));
    }
}
