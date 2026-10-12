using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Blog.Queries.GetPaginatedBlog.Dto;
using hotelBooking.Application.Features.GuideAndTips.Queries.GetPaginatedTour.Dto;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Blog.Queries.GetPaginatedBlog
{
    public class GetPaginatedBlogQueryHandler : IRequestHandler<GetPaginatedBlogQuery, ResponseModel<BlogPaginationModel>>
    {
        private readonly IRepositoryManager _repository;

        public GetPaginatedBlogQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<BlogPaginationModel>> Handle(GetPaginatedBlogQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.blogRepository.GetList(request);
            return new ResponseModel<BlogPaginationModel>
            {
                Succeeded = true,
                Message = MessageConstants.Fetched,
                Data = data
            };
        }
    }
}
