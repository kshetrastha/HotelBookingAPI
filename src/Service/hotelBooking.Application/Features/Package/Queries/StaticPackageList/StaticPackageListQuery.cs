using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Package.Queries.StaticPackageList.Dto;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Package.Queries.StaticPackageList;
public class StaticPackageListQuery : PaginationModel, IRequest<ResponseModel<StaticPackagePaginationDto>>
{
    public string? Keyword { get; set; }
    public int ActiveStatus { get; set; }
}

public class StaticPackageListQueryHandler : IRequestHandler<StaticPackageListQuery, ResponseModel<StaticPackagePaginationDto>>
{
    private readonly IRepositoryManager _repository;

    public StaticPackageListQueryHandler(IRepositoryManager repository)
    {
        _repository = repository;
    }

    public async Task<ResponseModel<StaticPackagePaginationDto>> Handle(StaticPackageListQuery request, CancellationToken cancellationToken)
    {
        var data = await _repository.staticPackage.GetList(request);
        return new ResponseModel<StaticPackagePaginationDto>()
        {
            Data = data,
            Succeeded = true,
            Message = MessageConstants.Fetched
        };
    }
}
