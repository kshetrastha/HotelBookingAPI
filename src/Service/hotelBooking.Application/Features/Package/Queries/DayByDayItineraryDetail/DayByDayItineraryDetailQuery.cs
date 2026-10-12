using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Package.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace hotelBooking.Application.Features.Package.Queries.DayByDayItineraryDetail;
public class DayByDayItineraryDetailQuery : IRequest<ResponseModel<DayToDayItineraryCreateUpdateModel>>
{
    public Guid Id { get; set; }
    public string? Origin { get; set; }
}

public class DayByDayItineraryDetailQueryHandler : IRequestHandler<DayByDayItineraryDetailQuery, ResponseModel<DayToDayItineraryCreateUpdateModel>>
{
    private readonly IRepositoryManager _repository;

    public DayByDayItineraryDetailQueryHandler(IRepositoryManager repository)
    {
        _repository = repository;
    }

    public async Task<ResponseModel<DayToDayItineraryCreateUpdateModel>> Handle(DayByDayItineraryDetailQuery request, CancellationToken cancellationToken)
    {
        var data = await _repository.dayToDayItinerary.FindByCondition(x => x.Id == request.Id, false).Include(x => x.FileDetail)
            .Select(x => new DayToDayItineraryCreateUpdateModel()
            {
                Id = x.Id,
                Info = x.Info,
                Days = x.Days,
                HasBreakfast = x.HasBreakfast,
                HasDinner = x.HasDinner,
                HasLunch = x.HasLunch,
                FileDetailId = x.FileDetailId,
                StaticDetailId = x.StaticDetailId,
                FileURL = x.FileDetail != null ? request.Origin + x.FileDetail.FileURL : ""
            }).FirstOrDefaultAsync();
        return new ResponseModel<DayToDayItineraryCreateUpdateModel>()
        {
            Data = data,
            Succeeded = true,
            Message = MessageConstants.Fetched
        };
    }
}
