using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Master.DatabaseModel;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.UpdateMasterFacilities
{
    public class UpdateMasterFacilitiesCommandHandler : IRequestHandler<UpdateMasterFacilitiesCommand, ResponseModel<string>>
    {
        private const string _message = "Hotel facility updated successfully.";
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;

        public UpdateMasterFacilitiesCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<ResponseModel<string>> Handle(UpdateMasterFacilitiesCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var data = _mapper.Map<Facilities>(request);
                _repository.facilitiesRepository.Update(data);
                await _repository.SaveAsync();
                return new ResponseModel<string>()
                {
                    Message = _message,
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
