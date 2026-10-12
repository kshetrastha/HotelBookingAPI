using hotelBooking.Application.Contracts.Infrastructure.Common;
using hotelBooking.Domain.Common.Email;
using hotelBooking.Shared.ConfigurationModels;
using Microsoft.Extensions.Options;
using MimeKit;
using System.Net;
using System.Net.Mail;

namespace hotelBooking.Infrastructure.Service.Common
{
    public class EmailService : IEmailService
    {
        private readonly EmailConfigurations _option;
        public EmailService(IOptions<EmailConfigurations> options)
        {
            _option = options.Value;
        }

        public async Task<bool> SendAWSEmailAsync(string to, string subject, string msgBody, List<AttachmentForEmail>? attachment, string? Cc = null)
        {
            try
            {
                if (_option.AWSOTP)
                {
                    try
                    {
                        using (var client = new SmtpClient(_option.AWSSesEmailSetting.Host, _option.AWSSesEmailSetting.MailPort))
                        {
                            client.Credentials = new NetworkCredential(_option.AWSSesEmailSetting.SMTPUserName, _option.AWSSesEmailSetting.SMTPPassword);
                            client.EnableSsl = true;

                            using (var mailMessage = new MailMessage())
                            {
                                mailMessage.From = new MailAddress("info@chariotgds.com", "Malaysia Welcomes You");
                                mailMessage.To.Add(to);
                                mailMessage.CC.Add("vtabs.net@gmail.com");
                                mailMessage.Subject = subject;
                                mailMessage.Body = msgBody;
                                mailMessage.IsBodyHtml = true;
                                if (attachment != null && attachment.Any())
                                {
                                    foreach (var attachmentItem in attachment)
                                    {
                                        using (var pdfSteam = new MemoryStream(attachmentItem.FileBytes))
                                        {
                                            var attachmentForEmail = new Attachment(pdfSteam, attachmentItem.FileName, attachmentItem.FileType);
                                            mailMessage.Attachments.Add(attachmentForEmail);
                                        }
                                    }
                                }
                                await client.SendMailAsync(mailMessage);
                            }
                        }
                        return true;
                    }
                    catch (Exception ex)
                    {
                        return false;
                    }
                }
                else
                {
                    var message = new MimeMessage();
                    message.From.Add(new MailboxAddress(_option.EmailSettings.SenderName, _option.EmailSettings.Sender));
                    message.To.Add(MailboxAddress.Parse(to.Trim()));
                    if (Cc != null && !string.IsNullOrWhiteSpace(Cc))
                        message.Cc.Add(MailboxAddress.Parse(Cc.Trim()));

                    message.Subject = subject;
                    var builder = new BodyBuilder
                    {
                        HtmlBody = msgBody,
                    };
                    if (attachment != null && attachment.Any())
                    {
                        foreach (var attachmentItem in attachment)
                        {
                            builder.Attachments.Add(attachmentItem.FileName, attachmentItem.FileBytes, new ContentType("application", "pdf"));
                        }
                    }
                    message.Body = builder.ToMessageBody();
                    var client = new MailKit.Net.Smtp.SmtpClient();
                    try
                    {
                        await client.ConnectAsync(_option.EmailSettings.MailServer, _option.EmailSettings.MailPort, _option.EmailSettings.EnableSSL);
                        await client.AuthenticateAsync(new NetworkCredential(_option.EmailSettings.Sender, _option.EmailSettings.Password));
                        await client.SendAsync(message);
                        await client.DisconnectAsync(true);
                        return true;
                    }
                    catch (Exception ex)
                    {
                        return false;
                    }
                    finally
                    {
                        client.Dispose();
                    }
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }
    }
}
