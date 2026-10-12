using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Master.Queries.GetMasterAmenitiesList.Dto;
using hotelBooking.Application.Features.Master.Queries.GetPropertiesList.Dto;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.GetPropertiesList
{
    public class GetPropertiesListQueryHandler : IRequestHandler<GetPropertiesListQuery, ResponseModel<PropertyPaginationDto>>
    {
        private readonly IRepositoryManager _repository;
        public GetPropertiesListQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<PropertyPaginationDto>> Handle(GetPropertiesListQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var data = await _repository.propertyRepository.GetListAsync(request);
                return new ResponseModel<PropertyPaginationDto>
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
