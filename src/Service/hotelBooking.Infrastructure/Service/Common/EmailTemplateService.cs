using hotelBooking.Application.Contracts.Infrastructure.Common;
using RazorEngineCore;
using System.Text;

namespace hotelBooking.Infrastructure.Service.Common
{
    public class EmailTemplateService : IEmailTemplateService
    {
        public string GenerateEmailTemplate<T>(string templateName, T mailTemplateModel)
        {
            string template = GetTemplate(templateName);
            IRazorEngine razorEngine = new RazorEngine();
            IRazorEngineCompiledTemplate modifiedTemplate = razorEngine.Compile(template);
            return modifiedTemplate.Run(mailTemplateModel);
        }

        public static string GetTemplate(string templateName)
        {
            string filePath = string.Empty;
            var dir = AppContext.BaseDirectory;
            string solutionDirectory = Directory.GetParent(dir)?.Parent?.Parent?.Parent?.FullName ?? "";

            string tmplFolder = Path.Combine(solutionDirectory, "EmailTemplates");
            if (!File.Exists(Path.Combine(tmplFolder, $"{templateName}.cshtml")))
            {
                string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
                tmplFolder = Path.Combine(baseDirectory, "EmailTemplates");
            }
            filePath = Path.Combine(tmplFolder, $"{templateName}.cshtml");

            using var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using var sr = new StreamReader(fs, Encoding.Default);
            string mailText = sr.ReadToEnd();
            sr.Close();

            return mailText;
        }
    }
}
