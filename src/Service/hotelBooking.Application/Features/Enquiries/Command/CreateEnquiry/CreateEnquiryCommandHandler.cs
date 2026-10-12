using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Enquiries.DatabaseModel;
using hotelBooking.Domain.Entities.GuideAndTips.DatabaseModel;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Enquiries.Command.CreateEnquiry
{
    public class CreateEnquiryCommandHandler : IRequestHandler<CreateEnquiryCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;

        public CreateEnquiryCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<ResponseModel<string>> Handle(CreateEnquiryCommand request, CancellationToken cancellationToken)
        {
            var data = _mapper.Map<TourEnquiries>(request);
            _repository.tourEnquiriyRepository.Create(data);
            await _repository.SaveAsync();
            return new ResponseModel<string>
            {
                Message = "Enquiry placed successfully. We will get back to you soon.",
                Succeeded = true
            };
        }
    }
}
