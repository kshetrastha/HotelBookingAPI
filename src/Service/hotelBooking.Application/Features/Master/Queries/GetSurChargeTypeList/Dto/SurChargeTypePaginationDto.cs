using hotelBooking.Application.Common.Helper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.Master.Queries.GetSurChargeTypeList.Dto
{
    public class SurChargeTypePaginationDto : PaginationModel
    {
        public SurChargeTypePaginationDto(PaginationSetting setting)
        {
            PaginationSetting = setting;
            SurChagreTypeList = new List<SurChargeTypeDto>();
        }
        public List<SurChargeTypeDto> SurChagreTypeList { get; set; }
    }
}
