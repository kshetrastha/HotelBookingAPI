using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Master.DatabaseModel;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.UpdateHotelChain
{
    public class UpdateHotelChainCommandHandler : IRequestHandler<UpdateHotelChainCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;

        public UpdateHotelChainCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<ResponseModel<string>> Handle(UpdateHotelChainCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var data = _repository.hotelChainRepository.FindById(request.Id);
                data.Name = request.Name;
                data.Description = request.Description;
                data.IsActive = request.IsActive;
                _repository.hotelChainRepository.Update(data);
                await _repository.SaveAsync();
                return new ResponseModel<string>()
                {
                    Message = MessageConstants.UpdatedSuccess("Hotel Chain"),
                    Succeeded = true
                };
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
