namespace hotelBooking.Application.Contracts.Infrastructure.Common
{
    public interface IEmailTemplateService
    {
        string GenerateEmailTemplate<T>(string templateName, T mailTemplateModel);
    }
}
