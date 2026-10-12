using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Contracts.Persistence.ExternalHotelSurchases;
using hotelBooking.Application.Features.Blog.Queries.GetPaginatedBlog.Dto;
using hotelBooking.Application.Features.ExternalHotelSurcharges.Query.GetPaginated.DTO;
using MediatR;

namespace hotelBooking.Application.Features.ExternalHotelSurcharges.Query.GetPaginated
{
    public class GetPaginatedQuery : PaginationModel, IRequest<ResponseModel<ExternalSurchargePaginationModel>>
    {
        //public string? Origin { get; set; }
        public string? Keyword { get; set; }
    }

    public class GetPaginatedQueryHandler : IRequestHandler<GetPaginatedQuery, ResponseModel<ExternalSurchargePaginationModel>>
    {
        private readonly IRepositoryManager _repository;
        public GetPaginatedQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<ExternalSurchargePaginationModel>> Handle(GetPaginatedQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.externalHotelSurchaseRepository.GetPaginatedAsync(request);
            return new ResponseModel<ExternalSurchargePaginationModel>(data);
        }
    }
}
