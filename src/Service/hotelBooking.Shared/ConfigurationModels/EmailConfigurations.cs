namespace hotelBooking.Shared.ConfigurationModels
{
    public class EmailConfigurations
    {
        public EmailCredentials EmailCredentials { get; set; }
        public EmailSettings EmailSettings { get; set; }
        public AWSSesEmailSetting AWSSesEmailSetting { get; set; }
        public bool AWSOTP { get; set; }
    }
    public class EmailCredentials
    {
        public string FromEmail { get; set; }
        public string FromEmailName { get; set; }
        public string SmtpUrl { get; set; }
        public int SmtpPort { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
    }
    public class EmailSettings
    {
        public string MailServer { get; set; }
        public string Sender { get; set; }
        public string SenderName { get; set; }
        public string Password { get; set; }
        public bool EnableSSL { get; set; }
        public int MailPort { get; set; }
        public int TimeOut { get; set; }
    }
    public class AWSSesEmailSetting
    {
        public string SMTPUserName { get; set; }
        public string SMTPPassword { get; set; }
        public string Host { get; set; }
        public int MailPort { get; set; }
    }
}
