using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.PackageMaster.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.PackageMaster.Queries.VehicleTypeDetail;
public class VehicleTypeDetailQuery : IRequest<ResponseModel<VehicleTypeDto>>
{
    public Guid Id { get; set; }
}

public record VehicleTypeDetailQueryHandler : IRequestHandler<VehicleTypeDetailQuery, ResponseModel<VehicleTypeDto>>
{
    private readonly IRepositoryManager _repository;

    public VehicleTypeDetailQueryHandler(IRepositoryManager repository)
    {
        _repository = repository;
    }
    public async Task<ResponseModel<VehicleTypeDto>> Handle(VehicleTypeDetailQuery request, CancellationToken cancellationToken)
    {
        var data = await _repository.vehicleTypeRepository.DetailDto(request.Id);
        return new ResponseModel<VehicleTypeDto>()
        {
            Succeeded = true,
            Message = MessageConstants.Fetched,
            Data = data
        };
    }
}
