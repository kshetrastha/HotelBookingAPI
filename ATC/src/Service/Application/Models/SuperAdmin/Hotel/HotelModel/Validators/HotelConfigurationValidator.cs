using FluentValidation;

namespace Application.Models.SuperAdmin.Hotel.HotelModel.Validators
{
    public class HotelConfigurationValidator<T> : AbstractValidator<T> where T : HotelConfigurationModel
    {
        public HotelConfigurationValidator()
        {
            RuleFor(x => x.TotalStories)
                .NotNull().WithMessage("Total Stories is required.")
                .GreaterThan(0).WithMessage("Value cannot be 0.");

            RuleFor(x => x.HotelCurrency).NotEmpty().WithMessage("Currency is required.");

            RuleFor(x => x.InfantAge).GreaterThan(0).When(x => x.InfantAge.HasValue).WithMessage("Value cannot be 0.");

            RuleFor(x => x.ChildAge).GreaterThan(0).When(x => x.ChildAge.HasValue).WithMessage("Value cannot be 0.");

            RuleFor(x => x.GroupNumber).GreaterThan(0).When(x => x.GroupNumber.HasValue).WithMessage("Value cannot be 0.");

        }

    }

    public class HotelConfigurationCreateModelValidator : HotelConfigurationValidator<HotelConfigurationCreateModel>
    {
        public HotelConfigurationCreateModelValidator()
        {
            RuleFor(o => o.ChildConfig).Must(config => !HasOverlappingAges(config)).WithMessage("Cannot have overlapping age.");
            //RuleFor(x => x.HotelStories)
            //    .Must((x, d) => (d != null && x.TotalStories >= d.Count)).WithMessage("Total Stories and stories do not match.")
            //    .Must(x => x.Select(c => c.FloorNo).Distinct().Count() == x.Count).WithMessage("Cannot have same floor number.");

            //RuleForEach(x => x.HotelStories).SetValidator(new StoresCreateModelValidator());
        }
        private bool HasOverlappingAges(List<ChildCreateModel> config)
        {
            if (config == null || config.Count <= 1)
                return false;

            for (int i = 0; i < config.Count - 1; i++)
            {
                for (int j = i + 1; j < config.Count; j++)
                {
                    if ((config[i].FromAge <= config[j].ToAge && config[i].ToAge >= config[j].FromAge) ||
                        (config[j].FromAge <= config[i].ToAge && config[j].ToAge >= config[i].FromAge))
                    {
                        return true;
                    }
                }
            }
            return false;
        }
    }

    public class HotelConfigurationUpdateModelValidator : HotelConfigurationValidator<HotelConfigurationUpdateModel>
    {
        public HotelConfigurationUpdateModelValidator()
        {
            RuleFor(o => o.ChildConfig).Must(config => !HasOverlappingAges(config)).WithMessage("Cannot have overlapping age.");
            //RuleFor(x => x.HotelStories)
            //    .Must((x, d) => (d != null && x.TotalStories >= d.Count)).WithMessage("Total Stories and stories do not match.")
            //    .Must(x => x.Select(c => c.FloorNo).Distinct().Count() == x.Count).WithMessage("Cannot have same floor number.");

            //RuleForEach(x => x.HotelStories).SetValidator(new StoresUpdateModelValidator());

        }
        private bool HasOverlappingAges(List<ChildUpdateModel> config)
        {
            if (config == null || config.Count <= 1)
                return false;

            for (int i = 0; i < config.Count - 1; i++)
            {
                for (int j = i + 1; j < config.Count; j++)
                {
                    if ((config[i].FromAge <= config[j].ToAge && config[i].ToAge >= config[j].FromAge) ||
                        (config[j].FromAge <= config[i].ToAge && config[j].ToAge >= config[i].FromAge))
                    {
                        return true;
                    }
                }
            }
            return false;
        }
    }
}
