using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Master.Queries.GetMasterFacilitiesList.Dto;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.GetMasterFacilitiesList
{
    public class GetMasterFacilitiesListQueryHandler : IRequestHandler<GetMasterFacilitiesListQuery, ResponseModel<FacilitiesPaginationDto>>
    {
        private readonly IRepositoryManager _repository;
        public GetMasterFacilitiesListQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<FacilitiesPaginationDto>> Handle(GetMasterFacilitiesListQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var data = await _repository.facilitiesRepository.GetListAsync(request);
                return new ResponseModel<FacilitiesPaginationDto>
                {
                    Succeeded = true,
                    Message = "Fetched successfully.",
                    Data = data
                };
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
