using hotelBooking.Application.Common.Helper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.Master.Queries.GetRestrictionTypeList.Dto
{
    public class RestrictionTypePaginationDto : PaginationModel
    {
        public RestrictionTypePaginationDto(PaginationSetting setting)
        {
            PaginationSetting = setting;
            RestrictionTypeList = new List<RestrictionTypeDto>();
        }
        public List<RestrictionTypeDto> RestrictionTypeList {  get; set; }
    }


}
