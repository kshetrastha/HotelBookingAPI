using FluentValidation;

namespace hotelBooking.Application.Features.HotelRoom.Command.UpdateHotelRoomType
{
    public class UpdateHotelRoomTypeCommandValidator : AbstractValidator<UpdateHotelRoomTypeCommand>
    {
        public UpdateHotelRoomTypeCommandValidator()
        {
            //RuleForEach(x => x.RoomList).SetValidator(new RoomTypeUpdateDtoValidator());
        }
    }

    public class RoomTypeUpdateDtoValidator : AbstractValidator<RoomTypeUpdateDto>
    {
        public RoomTypeUpdateDtoValidator()
        {
            RuleFor(p => p.Id)
                .NotEqual(new Guid())
                .NotEmpty().WithMessage("{RoomType Id} is required.").NotNull();

            RuleFor(p => p.HotelDetailsId)
                .NotEqual(new Guid())
                .NotEmpty().WithMessage("{Hotel Id} is required.")
                .NotNull();

            RuleFor(p => p.RoomTypeId)
                .NotEqual(new Guid())
                .NotEmpty().WithMessage("{RoomType Id} is required.")
                .NotNull();
        }
    }
}
