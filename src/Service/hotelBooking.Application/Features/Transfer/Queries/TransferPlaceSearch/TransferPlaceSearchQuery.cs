using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Hotel.Queries.GetParentHotelDropDown.Dto;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Transfer.Queries.TransferPlaceSearch;
public class TransferPlaceSearchQuery : IRequest<ResponseModel<List<ParentDropdownModel>>>
{
    public int CityId { get; set; }
    public string? Keyword { get; set; }
}

public class TransferPlaceSearchQueryHandler : IRequestHandler<TransferPlaceSearchQuery, ResponseModel<List<ParentDropdownModel>>>
{
    private readonly IRepositoryManager _repository;

    public TransferPlaceSearchQueryHandler(IRepositoryManager repository)
    {
        _repository = repository;
    }

    public async Task<ResponseModel<List<ParentDropdownModel>>> Handle(TransferPlaceSearchQuery request, CancellationToken cancellationToken)
    {
        var data = await _repository.transferPlaceRepository.GetData(request);
        return new ResponseModel<List<ParentDropdownModel>>
        {
            Succeeded = true,
            Message = MessageConstants.Fetched,
            Data = data
        };
    }
}
