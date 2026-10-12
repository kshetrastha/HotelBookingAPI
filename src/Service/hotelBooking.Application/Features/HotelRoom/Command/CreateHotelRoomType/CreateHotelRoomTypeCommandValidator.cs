using FluentValidation;

namespace hotelBooking.Application.Features.HotelRoom.Command.CreateHotelRoomType
{
    public class CreateHotelRoomTypeCommandValidator : AbstractValidator<CreateHotelRoomTypeCommand>
    {
        public CreateHotelRoomTypeCommandValidator()
        {
            RuleFor(p => p.HotelDetailsId)
                .NotEqual(new Guid())
                .NotEmpty().WithMessage("{Hotel Id} is required.")
                .NotNull();            
            
            //RuleFor(p => p.RoomTypeId)
            //    .NotEqual(new Guid())
            //    .NotEmpty().WithMessage("{RoomType Id} is required.")
            //    .NotNull();

            //RuleFor(p => p.RoomNumber)
            //    .NotEqual(0)
            //    .NotEmpty().WithMessage("{RoomNumber} is required.");

            //RuleFor(p => p.AvailableRooms)
            //    .NotEqual(0)
            //    .NotEmpty().WithMessage("{AvailableRooms} is required.");
        }
    }
}
