using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Blog.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Blog.Queries.BlogDetail
{
    public class BlogDetailQueryHandler : IRequestHandler<BlogDetailQuery, ResponseModel<BlogDetailWithImageDto>>
    {
        private readonly IRepositoryManager _repository;

        public BlogDetailQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<BlogDetailWithImageDto>> Handle(BlogDetailQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.blogRepository.GetDetail(request);
            return new ResponseModel<BlogDetailWithImageDto>()
            {
                Data = data,
                Succeeded = true,
                Message = MessageConstants.Fetched
            };
        }
    }
}
