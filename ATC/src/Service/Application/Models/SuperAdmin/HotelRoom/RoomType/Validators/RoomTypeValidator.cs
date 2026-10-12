using FluentValidation;

namespace Application.Models.SuperAdmin.HotelRoom.RoomType.Validators
{
    public class RoomTypeDtoValidator : AbstractValidator<RoomTypeDto>
    {
        public RoomTypeDtoValidator()
        {
        }
    }

    public class RoomTypeModelValidator : AbstractValidator<RoomTypeModel>
    {
        public RoomTypeModelValidator()
        {
            //RuleForEach(x => x.RoomList).SetValidator(new RoomTypeDtoValidator());
        }
    }
}
