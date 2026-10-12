using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.PackageMaster.Queries.VehicleTypeList.Dto;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.PackageMaster.Queries.VehicleTypeList;
public class VehicleTypeListQuery : PaginationModel, IRequest<ResponseModel<VehicleTypePaginationDto>>
{
    public string? Keyword { get; set; }
    public int ActiveStatus { get; set; }
}

public class VehicleTypeListQueryHandler : IRequestHandler<VehicleTypeListQuery, ResponseModel<VehicleTypePaginationDto>>
{
    private readonly IRepositoryManager _repository;

    public VehicleTypeListQueryHandler(IRepositoryManager repository)
    {
        _repository = repository;
    }

    public async Task<ResponseModel<VehicleTypePaginationDto>> Handle(VehicleTypeListQuery request, CancellationToken cancellationToken)
    {
        var data = await _repository.vehicleTypeRepository.GetList(request);
        return new ResponseModel<VehicleTypePaginationDto>
        {
            Succeeded = true,
            Message = MessageConstants.Fetched,
            Data = data
        };
    }
}
