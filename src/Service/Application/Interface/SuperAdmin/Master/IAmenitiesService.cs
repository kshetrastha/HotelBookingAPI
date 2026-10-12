using Application.Interface.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.Master.Amenities;

namespace Application.Interface.SuperAdmin.Master
{
    public interface IAmenitiesService : ITransientService
    {
        Task<AmenitiesPaginationModel> GetAllAmenities(AmenitiesPaginationModel model);
        Task<ResponseModel<string>> CreateAmenities(AmenitiesCreateModel model);
        Task<ResponseModel<string>> UpdateAmenities(AmenitiesUpdateModel model);
        Task<AmenitiesDto> GetAmenitiesById(Guid Id);
        Task<ResponseModel<string>> DeleteAmenities(Guid Id);
    }
}
