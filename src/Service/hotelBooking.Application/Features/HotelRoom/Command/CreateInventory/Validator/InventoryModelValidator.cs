using FluentValidation;

namespace hotelBooking.Application.Features.HotelRoom.Command.CreateInventory.Validator
{
    public class InventoryModelValidator<T> : AbstractValidator<T> where T : InventoryCreateModel
    {
        public InventoryModelValidator()
        {
            RuleFor(x => x.HotelBeddingTypeId).NotEqual(new Guid()).WithMessage("Bedding type is required.");

            RuleFor(x => x.HotelRoomTypeId).NotEqual(new Guid()).WithMessage("Room type is required.");

            RuleFor(x => x.HotelDetailsId).NotEqual(new Guid()).WithMessage("Hotel is required.");

            RuleFor(x => x.Name).NotNull().WithMessage("Name is required.")
                .NotEmpty().WithMessage("Name is required.");
        }
    }

    public class InventoryCreateModelValidator : InventoryModelValidator<InventoryCreateModel>
    {
        public InventoryCreateModelValidator(){}
    }
}
