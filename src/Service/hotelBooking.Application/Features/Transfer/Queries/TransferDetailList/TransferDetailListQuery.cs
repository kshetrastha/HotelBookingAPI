using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Transfer.Queries.TransferDetailList.Dto;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Transfer.Queries.TransferDetailList;
public class TransferDetailListQuery : PaginationModel, IRequest<ResponseModel<TransferDetailPaginationDto>>
{
    public string? Keyword { get; set; }
}


public class TransferDetailListQueryHandler : IRequestHandler<TransferDetailListQuery, ResponseModel<TransferDetailPaginationDto>>
{
    private readonly IRepositoryManager _repository;
    public TransferDetailListQueryHandler(IRepositoryManager repository)
    {
        _repository = repository;
    }

    public async Task<ResponseModel<TransferDetailPaginationDto>> Handle(TransferDetailListQuery request, CancellationToken cancellationToken)
    {
        var data = await _repository.transferDetailRepository.GetList(request);
        return new ResponseModel<TransferDetailPaginationDto>
        {
            Succeeded = true,
            Message = MessageConstants.Fetched,
            Data = data
        };
    }
}
