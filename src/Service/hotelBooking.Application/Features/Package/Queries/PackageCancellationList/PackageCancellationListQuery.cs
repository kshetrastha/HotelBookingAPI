using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Package.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace hotelBooking.Application.Features.Package.Queries.PackageCancellationList;
public class PackageCancellationListQuery : IRequest<ResponseModel<List<PackageCancelationDto>>>
{
    public Guid Id { get; set; }
}

public class PackageCancellationListQueryHandler : IRequestHandler<PackageCancellationListQuery, ResponseModel<List<PackageCancelationDto>>>
{
    private readonly IRepositoryManager _repository;

    public PackageCancellationListQueryHandler(IRepositoryManager repository)
    {
        _repository = repository;
    }
    public async Task<ResponseModel<List<PackageCancelationDto>>> Handle(PackageCancellationListQuery request, CancellationToken cancellationToken)
    {
        var data = await _repository.packageCancellationRepository.FindByCondition(x => x.StaticDetailId == request.Id, false)
            .Select(x => new PackageCancelationDto()
            {
                Id = x.Id,
                StaticDetailId = x.StaticDetailId,
                Amount = x.Amount,
                AmountType = x.AmountType,
                ApplyDate = x.ApplyDate,
                DaysAfterBooking = x.DaysAfterBooking,
                DaysBeforeBooking = x.DaysBeforeBooking
            }).ToListAsync();
        return new ResponseModel<List<PackageCancelationDto>>()
        {
            Data = data,
            Succeeded = true,
            Message = MessageConstants.Fetched
        };
    }
}