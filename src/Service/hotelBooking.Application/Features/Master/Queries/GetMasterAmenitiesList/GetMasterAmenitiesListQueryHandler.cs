using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Master.Queries.GetMasterAmenitiesList.Dto;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.GetMasterAmenitiesList
{
    public class GetMasterAmenitiesListQueryHandler : IRequestHandler<GetMasterAmenitiesListQuery, ResponseModel<AmenitiesPaginationDto>>
    {
        private readonly IRepositoryManager _repository;
        public GetMasterAmenitiesListQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<AmenitiesPaginationDto>> Handle(GetMasterAmenitiesListQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var data = await _repository.masterAmenitiesRepository.GetListAsync(request);
                return new ResponseModel<AmenitiesPaginationDto>
                {
                    Succeeded = true,
                    Message = MessageConstants.Fetched,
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
