using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Package.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Package.Queries.StaticPackageDetail;
public class StaticPackageDetailQuery : IRequest<ResponseModel<StaticPackageDto>>
{
    public Guid Id { get; set; }
}

public record StaticPackageDetailQueryHandler : IRequestHandler<StaticPackageDetailQuery, ResponseModel<StaticPackageDto>>
{
    private readonly IRepositoryManager _repository;

    public StaticPackageDetailQueryHandler(IRepositoryManager repository)
    {
        _repository = repository;
    }

    public async Task<ResponseModel<StaticPackageDto>> Handle(StaticPackageDetailQuery request, CancellationToken cancellationToken)
    {
        var data = await _repository.staticPackage.Detail(request.Id);
        return new ResponseModel<StaticPackageDto>()
        {
            Data = data,
            Succeeded = true,
            Message = MessageConstants.Fetched
        };
    }
}
