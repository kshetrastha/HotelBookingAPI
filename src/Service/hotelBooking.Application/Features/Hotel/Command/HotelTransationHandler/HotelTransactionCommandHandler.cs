using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Hotel.DatbaseModel;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Command.HotelTransationHandler
{
    public class HotelTransactionCommandHandler : IRequestHandler<HotelTransactionCommand, ResponseModel<string>>
    {
        private readonly IMapper _mapper;
        private readonly IRepositoryManager _repository;

        public HotelTransactionCommandHandler(IMapper mapper, IRepositoryManager repository)
        {
            _mapper = mapper;
            _repository = repository;
        }

        public async Task<ResponseModel<string>> Handle(HotelTransactionCommand request, CancellationToken cancellationToken)
        {
            var data = _mapper.Map<HotelTranscation>(request);
            _repository.hotelTranscationRepository.Create(data);
            await _repository.SaveAsync();
            return new ResponseModel<string>()
            {
                Succeeded = true,
                Message = MessageConstants.CreatedSuccess("Hotel Transaction"),
            };
        }
    }
}
