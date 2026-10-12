namespace Application.Models.SuperAdmin.Hotel.HotelModel
{
    public class FileUploadModel
    {        
        public string FileLocation { get; set; } = string.Empty;
        public List<IFormFile> Files { get; set; }   
    }

    public class SingleFileUploadModel
    {
        public string FileLocation { get; set; } = string.Empty;
        public IFormFile File { get; set; }
    }

    public class SaveImageIdsModel
    {
        public Guid Id { get; set; } = Guid.Empty;
        public Guid FileTypeId { get; set; } = Guid.Empty;
        public List<Guid> FileIds { get; set; }

    }

    public class FileListModel
    {
        public Guid Id { get; set; } = Guid.Empty;
        public string FileURL { get; set; } = string.Empty;
        public string OriginalName { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public Guid HotelDetailsId { get; set; } = Guid.Empty;
        public Guid PhotoCategoryId { get; set; } = Guid.Empty;
    }

    public class FileDetailModel
    {
        public Guid Id { get; set; } = Guid.Empty;
        public string FileURL { get; set; } = string.Empty;
        public string OriginalName { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public Guid TargetId { get; set; } = Guid.Empty;
    }

    public class GetFileListModel
    {

        public Guid HotelDetailId { get; set; } = Guid.Empty;
        public Guid PhotoCategoryId { get; set; } = Guid.Empty;
    } 

}
