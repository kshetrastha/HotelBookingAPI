using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Hotel.Queries.GetParentHotelDropDown.Dto;
using hotelBooking.Application.Features.Transfer.Queries.TransferFromPlace;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Transfer.Queries.TransferToPlace;
public class TransferToPlaceQuery : IRequest<ResponseModel<List<ParentDropdownModel>>>
{
    public Guid From { get; set; }
    public string? Keyword { get; set; }
}

public class TransferToPlaceQueryHandler : IRequestHandler<TransferToPlaceQuery, ResponseModel<List<ParentDropdownModel>>>
{
    private readonly IRepositoryManager _repository;

    public TransferToPlaceQueryHandler(IRepositoryManager repository)
    {
        _repository = repository;
    }

    public async Task<ResponseModel<List<ParentDropdownModel>>> Handle(TransferToPlaceQuery request, CancellationToken cancellationToken)
    {
        var data = await _repository.transferZoneRepository.GetToDropdown(request.From, request.Keyword);
        return new ResponseModel<List<ParentDropdownModel>>()
        {
            Data = data,
            Succeeded = true,
            Message = MessageConstants.Fetched
        };
    }
}