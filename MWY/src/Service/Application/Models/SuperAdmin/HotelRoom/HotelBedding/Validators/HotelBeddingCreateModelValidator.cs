using FluentValidation;

namespace Application.Models.SuperAdmin.HotelRoom.HotelBedding.Validators
{
    public class HotelBeddingCreateModelValidator : AbstractValidator<HotelBeddingCreateModel>
    {
        public HotelBeddingCreateModelValidator()
        {

        }
    }

    public class HotelBeddingCreateListModelValidator : AbstractValidator<HotelBeddingCreateListModel>
    {
        public HotelBeddingCreateListModelValidator()
        {
            RuleForEach(x => x.BeddingList).SetValidator(new HotelBeddingCreateModelValidator());
        }
    }
}
