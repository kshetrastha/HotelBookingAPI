using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.HotelRates.Queries.GetHotelCancellation.Model;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.HotelRates.Queries.CheckCancellationPolicy
{
    public class CheckCancellationPolicyQuery : IRequest<ResponseModel<HotelCancellationDetailModel>>
    {
        public required Guid PolicyId {  get; set; }    
    }
}
