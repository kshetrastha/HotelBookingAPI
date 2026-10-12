using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Hotel.DatbaseModel;
using MediatR;

namespace hotelBooking.Application.Features.HotelRoom.Command.CreateHotelBeddingType
{
    public class CreateHotelBeddingTypeCommandHandler : IRequestHandler<CreateHotelBeddingTypeCommand, ResponseModel<string>>
    {
        private readonly string _message = "Hotel Bedding Type Created Successfully.";
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;
        public CreateHotelBeddingTypeCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<ResponseModel<string>> Handle(CreateHotelBeddingTypeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var model = _mapper.Map<IEnumerable<HotelBeddingType>>(request.BeddingList);
                await _repository.hotelBeddingTypeRepository.AddUpdateBasedOnCondition(model);
                await _repository.SaveAsync();
                return new ResponseModel<string> { Message = _message, Succeeded = true };
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
