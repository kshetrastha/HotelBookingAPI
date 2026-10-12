using hotelBooking.Domain.Common.Email;

namespace hotelBooking.Application.Contracts.Infrastructure.Common
{
    public interface IEmailService
    {
        Task<bool> SendAWSEmailAsync(string to, string subject, string msgBody, List<AttachmentForEmail>? attachment = null, string? Cc = null);
    }
}
