using hotelBooking.Application.Contracts.Infrastructure.Common;
using hotelBooking.Application.Contracts.Infrastructure.Email;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Shared.EmailModel.Booking;
using hotelBooking.Shared.Enumerations.GlobalSettingEnumeration;
using hotelBooking.Shared.Enumerations.Extension;
using MediatR;
using hotelBooking.Application.Features.Utilities.GeneratePdf;
using hotelBooking.Domain.Common.Email;
using Microsoft.AspNetCore.Hosting;

namespace hotelBooking.Infrastructure.Service.Email
{
    public class BookingEmailService : IBookingEmailService
    {
        private readonly IEmailService _emailService;
        private readonly IRepositoryManager _repository;
        private readonly IEmailTemplateService _emailTemplateService;
        private readonly IMediator _mediator;
        private readonly IWebHostEnvironment webHostEnvironment;
        public BookingEmailService(IEmailService emailService, IRepositoryManager repository, IEmailTemplateService emailTemplateService,
            IMediator mediator, IWebHostEnvironment webHostEnvironment)
        {
            _emailService = emailService;
            _repository = repository;
            _emailTemplateService = emailTemplateService;
            _mediator = mediator;
            this.webHostEnvironment = webHostEnvironment;
        }

        public async Task BookingConfirmation(BookingEmailModel model)
        {
            List<AttachmentForEmail>? attachment = new();
            if (model.IsAttachEmailAsPdf)
            {
                model.RootPath = webHostEnvironment.WebRootPath;
                var emailModelForPDF = _emailTemplateService.GenerateEmailTemplate("Client/Pdf/BookingConfirm", model);
                var pdf = await _mediator.Send(new GeneratePdfRequest(emailModelForPDF));
                attachment.Add(new AttachmentForEmail() { FileBytes = pdf, FileName = model.BookingNumber + ".pdf", FileType = "application/pdf" });
            }
            var emailModel = _emailTemplateService.GenerateEmailTemplate("Client/Booking/BookingConfirmation", model);
            var subject = model.BookingStatus;
            await _emailService.SendAWSEmailAsync(model.Email, subject, emailModel, attachment);
            await NotifyBookingConfirmation(model);
        }

        public async Task NotifyBookingConfirmation(BookingEmailModel model)
        {
            var adminEmail = await GetAdminEmail();
            var alternateEmail = await GetAlternateEmail();
            var emailModel = _emailTemplateService.GenerateEmailTemplate("Admin/Booking/BookingConfirmation", model);
            var subject = model.BookingStatus;
            await _emailService.SendAWSEmailAsync(adminEmail, subject, emailModel, null, alternateEmail);
        }

        public async Task<string> GetAdminEmail()
        {
            var adminEmail = _repository.globalSettingRepository.Get(GlobalSettingEnum.AdminEmail);
            if (adminEmail != null)
                return adminEmail.Value;
            else
                return GlobalSettingEnum.AdminEmail.GetDisplayDescription();
        }
        public async Task<string> GetAlternateEmail()
        {
            var adminEmail = _repository.globalSettingRepository.Get(GlobalSettingEnum.AlternateEmail);
            if (adminEmail != null)
                return adminEmail.Value;
            else
                return GlobalSettingEnum.AlternateEmail.GetDisplayDescription();
        }

        public async Task<byte[]> Checking()
        {
            var emailModelForPDF = "Hello World";
            var pdf = await _mediator.Send(new GeneratePdfRequest(emailModelForPDF));
            return pdf;
        }

        public async Task PackageBookingConfirmation(PackageBookingEmailModel model)
        {
            var adminEmail = await GetAdminEmail();
            var alternateEmail = await GetAlternateEmail();

            List<AttachmentForEmail>? attachment = new();
            if (model.IsAttachEmailAsPdf)
            {
                model.RootPath = webHostEnvironment.WebRootPath;
                var emailModelForPDF = _emailTemplateService.GenerateEmailTemplate("Client/Pdf/PackageBookingConfirm", model);
                var pdf = await _mediator.Send(new GeneratePdfRequest(emailModelForPDF));
                attachment.Add(new AttachmentForEmail() { FileBytes = pdf, FileName = model.BookingNumber + ".pdf", FileType = "application/pdf" });
            }
            var emailModel = _emailTemplateService.GenerateEmailTemplate("Client/Booking/PackageBookingConfirmation", model);
            var subject = model.BookingStatus;
            await _emailService.SendAWSEmailAsync(model.Email, subject, emailModel, attachment, alternateEmail);
            await NotifyPackageBookingConfirmation(model);
        }

        public async Task NotifyPackageBookingConfirmation(PackageBookingEmailModel model)
        {
            var adminEmail = await GetAdminEmail();
            var alternateEmail = await GetAlternateEmail();

            var emailModel = _emailTemplateService.GenerateEmailTemplate("Admin/Booking/PackageBookingConfirmation", model);
            var subject = model.BookingStatus;
            await _emailService.SendAWSEmailAsync(adminEmail, subject, emailModel, null, alternateEmail);
        }

        public async Task TransferBookingConfirmation(TransferBookingEmailModel model)
        {
            var adminEmail = await GetAdminEmail();
            var alternateEmail = await GetAlternateEmail();

            List<AttachmentForEmail>? attachment = new();
            if (model.IsAttachEmailAsPdf)
            {
                model.RootPath = webHostEnvironment.WebRootPath;
                var emailModelForPDF = _emailTemplateService.GenerateEmailTemplate("Client/Pdf/TransferBookingConfirm", model);
                var pdf = await _mediator.Send(new GeneratePdfRequest(emailModelForPDF));
                attachment.Add(new AttachmentForEmail() { FileBytes = pdf, FileName = model.BookingNumber + ".pdf", FileType = "application/pdf" });
            }
            var emailModel = _emailTemplateService.GenerateEmailTemplate("Client/Booking/TransferBookingConfirmation", model);
            var subject = model.BookingStatus;
            await _emailService.SendAWSEmailAsync(model.Email, subject, emailModel, attachment, alternateEmail);
            await NotifyTransferBookingConfirmation(model);
        }

        public async Task NotifyTransferBookingConfirmation(TransferBookingEmailModel model)
        {
            var adminEmail = await GetAdminEmail();
            var alternateEmail = await GetAlternateEmail();

            var emailModel = _emailTemplateService.GenerateEmailTemplate("Admin/Booking/TransferBookingConfirmation", model);
            var subject = model.BookingStatus;
            await _emailService.SendAWSEmailAsync(adminEmail, subject, emailModel,null, alternateEmail);
        }
    }
}
