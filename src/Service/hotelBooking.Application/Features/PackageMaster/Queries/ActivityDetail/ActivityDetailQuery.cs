using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.PackageMaster.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.PackageMaster.Queries.ActivityDetail;
public class ActivityDetailQuery : IRequest<ResponseModel<MasterActivityDto>>
{
    public Guid Id { get; set; }
}

public class ActivityDetailQueryHandler : IRequestHandler<ActivityDetailQuery, ResponseModel<MasterActivityDto>>
{
    private readonly IRepositoryManager _repository;
    public ActivityDetailQueryHandler(IRepositoryManager repository)
    {
        _repository = repository;
    }

    public async Task<ResponseModel<MasterActivityDto>> Handle(ActivityDetailQuery request, CancellationToken cancellationToken)
    {
        var data = await _repository.masterActivityRepository.Detail(request.Id);
        return new ResponseModel<MasterActivityDto>()
        {
            Data = data,
            Succeeded = true,
            Message = MessageConstants.Fetched
        };
    }
}