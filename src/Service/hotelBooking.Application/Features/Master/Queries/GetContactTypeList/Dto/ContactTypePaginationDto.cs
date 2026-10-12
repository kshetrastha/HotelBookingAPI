using hotelBooking.Application.Common.Helper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.Master.Queries.GetContactTypeList.Dto
{
    public class ContactTypePaginationDto: PaginationModel
    {
        public ContactTypePaginationDto(PaginationSetting setting)
        {
            PaginationSetting = setting;
            ContactTypeList = new List<ContactTypeDto>();
        }
        public List<ContactTypeDto> ContactTypeList { get; set; }
    }
}
