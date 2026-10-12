using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Coupon.Queries.CouponDetailList.Dto;
using hotelBooking.Application.Features.Transfer.Queries.TransferDetailList.Dto;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Coupon.Queries.CouponDetailList;
public class CouponDetailListQuery : PaginationModel,IRequest<ResponseModel<CouponDetailPaginationDto>>
{
    public string? Keyword { get; set; }
}

public class CouponDetailListQueryHandler : IRequestHandler<CouponDetailListQuery, ResponseModel<CouponDetailPaginationDto>>
{
    private readonly IRepositoryManager _repository;

    public CouponDetailListQueryHandler(IRepositoryManager repository)
    {
        _repository = repository;
    }

    public async Task<ResponseModel<CouponDetailPaginationDto>> Handle(CouponDetailListQuery request, CancellationToken cancellationToken)
    {
        var data = await _repository.couponDetailService.GetList(request);
        return new ResponseModel<CouponDetailPaginationDto>
        {
            Succeeded = true,
            Message = MessageConstants.Fetched,
            Data = data
        };
    }
}
