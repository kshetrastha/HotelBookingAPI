using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Coupon.DatabaseModel;
using hotelBooking.Domain.Entities.Coupon.DataTransferObjects;
using hotelBooking.Shared.Enumerations;
using hotelBooking.Shared.ResponseMessage;
using MediatR;
using ServiceRestriction.Domain.Entities.Coupon.DatabaseModel;

namespace hotelBooking.Application.Features.Coupon.Command.CreateCouponDetail;
public class CreateCouponCommand : CouponDetailCreateModel, IRequest<ResponseModel<string>>
{
}

public class CreateCouponCommandHandler : IRequestHandler<CreateCouponCommand, ResponseModel<string>>
{
    private readonly IRepositoryManager _repository;
    private readonly IMapper _mapper;

    public CreateCouponCommandHandler(IRepositoryManager repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<ResponseModel<string>> Handle(CreateCouponCommand request, CancellationToken cancellationToken)
    {
        var data = _mapper.Map<CouponDetail>(request);
        data.CouponServiceRestriction = new HashSet<CouponServiceRestriction>();
        if (!request.IsForAllPurhase && request.HotelIds != null && request.HotelIds.Any())
            foreach (var hotelId in request.HotelIds)
                data.CouponServiceRestriction.Add(new CouponServiceRestriction()
                {
                    TargetId = hotelId,
                    TargetType = TransactionForEnum.HotelBooking
                });

        if (!request.IsForAllPurhase && request.PackageIds != null && request.PackageIds.Any())
            foreach (var packageId in request.PackageIds)
                data.CouponServiceRestriction.Add(new CouponServiceRestriction()
                {
                    TargetId = packageId,
                    TargetType = TransactionForEnum.Package
                });

        _repository.couponDetailService.Create(data);
        await _repository.SaveAsync();
        return new ResponseModel<string>()
        {
            Succeeded = true,
            Data = data.Id.ToString(),
            Message = MessageConstants.CreatedSuccess("Coupon")
        };
    }
}
