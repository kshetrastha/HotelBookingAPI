using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.GuideAndTips.DatabaseModel;
using hotelBooking.Domain.Entities.Media.DatabaseModel;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.GuideAndTips.Command.CreateTour
{
    public class CreateTourCommandHandler : IRequestHandler<CreateTourCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;

        public CreateTourCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<ResponseModel<string>> Handle(CreateTourCommand request, CancellationToken cancellationToken)
        {
            var data = _mapper.Map<TourGuide>(request);
            data.Content = string.Empty;
            _repository.tourGuideRepository.Create(data);
            await _repository.SaveAsync();
            return new ResponseModel<string>
            {
                Message = MessageConstants.CreatedSuccess("Tour Guide"),
                Data = data.Id.ToString(),
                Succeeded = true
            };
        }
    }
}
