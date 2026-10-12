using FluentValidation;

namespace hotelBooking.Application.Features.HotelRoom.Command.CreateInventory.Validator
{
    public class CreateInventoryCommandValidator : AbstractValidator<CreateInventoryCommand>
    {
        public CreateInventoryCommandValidator()
        {
            RuleForEach(x => x.InventoryList).SetValidator(new InventoryCreateModelValidator());
        }
    }
}
