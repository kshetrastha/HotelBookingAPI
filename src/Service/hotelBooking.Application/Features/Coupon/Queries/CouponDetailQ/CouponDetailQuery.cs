using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Coupon.DataTransferObjects;
using hotelBooking.Domain.Entities.Transfer.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Coupon.Queries.CouponDetailQ;
public class CouponDetailQuery : IRequest<ResponseModel<CouponDetailWithService>>
{
    public Guid Id { get; set; }
}

public class CouponDetailQueryHandler : IRequestHandler<CouponDetailQuery, ResponseModel<CouponDetailWithService>>
{
    private readonly IRepositoryManager _repository;
    private readonly IMapper _mapper;

    public CouponDetailQueryHandler(IMapper mapper, IRepositoryManager repository)
    {
        _mapper = mapper;
        _repository = repository;
    }

    public async Task<ResponseModel<CouponDetailWithService>> Handle(CouponDetailQuery request, CancellationToken cancellationToken)
    {
        var data = _mapper.Map<CouponDetailWithService>(await _repository.couponDetailService.GetById(request.Id));
        return new ResponseModel<CouponDetailWithService>()
        {
            Succeeded = true,
            Data = data,
            Message = MessageConstants.Fetched
        };
    }
}
