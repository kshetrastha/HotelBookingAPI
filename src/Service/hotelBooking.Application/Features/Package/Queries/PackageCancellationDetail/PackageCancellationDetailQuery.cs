using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Package.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Package.Queries.PackageCancellationDetail;
public class PackageCancellationDetailQuery : IRequest<ResponseModel<PackageCancelationDto>>
{
    public Guid Id { get; set; }
}

public class PackageCancellationDetailQueryHandler : IRequestHandler<PackageCancellationDetailQuery, ResponseModel<PackageCancelationDto>>
{
    private readonly IRepositoryManager _repository;
    private readonly IMapper _mapper;

    public PackageCancellationDetailQueryHandler(IRepositoryManager repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<ResponseModel<PackageCancelationDto>> Handle(PackageCancellationDetailQuery request, CancellationToken cancellationToken)
    {
        var data = _mapper.Map<PackageCancelationDto>(_repository.packageCancellationRepository.FindById(request.Id));
        return new ResponseModel<PackageCancelationDto>()
        {
            Succeeded = true,
            Data = data,
            Message = MessageConstants.Fetched 
        };
    }
}
