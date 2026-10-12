using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Package.Queries.ClientStaticPackageList;
public class ClientStaticPackageListQuery : IRequest<ResponseModel<object>>
{
    public int? Nationality { get; set; }
    public DateOnly CheckInDate { get; set; } = DateOnly.FromDateTime(DateTime.Now);
    public int Room { get; set; } = 1;
    public int Adult { get; set; } = 1;
    public int Child { get; set; } = 0;
    public string? Keyword { get; set; }
    public int PageNum { get; set; } = 1;
    public string? Origin { get; set; }
    public Guid? Id { get; set; }
    public bool IsFeatured { get; set; }
    public bool IsRecommendation { get; set; }
    public string? Destination { get; set; }
}

public class ClientStaticPackageListQueryHandler : IRequestHandler<ClientStaticPackageListQuery, ResponseModel<object>>
{
    private readonly IRepositoryManager _repository;

    public ClientStaticPackageListQueryHandler(IRepositoryManager repository)
    {
        _repository = repository;
    }

    public async Task<ResponseModel<object>> Handle(ClientStaticPackageListQuery request, CancellationToken cancellationToken)
    {
        var data = await _repository.staticPackage.GetList(request);
        return new ResponseModel<object>()
        {
            Data = data,
            Succeeded = true,
            Message = MessageConstants.Fetched
        };
    }
}
