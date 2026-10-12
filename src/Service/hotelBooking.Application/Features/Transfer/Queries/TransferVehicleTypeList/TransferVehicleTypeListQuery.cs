using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Transfer.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Transfer.Queries.TransferVehicleTypeList;
public class TransferVehicleTypeListQuery : IRequest<ResponseModel<List<TransferVehicleTypeDto>>>
{
    public Guid Id { get; set; }
}

public class TransferVehicleTypeListQueryHandler : IRequestHandler<TransferVehicleTypeListQuery, ResponseModel<List<TransferVehicleTypeDto>>>
{
    private readonly IRepositoryManager _repository;

    public TransferVehicleTypeListQueryHandler(IRepositoryManager repository)
    {
        _repository = repository;
    }
    public async Task<ResponseModel<List<TransferVehicleTypeDto>>> Handle(TransferVehicleTypeListQuery request, CancellationToken cancellationToken)
    {
        var data = await _repository.transferDetailRepository.VechicleTypes(request.Id);
        return new ResponseModel<List<TransferVehicleTypeDto>>()
        {
            Succeeded = true,
            Data = data,
            Message = MessageConstants.Fetched
        };
    }
}
