namespace FrontDesk.Models.Common;

public class SingleFileUploadModel
{
    public string FileLocation { get; set; } = string.Empty;
    public IFormFile File { get; set; }
}