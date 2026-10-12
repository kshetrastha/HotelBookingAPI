using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Hotel.Queries.GetParentHotelDropDown.Dto;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Transfer.Queries.TransferZoneDropdown;
public class TransferZoneDropdownQuery : IRequest<ResponseModel<List<ParentDropdownModel>>>
{
    public int Id { get; set; }
    public string? Keyword { get; set; }
}

public class TransferZoneDropdownQueryHandler : IRequestHandler<TransferZoneDropdownQuery, ResponseModel<List<ParentDropdownModel>>>
{
    private readonly IRepositoryManager _repository;

    public TransferZoneDropdownQueryHandler(IRepositoryManager repository)
    {
        _repository = repository;
    }

    public async Task<ResponseModel<List<ParentDropdownModel>>> Handle(TransferZoneDropdownQuery request, CancellationToken cancellationToken)
    {
        var data = _repository.transferZoneRepository
                   .FindByCondition(x => (string.IsNullOrWhiteSpace(request.Keyword) || x.Name.Contains(request.Keyword))
                   && x.IsActive && !x.IsDeleted && x.CityId == request.Id, false).Select(x => new ParentDropdownModel()
                   {
                       Id = x.Id,
                       Name = x.Name
                   }).Distinct().ToList();
        return new ResponseModel<List<ParentDropdownModel>>()
        {
            Data = data,
            Message = MessageConstants.Fetched,
            Succeeded = true
        };
    }
}