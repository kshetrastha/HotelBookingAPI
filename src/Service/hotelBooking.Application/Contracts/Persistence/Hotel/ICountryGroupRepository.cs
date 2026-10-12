using hotelBooking.Domain.Entities.Hotel.DatbaseModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using hotelBooking.Application.Features.Hotel.Queries.GetCountryGroupList.Dto;
using hotelBooking.Application.Features.Hotel.Queries.GetCountryGroupList;
using hotelBooking.Application.Features.Hotel.Queries.GetCountryGroupDetail;
using hotelBooking.Domain.Entities.Hotel.DataTransferObjects;
using hotelBooking.Application.Features.Hotel.Command.CreateCountryGroup;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.Hotel.Command.DeleteCountryGroup;

namespace hotelBooking.Application.Contracts.Persistence.Hotel
{
    public interface ICountryGroupRepository 
    {
        void Create(CountryWiseGroup model);
        void Update(CountryWiseGroup model);
        Task<ResponseModel<string>> AddCountryWiseGroup(GroupName model);
        Task<ResponseModel<string>> UpdateCountryWiseGroup(GroupName model);
        Task<CountryGroupPaginationDto> GetListAsync(GetCountryGroupListQuery model);
        Task<UpdateCountryGroupDto> GetDetail(GetCountryGroupDetailQuery model);
        Task<int> Delete(DeleteCountryGroupCommand model);

    }
}
