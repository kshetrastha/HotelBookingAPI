using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Package.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace hotelBooking.Application.Features.Package.Queries.MasterPriceFieldList;
public class MasterPriceFieldListQuery : IRequest<ResponseModel<List<MasterPriceFieldDto>>>
{
}

public class MasterPriceFieldListQueryHandler : IRequestHandler<MasterPriceFieldListQuery, ResponseModel<List<MasterPriceFieldDto>>>
{
    private readonly IRepositoryManager _repository;

    public MasterPriceFieldListQueryHandler(IRepositoryManager repository)
    {
        _repository = repository;
    }

    public async Task<ResponseModel<List<MasterPriceFieldDto>>> Handle(MasterPriceFieldListQuery request, CancellationToken cancellationToken)
    {
        var data = await _repository.masterPriceFieldRepository.FindByCondition(x => x.IsActive && !x.IsDeleted, false).OrderBy(x => x.Order)
            .Select(x => new MasterPriceFieldDto()
            {
                Id = x.Id,
                Name = x.Name,
                Order = x.Order
            }).ToListAsync();
        return new ResponseModel<List<MasterPriceFieldDto>>()
        {
            Data = data,
            Succeeded = true,
            Message = MessageConstants.Fetched
        };
    }
}
