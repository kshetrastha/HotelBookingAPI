using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Region.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Transfer.Queries.TransferPlaceCities;
public class TransferPlaceCitiesQuery : IRequest<ResponseModel<List<RegionDropdownModel>>>
{
    public string? Keyword { get; set; }
}

public class TransferPlaceCitiesQueryHandler : IRequestHandler<TransferPlaceCitiesQuery, ResponseModel<List<RegionDropdownModel>>>
{
    private readonly IRepositoryManager _repository;
    public TransferPlaceCitiesQueryHandler(IRepositoryManager repository)
    {
        _repository = repository;
    }
    public async Task<ResponseModel<List<RegionDropdownModel>>> Handle(TransferPlaceCitiesQuery request, CancellationToken cancellationToken)
    {
        var data = await _repository.transferPlaceRepository.GetCities(request.Keyword);
        return new ResponseModel<List<RegionDropdownModel>>
        {
            Succeeded = true,
            Message = MessageConstants.Fetched,
            Data = data
        };
    }
}
