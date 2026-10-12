using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.DynamicPages.DatabaseModel;
using hotelBooking.Shared.Enumerations.Extension;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.DynamicPages.Command.UpdateDynamicPage
{
    public class UpdateDynamicPageCommandHandler : IRequestHandler<UpdateDynamicPageCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;

        public UpdateDynamicPageCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<ResponseModel<string>> Handle(UpdateDynamicPageCommand request, CancellationToken cancellationToken)
        {
            var data = _mapper.Map<DynamicPage>(request);
            _repository.dynamicPageRepository.Update(data);
            await _repository.SaveAsync();
            return new ResponseModel<string>()
            {
                Succeeded = true,
                Message = MessageConstants.UpdatedSuccess(request.SettingType.GetDescription())
            };
        }
    }
}
