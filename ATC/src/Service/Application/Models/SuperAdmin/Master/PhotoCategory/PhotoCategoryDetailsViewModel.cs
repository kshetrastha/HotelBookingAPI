using Application.Models.SuperAdmin.Hotel.HotelModel;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Application.Models.SuperAdmin.Master.PhotoCategory
{
    public class PhotoCategoryDetailsViewModel
    {
        public List<PhotoCategoryDto> Photos { get; set; }
        public Guid HotelId { get; set; }
        public Guid FileTypeId { get; set; }
        public IFormFile[] Files { get; set; } = new FormFile[0];
        public Guid[] DeleteImage { get; set; } = new Guid[0];
        public List<SelectListItem> HotelPhotoList { get; set; }
        public List<FileListModel> fileList { get; set; } = new List<FileListModel> { };
    }
}
