using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Package.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace hotelBooking.Application.Features.Package.Command.ClientStaticPriceDetail;
public class ClientStaticPriceDetailQuery : IRequest<ResponseModel<List<ClientStaticPriceDto>>>
{
    public Guid Id { get; set; }
}

public class ClientStaticPriceDetailQueryHandler : IRequestHandler<ClientStaticPriceDetailQuery, ResponseModel<List<ClientStaticPriceDto>>>
{
    private readonly IRepositoryManager _repository;
    public ClientStaticPriceDetailQueryHandler(IRepositoryManager repository)
    {
        _repository = repository;
    }

    public async Task<ResponseModel<List<ClientStaticPriceDto>>> Handle(ClientStaticPriceDetailQuery request, CancellationToken cancellationToken)
    {
        var data = _repository.staticPackagePriceRepository.FindByCondition(x => x.StaticDetailId == request.Id, false).Include(x => x.MasterPrice)
            .Select(x => new ClientStaticPriceDto()
            {
                Cost = x.Cost,
                IsMarkupPercentage = x.IsMarkupPercentage,
                Markup = x.Markup,
                Selling = x.Selling,
                Type = x.MasterPrice.Name,
                Order = x.MasterPrice.Order
            }).ToList();
        return new ResponseModel<List<ClientStaticPriceDto>>()
        {
            Data = data,
            Succeeded = true,
            Message = MessageConstants.Fetched
        };
    }
}
