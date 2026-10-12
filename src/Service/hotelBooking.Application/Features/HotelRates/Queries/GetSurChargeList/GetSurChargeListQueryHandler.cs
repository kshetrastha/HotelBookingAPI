using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.HotelRates.Queries.GetHotelCancellation.Model;
using hotelBooking.Application.Features.HotelRates.Queries.GetHotelCancellation;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using hotelBooking.Application.Features.HotelRates.Queries.GetSurChargeList.Model;
using hotelBooking.Shared.ResponseMessage;

namespace hotelBooking.Application.Features.HotelRates.Queries.GetSurChargeList
{
    public class GetSurChargeListQueryHandler : IRequestHandler<GetSurChargeListQuery, ResponseModel<List<SurChargeDetailModel>>>
    {
        private readonly IRepositoryManager _repository;

        public GetSurChargeListQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<List<SurChargeDetailModel>>> Handle(GetSurChargeListQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.surChargeRepository.GetList(request);
            return new ResponseModel<List<SurChargeDetailModel>>()
            {
                Data = data,
                Succeeded = true,
                Message = MessageConstants.Fetched
            };
        }

    }
}
