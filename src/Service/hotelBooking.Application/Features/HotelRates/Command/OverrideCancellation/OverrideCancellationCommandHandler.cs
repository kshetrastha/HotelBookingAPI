using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.HotelRates.Command.CreateHotelCancellation;
using hotelBooking.Domain.Entities.RoomRates.DatabaseModel;
using hotelBooking.Shared.ResponseMessage;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.HotelRates.Command.OverrideCancellation
{
    public class OverrideCancellationCommandHandler : IRequestHandler<OverrideCancellationCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;

        public OverrideCancellationCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<ResponseModel<string>> Handle(OverrideCancellationCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var model = _mapper.Map<HotelCancellation>(request);
                model.Priority += 1;// greater of the number have higher priority.
                _repository.hotelCancellationRepository.Create(model);
                await _repository.SaveAsync();
                return new ResponseModel<string>() { Succeeded = true, Message = MessageConstants.CreatedSuccess("Cancellation policy") };
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
