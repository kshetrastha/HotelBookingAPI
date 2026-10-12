using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.GlobalSettings.DatabaseModel;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.GlobalConfiguration.Command.UpdateHotelCommission
{
    public class UpdateHotelCommissionCommandHandler : IRequestHandler<UpdateHotelCommissionCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;

        public UpdateHotelCommissionCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<ResponseModel<string>> Handle(UpdateHotelCommissionCommand request, CancellationToken cancellationToken)
        {
            var data = _mapper.Map<HotelCommission>(request);
            _repository.hotelCommissionRepository.Update(data);
            await _repository.SaveAsync();
            return new ResponseModel<string>()
            {
                Succeeded = true,
                Message = MessageConstants.UpdatedSuccess("Commission")
            };
        }
    }
}
