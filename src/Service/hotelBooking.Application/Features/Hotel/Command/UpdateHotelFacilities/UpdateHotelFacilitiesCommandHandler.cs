using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Hotel.DatbaseModel;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Command.UpdateHotelFacilities
{
    public class UpdateHotelFacilitiesCommandHandler : IRequestHandler<UpdateHotelFacilitiesCommand, ResponseModel<string>>
    {
        private string _message = "Hotel Facilities Updated Successfully.";
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;
        public UpdateHotelFacilitiesCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<ResponseModel<string>> Handle(UpdateHotelFacilitiesCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var data = _mapper.Map<IEnumerable<HotelFacilities>>(request.FacilitiesList);
                await _repository.hotelFacilitiesRepository.AddUpdateBasedOnCondition(data);
                await _repository.SaveAsync();
                return new ResponseModel<string>()
                {
                    Succeeded = true,
                    Message = _message
                };
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}