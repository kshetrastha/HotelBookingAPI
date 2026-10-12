using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Package.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace hotelBooking.Application.Features.Package.Queries.DayByDayItineraryList;
public class DayByDayItineraryListQuery : IRequest<ResponseModel<List<DayToDayItineraryCreateUpdateModel>>>
{
    public Guid StaticDetailId { get; set; }
}


public class DayByDayItineraryListQueryHandler : IRequestHandler<DayByDayItineraryListQuery, ResponseModel<List<DayToDayItineraryCreateUpdateModel>>>
{
    private readonly IRepositoryManager _repository;

    public DayByDayItineraryListQueryHandler(IRepositoryManager repository)
    {
        _repository = repository;
    }
    public async Task<ResponseModel<List<DayToDayItineraryCreateUpdateModel>>> Handle(DayByDayItineraryListQuery request, CancellationToken cancellationToken)
    {
        var data = await _repository.dayToDayItinerary.FindByCondition(x => x.StaticDetailId == request.StaticDetailId && x.IsActive && !x.IsDeleted, false)
            .Select(x => new DayToDayItineraryCreateUpdateModel()
            {
                Id = x.Id,
                Info = x.Info,
                Days = x.Days,
                HasBreakfast = x.HasBreakfast,
                HasDinner = x.HasDinner,
                HasLunch = x.HasLunch,
            }).ToListAsync();
        return new ResponseModel<List<DayToDayItineraryCreateUpdateModel>>()
        {
            Data = data,
            Succeeded = true,
            Message = MessageConstants.Fetched
        };
    }
}
