using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Package.DatabaseModel;
using hotelBooking.Domain.Entities.Package.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Package.Command.CreateUpdateStaticPrice;
public class CreateUpdateStaticPriceCommand : IRequest<ResponseModel<string>>
{
    public Guid StaticDetailId { get; set; }
    public List<CreateUpdateStaticPriceModel> PriceList { get; set; }
}

public class CreateUpdateStaticPriceCommandHandler : IRequestHandler<CreateUpdateStaticPriceCommand, ResponseModel<string>>
{
    private readonly IRepositoryManager _repository;
    private readonly IMapper _mapper;

    public CreateUpdateStaticPriceCommandHandler(IRepositoryManager repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<ResponseModel<string>> Handle(CreateUpdateStaticPriceCommand request, CancellationToken cancellationToken)
    {
        var package = _mapper.Map<List<StaticPackagePrice>>(request.PriceList);
        await _repository.staticPackagePriceRepository.UpdateRangeAsync(package);
        await _repository.SaveAsync();
        return new ResponseModel<string>()
        {
            Succeeded = true,
            Message = MessageConstants.UpdatedSuccess("Price")
        };
    }
}
