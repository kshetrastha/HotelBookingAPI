using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Coupon.DatabaseModel;
using hotelBooking.Domain.Entities.Coupon.DataTransferObjects;
using hotelBooking.Shared.Enumerations;
using hotelBooking.Shared.ResponseMessage;
using MediatR;
using ServiceRestriction.Domain.Entities.Coupon.DatabaseModel;

namespace hotelBooking.Application.Features.Coupon.Command.UpdateCouponDetail;
public class UpdateCouponCommand : CouponDetailCreateModel, IRequest<ResponseModel<string>>
{
    public Guid Id { get; set; }
    public bool IsActive { get; set; }
}

public class UpdateCouponCommandHandler : IRequestHandler<UpdateCouponCommand, ResponseModel<string>>
{
    private readonly IRepositoryManager _repository;
    private readonly IMapper _mapper;
    public UpdateCouponCommandHandler(IRepositoryManager repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<ResponseModel<string>> Handle(UpdateCouponCommand request, CancellationToken cancellationToken)
    {
        var data = await _repository.couponDetailService.GetById(request.Id);
        _mapper.Map(request, data);

        await HandleServiceTypes(data, TransactionForEnum.HotelBooking, request.HotelIds);
        await HandleServiceTypes(data, TransactionForEnum.Package, request.PackageIds);

        _repository.couponDetailService.Update(data);
        await _repository.SaveAsync();
        return new ResponseModel<string>()
        {
            Succeeded = true,
            Message = MessageConstants.UpdatedSuccess("Coupon")
        };
    }

    public async Task HandleServiceTypes(CouponDetail data, TransactionForEnum type, List<Guid> ids)
    {
        if (data.IsForAllPurhase || (ids is null || !ids.Any()))
        {
            foreach (var service in data.CouponServiceRestriction?.Where(p => p.TargetType == type))
            {
                service.TargetType = type;
                service.IsDeleted = true;
            }
            return;
        }

        var dataIds = ids.ToHashSet();
        foreach (var id in ids)
        {
            var existingService = data.CouponServiceRestriction?.Where(x => x.TargetType == type).FirstOrDefault(p => p.TargetId == id);

            if (existingService == null)
            {
                data.CouponServiceRestriction?.Add(new CouponServiceRestriction
                {
                    CouponDetailId = data.Id,
                    TargetId = id,
                    TargetType = type,
                    IsDeleted = false
                });
            }
            else if (existingService.IsDeleted)
            {
                existingService.TargetType = type;
                existingService.IsDeleted = false;
            }
        }

        foreach (var service in data.CouponServiceRestriction.Where(p => p.TargetType == type && !dataIds.Contains(p.TargetId)))
        {
            service.TargetType = type;
            service.IsDeleted = true;
        }

    }
}
