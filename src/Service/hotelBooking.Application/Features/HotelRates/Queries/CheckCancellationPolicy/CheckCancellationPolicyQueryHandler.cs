using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.HotelRates.Queries.GetHotelCancellation.Model;
using hotelBooking.Domain.Entities.RoomRates.DatabaseModel;
using hotelBooking.Shared.ResponseMessage;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.HotelRates.Queries.CheckCancellationPolicy
{
    public class CheckCancellationPolicyQueryHandler : IRequestHandler<CheckCancellationPolicyQuery, ResponseModel<HotelCancellationDetailModel>>
    {
        private readonly IRepositoryManager _repository;
        public CheckCancellationPolicyQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<HotelCancellationDetailModel>> Handle(CheckCancellationPolicyQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.hotelCancellationRepository.CheckPolicy(request);
            return new ResponseModel<HotelCancellationDetailModel>
            {
                Data = data,
                Succeeded = true,
                Message = MessageConstants.Fetched
            };
        }
    }
}
