using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Coupon.Queries.CheckCuponValidation.Dto;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace hotelBooking.Application.Features.Coupon.Queries.CheckCuponValidation;
public class CheckCuponValidationQuery : IRequest<ResponseModel<ValidatedCuponModel>>
{
    public string Code { get; set; }
}

public class CheckCuponValidationQueryHandler : IRequestHandler<CheckCuponValidationQuery, ResponseModel<ValidatedCuponModel>>
{
    private readonly IRepositoryManager _repository;

    public CheckCuponValidationQueryHandler(IRepositoryManager repository)
    {
        _repository = repository;
    }

    public async Task<ResponseModel<ValidatedCuponModel>> Handle(CheckCuponValidationQuery request, CancellationToken cancellationToken)
    {
        var data = await _repository.couponDetailService.FindByCondition(x => x.Code == request.Code, false).FirstOrDefaultAsync();
        if (data is null)
            return new ResponseModel<ValidatedCuponModel>() { Succeeded = false, Message = "Invalid Cupon" };
        var currentDate = DateOnly.FromDateTime(DateTime.Now);
        if (currentDate < data.StartDate || currentDate > data.EndDate)
            return new ResponseModel<ValidatedCuponModel>() { Succeeded = false, Message = "Cupon has been expired." };

        throw new NotImplementedException();
    }
}