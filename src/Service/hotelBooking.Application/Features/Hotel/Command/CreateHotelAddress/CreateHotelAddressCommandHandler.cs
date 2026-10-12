using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Hotel.Command.UpdateHotelAddress;
using hotelBooking.Domain.Entities.Hotel.DatbaseModel;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Command.CreateHotelAddress
{
    public class CreateHotelAddressCommandHandler : IRequestHandler<CreateHotelAddressCommand, ResponseModel<string>>
    {

        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;
        private readonly IMediator _mediator;

        public CreateHotelAddressCommandHandler(IRepositoryManager repository, IMapper mapper, IMediator mediator)
        {
            _repository = repository;
            _mapper = mapper;
            _mediator = mediator;
        }
        public async Task<ResponseModel<string>> Handle(CreateHotelAddressCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var existingdata = _repository.hotelAddressRepository.FindByCondition(x => x.HotelDetailsId == request.HotelDetailsId, true).FirstOrDefault();
                if (existingdata is null)
                {
                    var data = _mapper.Map<HotelAddress>(request);
                    data.City = data.City.Trim();
                    _repository.hotelAddressRepository.Create(data);
                    await _repository.SaveAsync();
                    return new ResponseModel<string>
                    {
                        Succeeded = true,
                        Message = MessageConstants.CreatedSuccess("Hotel address")
                    };
                }
                else
                {
                    var updateMapper = _mapper.Map<UpdateHotelAddressCommand>(request);
                    updateMapper.Id = existingdata.Id;
                    return await _mediator.Send(updateMapper);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
