using FluentValidation;

namespace Application.Models.SuperAdmin.HotelRate.Cancellation.Validators
{
    public class HotelCancellationUpdateModelValidator: AbstractValidator<HotelCancellationUpdateModel>
    {
        public HotelCancellationUpdateModelValidator()
        {

            RuleFor(p => p.Name)
                .NotEmpty().WithMessage("Name is required.");


            RuleFor(p => p.SelectedDays)
                .NotEmpty().WithMessage("Days is required.");

            RuleFor(p => p.NoticeType)
                .NotEmpty().WithMessage("Notice Type is required.");

            RuleFor(p => p.NoticeValue)
                .NotEmpty().WithMessage("Notice Value Type is required.");

            RuleFor(p => p.PenaltyType)
                .NotEmpty().WithMessage("Penalty Type Type is required.");

            RuleFor(p => p.CancellationPolicyId)
                .NotEmpty().WithMessage("Cancellation Policy Type is required.");

            RuleFor(p => p.HotelRoomTypeId)
                .NotEmpty().WithMessage("Hotel RoomType Type is required.");

            RuleFor(p => p.StartDate)
                .NotEmpty().WithMessage("Start date is required.")
                .GreaterThan(new DateOnly(DateTime.Now.Year - 1, 1, 1)).WithMessage($"Year {DateTime.Now.Year} is already ended.");

            RuleFor(p => p.EndDate)
                .NotEmpty().WithMessage("End date is required.")
                .GreaterThan(p => p.StartDate).WithMessage("Must be greater than start date.");
        }

    }
}
