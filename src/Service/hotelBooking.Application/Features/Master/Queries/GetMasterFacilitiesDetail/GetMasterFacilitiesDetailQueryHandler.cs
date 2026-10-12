using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.GetMasterFacilitiesDetail
{
    public class GetMasterFacilitiesDetailQueryHandler : IRequestHandler<GetMasterFacilitiesDetailQuery, ResponseModel<FacilitiesDto>>
    {
        private readonly IRepositoryManager _repository;
        public GetMasterFacilitiesDetailQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<FacilitiesDto>> Handle(GetMasterFacilitiesDetailQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.facilitiesRepository.GetDetails(request);
            return new ResponseModel<FacilitiesDto>()
            {
                Data = data,
                Succeeded = true,
                Message = "Fetched Successfully."
            };
        }
    }
}
