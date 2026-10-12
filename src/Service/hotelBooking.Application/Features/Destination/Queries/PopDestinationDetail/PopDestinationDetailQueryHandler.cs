using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Destination.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace hotelBooking.Application.Features.Destination.Queries.PopDestinationDetail
{
    public class PopDestinationDetailQueryHandler : IRequestHandler<PopDestinationDetailQuery, ResponseModel<PopularDestinationDto>>
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;

        public PopDestinationDetailQueryHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<ResponseModel<PopularDestinationDto>> Handle(PopDestinationDetailQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.popularDestinationRepository.GetDetail(request.Id);
            data.FileList = await _repository.mediaRepository.GetAll(request.Id, request.Origin + "/");
            return new ResponseModel<PopularDestinationDto>()
            {
                Data = data,
                Succeeded = true,
                Message = MessageConstants.Fetched
            };
        }
    }
}
