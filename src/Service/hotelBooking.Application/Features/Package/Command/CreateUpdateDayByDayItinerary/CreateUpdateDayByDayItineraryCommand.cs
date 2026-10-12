using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Package.DatabaseModel;
using hotelBooking.Domain.Entities.Package.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Package.Command.CreateUpdateDayByDayItinerary;
public class CreateUpdateDayByDayItineraryCommand : DayToDayItineraryCreateUpdateModel, IRequest<ResponseModel<string>>
{
}

public class DayByDayItineraryCommandHandler : IRequestHandler<CreateUpdateDayByDayItineraryCommand, ResponseModel<string>>
{
    private readonly IRepositoryManager _repository;
    private readonly IMapper _mapper;

    public DayByDayItineraryCommandHandler(IRepositoryManager repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<ResponseModel<string>> Handle(CreateUpdateDayByDayItineraryCommand request, CancellationToken cancellationToken)
    {
        var message = MessageConstants.CreatedSuccess("Itinerary");
        var data = _repository.dayToDayItinerary.FindById(request.Id);
        if (data is null)
        {
            data = _mapper.Map<DayToDayItinerary>(request);
            _repository.dayToDayItinerary.Create(data);
        }
        else
        {
            _mapper.Map(request, data);
            await _repository.dayToDayItinerary.UpdateAsync(data);
            message = MessageConstants.UpdatedSuccess("Itinerary");
        }
        await _repository.SaveAsync();
        return new ResponseModel<string>()
        {
            Succeeded = true,
            Message = MessageConstants.UpdatedSuccess("Itinerary")
        };
    }

}