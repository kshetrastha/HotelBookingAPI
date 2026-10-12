using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.PackageMaster.Queries.ActivityList.Dto;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.PackageMaster.Queries.ActivityList;
public class ActivityListQuery : PaginationModel, IRequest<ResponseModel<ActivitiesPaginationDto>>
{
    public string? Keyword { get; set; }
    public int ActiveStatus { get; set; }
}

public class ActivityListQueryHandler : IRequestHandler<ActivityListQuery, ResponseModel<ActivitiesPaginationDto>>
{
    private readonly IRepositoryManager _repository;
    public ActivityListQueryHandler(IRepositoryManager repository)
    {
        _repository = repository;
    }
    public async Task<ResponseModel<ActivitiesPaginationDto>> Handle(ActivityListQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var data = await _repository.masterActivityRepository.GetList(request);
            return new ResponseModel<ActivitiesPaginationDto>
            {
                Succeeded = true,
                Message = MessageConstants.Fetched,
                Data = data
            };
        }
        catch (Exception)
        {
            throw;
        }
    }
}