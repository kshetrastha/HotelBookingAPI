using Application.Models.Common;
using Application.Models.SuperAdmin.Master.Common;

namespace Application.Models.SuperAdmin.Master.ContactType
{
    public class ContactTypePaginationModel
    {
        public ContactTypePaginationModel() => PaginationSetting = new PaginationModel();
        public PaginationModel PaginationSetting { get; set; }
        public string? Keyword { get; set; }
        public int ActiveStatus { get; set; }
        public List<ContactTypeDto> ContactTypeList { get; set; }
    }

    public class ContactTypeDto : MasterDetailDto
    {

    }
}
