using FluentValidation;
using System.Text.RegularExpressions;

namespace Application.ServiceExtension.FluentValidation
{
    public static class FluentValidationExtension
    {
        public static IRuleBuilderOptions<T, string?> MatchPhoneNumberRule<T>(this IRuleBuilder<T, string?> ruleBuilder)
        {
            return ruleBuilder.Matches(new Regex(@"\(?\d{3}\)?-? *\d{3}-? *-?\d{4}"));
        }
    }
}
