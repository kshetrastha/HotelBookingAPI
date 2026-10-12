using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Package.DatabaseModel;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Package.Command.CreateUpdateItinerary;
public class CreateUpdateItinerary : IRequest<ResponseModel<string>>
{
    public Guid Id { get; set; }
    public string? Description { get; set; } = default;
    public Guid FileDetailId { get; set; }
    public Guid StaticDetailId { get; set; }
}

public class CreateUpdateItineraryHandler : IRequestHandler<CreateUpdateItinerary, ResponseModel<string>>
{
    private readonly IRepositoryManager _repository;
    private readonly IMapper _mapper;

    public CreateUpdateItineraryHandler(IRepositoryManager repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<ResponseModel<string>> Handle(CreateUpdateItinerary request, CancellationToken cancellationToken)
    {
        var message = MessageConstants.CreatedSuccess("Itinerary");
        var data = _mapper.Map<PackageItinerary>(request);
        if (request.Id != Guid.Empty)
        {
            data = _repository.packageItineraryRepository.FindById(request.Id);
            _mapper.Map(request, data);
            message = MessageConstants.UpdatedSuccess("Itinerary");
        }
        if (data.FileDetailId == Guid.Empty)
            data.FileDetailId = null;
        _repository.packageItineraryRepository.Update(data);
        await _repository.SaveAsync();
        return new ResponseModel<string>()
        {
            Succeeded = true,
            Message = message
        };
    }

}