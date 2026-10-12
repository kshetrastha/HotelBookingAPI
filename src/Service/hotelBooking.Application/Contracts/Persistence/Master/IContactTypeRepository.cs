using hotelBooking.Application.Features.Master.Command.DeleteContactType;
using hotelBooking.Domain.Entities.Master.DatabaseModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using hotelBooking.Application.Features.Master.Queries.GetContactTypeList.Dto;
using hotelBooking.Application.Features.Master.Queries.GetContactTypeList;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;
using hotelBooking.Application.Features.Master.Queries.GetContactTypeDetails;
using hotelBooking.Application.Features.Master.Queries.GetAllContactType.Model;
using hotelBooking.Application.Features.Master.Queries.GetAllContactType;

namespace hotelBooking.Application.Contracts.Persistence.Master
{
    public interface IContactTypeRepository
    {
        void Create(ContactType model);
        void Update(ContactType model);
        Task<int> Delete(DeleteContactTypeCommand model);
        Task<ContactTypePaginationDto> GetListAsync(GetContactTypeListQuery model);
        Task<ContactTypeDto> GetDetail(GetContactTypeDetailQuery model);
        Task<List<BasicContactTypeDto>> GetAllAsync(GetAllContactTypeQuery model); 

    }
}
