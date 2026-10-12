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

namespace hotelBooking.Application.Features.HotelRates.Queries.GetSurchargeListDetail
{
    public class GetSurchargeListDetailQueryHandler : IRequestHandler<GetSurchargeListDetailQuery, ResponseModel<List<SurChargeDetailModel>>>
    {
        private readonly IRepositoryManager _repository;

        public GetSurchargeListDetailQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<List<SurChargeDetailModel>>> Handle(GetSurchargeListDetailQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.surChargeRepository.GetListDetail(request);
            return new ResponseModel<List<SurChargeDetailModel>>
            {
                Data = data,
                Succeeded = true,
                Message = MessageConstants.Fetched
            };
        }
    }
}
