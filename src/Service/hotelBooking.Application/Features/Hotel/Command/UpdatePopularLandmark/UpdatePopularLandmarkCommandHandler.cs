using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Hotel.DatbaseModel;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Command.UpdatePopularLandmark
{
    public class UpdatePopularLandmarkCommandHandler : IRequestHandler<UpdatePopularLandmarkCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;

        public UpdatePopularLandmarkCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<ResponseModel<string>> Handle(UpdatePopularLandmarkCommand request, CancellationToken cancellationToken)
        {
            var data = _mapper.Map<PopularLandmark>(request);
            _repository.popularLandmarkRepository.Update(data);
            await _repository.SaveAsync();
            return new ResponseModel<string>()
            {
                Succeeded = true,
                Message = MessageConstants.UpdatedSuccess("Popular Landmark")
            };
        }
    }
}
