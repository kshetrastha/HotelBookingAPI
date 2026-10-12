using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using MediatR;

namespace hotelBooking.Application.Features.GlobalConfiguration.Command.CreateGlobalSetting
{
    public class CreateGlobalSettingCommandHandler : IRequestHandler<CreateGlobalSettingCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;

        public CreateGlobalSettingCommandHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<string>> Handle(CreateGlobalSettingCommand request, CancellationToken cancellationToken)
        {
            return await _repository.globalSettingRepository.Create(request);
        }
    }
}
