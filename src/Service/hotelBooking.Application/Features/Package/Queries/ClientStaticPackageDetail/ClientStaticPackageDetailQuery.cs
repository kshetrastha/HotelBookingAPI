using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Package.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Package.Queries.ClientStaticPackageDetail;
public class ClientStaticPackageDetailQuery : IRequest<ResponseModel<ClientStaticPackageDetailModel>>
{
    public Guid Id { get; set; }
    public string? Origin { get; set; }
}

public class ClientStaticPackageDetailQueryHandler : IRequestHandler<ClientStaticPackageDetailQuery, ResponseModel<ClientStaticPackageDetailModel>>
{
    private readonly IRepositoryManager _repository;

    public ClientStaticPackageDetailQueryHandler(IRepositoryManager repository)
    {
        _repository = repository;
    }

    public async Task<ResponseModel<ClientStaticPackageDetailModel>> Handle(ClientStaticPackageDetailQuery request, CancellationToken cancellationToken)
    {
        var data = await _repository.staticPackage.ClientDetail(request);
        return new ResponseModel<ClientStaticPackageDetailModel>(true, MessageConstants.Fetched, data);
    }
}