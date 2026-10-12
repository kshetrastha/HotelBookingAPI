using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Transfer.Queries.TransferPlaceList.Dto;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Transfer.Queries.TransferPlaceList;
public class TransferPlaceListQuery : PaginationModel, IRequest<ResponseModel<TransferPlacePaginationDto>>
{
    public string? Keyword { get; set; }
}

public class TransferPlaceListQueryHandler : IRequestHandler<TransferPlaceListQuery, ResponseModel<TransferPlacePaginationDto>>
{
    private readonly IRepositoryManager _repository;

    public TransferPlaceListQueryHandler(IRepositoryManager repository)
    {
        _repository = repository;
    }

    public async Task<ResponseModel<TransferPlacePaginationDto>> Handle(TransferPlaceListQuery request, CancellationToken cancellationToken)
    {
        var data = await _repository.transferPlaceRepository.GetList(request);
        return new ResponseModel<TransferPlacePaginationDto>
        {
            Succeeded = true,
            Message = MessageConstants.Fetched,
            Data = data
        };
    }
}

