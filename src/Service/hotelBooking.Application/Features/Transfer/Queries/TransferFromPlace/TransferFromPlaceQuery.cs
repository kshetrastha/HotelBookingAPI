using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Hotel.Queries.GetParentHotelDropDown.Dto;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Transfer.Queries.TransferFromPlace;
public class TransferFromPlaceQuery : IRequest<ResponseModel<List<ParentDropdownModel>>>
{
    public string? Keyword { get; set; }
}

public class TransferFromPlaceQueryHandler : IRequestHandler<TransferFromPlaceQuery, ResponseModel<List<ParentDropdownModel>>>
{
    private readonly IRepositoryManager _repository;

    public TransferFromPlaceQueryHandler(IRepositoryManager repository)
    {
        _repository = repository;
    }

    public async Task<ResponseModel<List<ParentDropdownModel>>> Handle(TransferFromPlaceQuery request, CancellationToken cancellationToken)
    {
        var data= await _repository.transferZoneRepository.GetFromDropdown(request.Keyword);
        return new ResponseModel<List<ParentDropdownModel>>()
        {
            Data = data,
            Succeeded = true,
            Message = MessageConstants.Fetched
        };
    }
}