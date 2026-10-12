using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Hotel.Queries.GetParentHotelDropDown.Dto;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Package.Queries.PackageHotelList;
public class PackageHotelListQuery : IRequest<ResponseModel<List<ParentDropdownModelWithSelection>>>
{
    public Guid PackageId { get; set; }
    public string? Keyword { get; set; }
}

public class PackageHotelListQueryHandler : IRequestHandler<PackageHotelListQuery, ResponseModel<List<ParentDropdownModelWithSelection>>>
{
    private readonly IRepositoryManager _repository;

    public PackageHotelListQueryHandler(IRepositoryManager repository)
    {
        _repository = repository;
    }

    public async Task<ResponseModel<List<ParentDropdownModelWithSelection>>> Handle(PackageHotelListQuery request, CancellationToken cancellationToken)
    {
        var data = await _repository.packageHotelRepository.Dropdown(request);
        return new ResponseModel<List<ParentDropdownModelWithSelection>>()
        {
            Succeeded = true,
            Message = MessageConstants.Fetched,
            Data = data
        };
    }
}