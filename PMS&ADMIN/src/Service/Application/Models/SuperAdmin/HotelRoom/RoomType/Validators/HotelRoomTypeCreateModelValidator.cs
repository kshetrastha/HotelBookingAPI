using FluentValidation;

namespace Application.Models.SuperAdmin.HotelRoom.RoomType.Validators
{
    public class HotelRoomTypeCreateModelValidator : AbstractValidator<HotelRoomTypeCreateModel>
    {
        public HotelRoomTypeCreateModelValidator()
        {
            RuleFor(p => p.Name).NotEmpty().WithMessage("Name is required.").NotNull().WithMessage("Name is required.");
            RuleFor(p => p.Code).NotEmpty().WithMessage("Code is required.").NotNull().WithMessage("Code is required.");
        }

    }
}
