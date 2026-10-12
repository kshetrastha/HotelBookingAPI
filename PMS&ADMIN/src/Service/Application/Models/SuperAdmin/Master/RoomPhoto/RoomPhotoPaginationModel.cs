using Application.Models.Common;
using Application.Models.SuperAdmin.Hotel.HotelModel;
using Application.Models.SuperAdmin.HotelRoom.Configuration;
using Application.Models.SuperAdmin.Master.Common;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Application.Models.SuperAdmin.Master.RoomPhoto
{
    public class RoomPhotoPaginationModel
    {
        public RoomPhotoPaginationModel() => PaginationSetting = new PaginationModel();

        public PaginationModel PaginationSetting { get; set; }
        public string? Keyword { get; set; }
        public int ActiveStatus { get; set; }
        public List<RoomPhotoDto> RoomPhotoList { get; set; }
        public List<SelectListItem> RoomPhotoDDL { get; set; }
        public List<FileListModel> fileList { get; set; } = new List<FileListModel> { };
        public Guid RoomPhotoId { get; set; }
        public Guid RoomTypeId { get; set; }
        public IFormFile[] Files { get; set; } = new FormFile[0];
        public List<SelectListItem> RoomTypeList { get; set; }

    }
    public class RoomPhotoDto : MasterDetailDto
    {
    }
}
