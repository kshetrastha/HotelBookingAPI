using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Package.DataTransferObjects;
using hotelBooking.Domain.Entities.Transfer.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Transfer.Queries.TransferCancellationDetail;
public class TransferCancellationDetailQuery : IRequest<ResponseModel<TransferCancellationDto>>
{
    public Guid Id { get; set; }
}

public class TransferCancellationDetailQueryHandler : IRequestHandler<TransferCancellationDetailQuery, ResponseModel<TransferCancellationDto>>
{
    private readonly IRepositoryManager _repository;
    private readonly IMapper _mapper;

    public TransferCancellationDetailQueryHandler(IRepositoryManager repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }
    public async Task<ResponseModel<TransferCancellationDto>> Handle(TransferCancellationDetailQuery request, CancellationToken cancellationToken)
    {
        var data = _mapper.Map<TransferCancellationDto>(_repository.transferCancellationRepository.FindById(request.Id));
        return new ResponseModel<TransferCancellationDto>()
        {
            Succeeded = true,
            Data = data,
            Message = MessageConstants.Fetched
        };
    }
}