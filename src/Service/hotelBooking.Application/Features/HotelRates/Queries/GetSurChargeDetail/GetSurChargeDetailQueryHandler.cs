using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.HotelRates.Queries.GetSurChargeList.Model;
using hotelBooking.Shared.ResponseMessage;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.HotelRates.Queries.GetSurChargeDetail
{
    public class GetSurChargeDetailQueryHandler : IRequestHandler<GetSurChargeDetailQuery, ResponseModel<SurChargeDetailModel>>
    {
        private readonly IRepositoryManager _repository;

        public GetSurChargeDetailQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<SurChargeDetailModel>> Handle(GetSurChargeDetailQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.surChargeRepository.GetDetail(request);
            return new ResponseModel<SurChargeDetailModel>
            {
                Data = data,
                Succeeded = true,
                Message = MessageConstants.Fetched
            };
        }
    }
}
