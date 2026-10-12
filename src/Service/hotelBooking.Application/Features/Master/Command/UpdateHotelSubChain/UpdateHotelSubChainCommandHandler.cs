using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Master.DatabaseModel;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.UpdateHotelSubChain
{
    public class UpdateHotelSubChainCommandHandler : IRequestHandler<UpdateHotelSubChainCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;

        public UpdateHotelSubChainCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<ResponseModel<string>> Handle(UpdateHotelSubChainCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var data = _mapper.Map<HotelSubChain>(request);
                _repository.hotelSubChainRepository.Update(data);
                await _repository.SaveAsync();
                return new ResponseModel<string>()
                {
                    Message = MessageConstants.UpdatedSuccess("Hotel sub chain"),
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
