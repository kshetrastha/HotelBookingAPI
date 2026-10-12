using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Hotel.Queries.GetParentHotelDropDown.Dto;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.PackageMaster.Queries.VehicleTypeDropdown;
public class VehicleTypeDropdownQuery : IRequest<ResponseModel<List<ParentDropdownModel>>>
{
    public string? Keyword { get; set; }
}

public class VehicleTypeDropdownQueryHandler : IRequestHandler<VehicleTypeDropdownQuery, ResponseModel<List<ParentDropdownModel>>>
{
    private readonly IRepositoryManager _repository;

    public VehicleTypeDropdownQueryHandler(IRepositoryManager repository)
    {
        _repository = repository;
    }

    public async Task<ResponseModel<List<ParentDropdownModel>>> Handle(VehicleTypeDropdownQuery request, CancellationToken cancellationToken)
    {
        var data = _repository.vehicleTypeRepository
                   .FindByCondition(x => (string.IsNullOrWhiteSpace(request.Keyword) || x.Name.Contains(request.Keyword))
                   && x.IsActive && !x.IsDeleted, false).Select(x => new ParentDropdownModel()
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
