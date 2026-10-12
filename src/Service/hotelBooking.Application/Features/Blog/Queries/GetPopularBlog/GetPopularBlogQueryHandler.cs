using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Blog.Queries.GetPaginatedBlog.Dto;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Blog.Queries.GetPopularBlog
{
    public class GetPopularBlogQueryHandler : IRequestHandler<GetPopularBlogQuery, ResponseModel<List<BlogDetailDto>>>
    {
        private readonly IRepositoryManager _repository;

        public GetPopularBlogQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<List<BlogDetailDto>>> Handle(GetPopularBlogQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.blogRepository.GetMostViewed(request);
            return new ResponseModel<List<BlogDetailDto>>()
            {
                Data = data,
                Succeeded = true,
                Message = MessageConstants.Fetched
            };
        }
    }
}
