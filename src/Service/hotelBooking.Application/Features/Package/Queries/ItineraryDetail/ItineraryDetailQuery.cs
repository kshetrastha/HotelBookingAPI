using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Package.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Package.Queries.ItineraryDetail;
public class ItineraryDetailQuery : IRequest<ResponseModel<PackageItineraryDto>>
{
    public Guid Id { get; set; }
    public string? Origin { get; set; }
}

public class ItineraryDetailQueryHandler : IRequestHandler<ItineraryDetailQuery, ResponseModel<PackageItineraryDto>>
{
    private readonly IRepositoryManager _repository;

    public ItineraryDetailQueryHandler(IRepositoryManager repository)
    {
        _repository = repository;
    }

    public async Task<ResponseModel<PackageItineraryDto>> Handle(ItineraryDetailQuery request, CancellationToken cancellationToken)
    {
        var data = await _repository.packageItineraryRepository.Detail(request.Id);
        data.Origin = request.Origin;
        return new ResponseModel<PackageItineraryDto>()
        {
            Data = data,
            Succeeded = true,
            Message = MessageConstants.Fetched
        };
    }
}
