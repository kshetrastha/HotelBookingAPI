using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using MediatR;

namespace hotelBooking.Application.Features.Package.Queries.DestinationDropdown;
public class DestinationDropdownQuery : IRequest<ResponseModel<List<DestinationDropdownModel>>>
{
    public string Keyword { get; set; }
}

public class DestinationDropdownModel
{
    public Guid Id { get; set; }
    public Guid StaticDetailId { get; set; }
    public int CityId { get; set; }
}

public class DestinationDropdownQueryHandler : IRequestHandler<DestinationDropdownQuery, ResponseModel<List<DestinationDropdownModel>>>
{
    private readonly IRepositoryManager _repository;

    public DestinationDropdownQueryHandler(IRepositoryManager repository)
    {
        _repository = repository;
    }

    public Task<ResponseModel<List<DestinationDropdownModel>>> Handle(DestinationDropdownQuery request, CancellationToken cancellationToken)
    {
        var data = _repository.staticPackage.GetDestination(request);
        throw new NotImplementedException();
    }
}
