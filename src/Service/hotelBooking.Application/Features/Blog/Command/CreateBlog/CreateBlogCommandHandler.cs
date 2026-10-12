using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Blog.DatabaseModel;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Blog.Command.CreateBlog
{
    public class CreateBlogCommandHandler : IRequestHandler<CreateBlogCommand, ResponseModel<Guid>>
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;
        private string _message = MessageConstants.CreatedSuccess("Blog");

        public CreateBlogCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<ResponseModel<Guid>> Handle(CreateBlogCommand request, CancellationToken cancellationToken)
        {
            var data = _mapper.Map<BlogDetail>(request);
            if (request.Id != new Guid())
                _message = MessageConstants.UpdatedSuccess("Blog");
            var Id = await _repository.blogRepository.CreateUpdate(data);
            return new ResponseModel<Guid>()
            {
                Data = Id,
                Succeeded = true,
                Message = _message
            };
        }
    }
}
