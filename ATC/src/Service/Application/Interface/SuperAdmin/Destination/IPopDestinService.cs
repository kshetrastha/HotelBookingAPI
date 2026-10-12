using Application.Interface.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.Destination.PopularDestination;

namespace Application.Interface.SuperAdmin.Destination
{
    public interface IPopDestinService : ITransientService
    {
        Task<PopularDestinationPaginationModel> GetAll(PopularDestinationPaginationModel model);
        Task<PopularDestinationDto> GetDetail(Guid Id);
        Task<ResponseModel<Guid>> AddUpdate(PopularDestinationDto model);
        //Task<ResponseModel<string>> DeleteFile(Guid Id);
    }
}
