using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Blog.Command.IncreaseView
{
    public class IncreaseViewCommandHandler : IRequestHandler<IncreaseViewCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;

        public IncreaseViewCommandHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<string>> Handle(IncreaseViewCommand request, CancellationToken cancellationToken)
        {
            var data = _repository.blogRepository.FindById(request.Id);
            data.TotalView += 1;
            _repository.blogRepository.Update(data);
            await _repository.SaveAsync();
            return new ResponseModel<string>()
            {
                Succeeded = true,
                Message = MessageConstants.UpdatedSuccess("Blog view Count")
            };
        }
    }
}
