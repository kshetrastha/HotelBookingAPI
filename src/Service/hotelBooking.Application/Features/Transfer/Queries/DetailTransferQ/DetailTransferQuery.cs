using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Transfer.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Transfer.Queries.DetailTransferQ;
public class DetailTransferQuery : IRequest<ResponseModel<TransferDetailDto>>
{
    public Guid Id { get; set; }
}

public class DetailTransferQueryHandler : IRequestHandler<DetailTransferQuery, ResponseModel<TransferDetailDto>>
{
    private readonly IRepositoryManager _repository;
    private readonly IMapper _mapper;

    public DetailTransferQueryHandler(IRepositoryManager repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<ResponseModel<TransferDetailDto>> Handle(DetailTransferQuery request, CancellationToken cancellationToken)
    {
        var detail = await _repository.transferDetailRepository.GetById(request.Id);
        var data = _mapper.Map<TransferDetailDto>(detail);
        data.ZoneToIds = detail.TransferDetailZone.Where(x => !x.IsFromZone && !x.IsDeleted).Select(x=> x.TransferZoneId).ToList();
        data.ZoneFromIds = detail.TransferDetailZone.Where(x => x.IsFromZone && !x.IsDeleted).Select(x=> x.TransferZoneId).ToList();
        data.VehicleTypeIds = detail.VehicleType.Where(x => !x.IsDeleted).Select(x=> x.VehicleTypeId).ToList();
        data.CityFromName = detail.CityFrom.CityName;
        data.CityToName = detail.CityTo.CityName;

        return new ResponseModel<TransferDetailDto>()
        {
            Succeeded = true,
            Message = MessageConstants.Fetched,
            Data = data
        };
    }
}