using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Transfer.DatabaseModel;
using hotelBooking.Domain.Entities.Transfer.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Transfer.Command.UpdateTransferPrice;
public class UpdateTransferPriceCommand : TransferDetailPriceUpdateModel, IRequest<ResponseModel<string>>
{
}

public class UpdateTransferPriceCommandHandler : IRequestHandler<UpdateTransferPriceCommand, ResponseModel<string>>
{
    private readonly IRepositoryManager _repository;
    private readonly IMapper _mapper;
    public UpdateTransferPriceCommandHandler(IRepositoryManager repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<ResponseModel<string>> Handle(UpdateTransferPriceCommand request, CancellationToken cancellationToken)
    {
        var data = await _repository.transferDetailPriceRepository.Detail(request.Id);
        _mapper.Map(request, data);
        await PerServicePrice(data,request.TransferPricePerService);
        await HandleSICPrice(data, request.TransferSICPrice);
        await HandlePriceRange(data, request.TransferPriceRange);
        await _repository.SaveAsync();
        return new ResponseModel<string>()
        {
            Succeeded = true,
            Message = MessageConstants.UpdatedSuccess("Price")
        };
    }

    public async Task PerServicePrice(TransferDetailPrice model, List<TransferPricePerServiceModel> services)
    {
        var Ids = services.Select(s => s.Id).ToHashSet();

        foreach (var service in services)
        {
            var existingService = model.TransferPricePerService.FirstOrDefault(p => p.Id == service.Id);

            if (existingService == null)
            {
                var newPrice = _mapper.Map<TransferPricePerService>(service);
                newPrice.TransferDetailPriceId = model.Id;
                newPrice.IsDeleted = false;
                model.TransferPricePerService.Add(newPrice);
            }
            else
            {
                _mapper.Map(service ,existingService);
                if (existingService.IsDeleted)
                    existingService.IsDeleted = false;
            }
        }

        // Mark services as deleted if not in the updated list
        foreach (var service in model.TransferPricePerService.Where(p => !Ids.Contains(p.Id)))
        {
            service.IsDeleted = true;
        }
    }

    public async Task HandleSICPrice(TransferDetailPrice model, List<TransferSICPriceModel> updatedSICPrices)
    {
        var Ids = updatedSICPrices.Select(s => s.Id).ToHashSet();

        foreach (var sicPrice in updatedSICPrices)
        {
            var existingSICPrice = model.TransferSICPrice.FirstOrDefault(p => p.Id == sicPrice.Id);

            if (existingSICPrice == null)
            {
                var newPrice = _mapper.Map<TransferSICPrice>(sicPrice);
                newPrice.TransferDetailPriceId = model.Id;
                newPrice.IsDeleted = false;
                model.TransferSICPrice.Add(newPrice);
            }
            else
            {
                _mapper.Map(sicPrice, existingSICPrice);
                if (existingSICPrice.IsDeleted)
                    existingSICPrice.IsDeleted = false;
            }
        }

        foreach (var sicPrice in model.TransferSICPrice.Where(p => !Ids.Contains(p.Id)))
        {
            sicPrice.IsDeleted = true;
        }
    }

    public async Task HandlePriceRange(TransferDetailPrice model, List<TransferPriceRangeModel> updatedPriceRanges)
    {
        var Ids = updatedPriceRanges.Select(p => p.Id).ToHashSet();

        foreach (var priceRange in updatedPriceRanges)
        {
            var existingPriceRange = model.TransferPriceRange.FirstOrDefault(p => p.Id == priceRange.Id);

            if (existingPriceRange == null)
            {
                var newPrice = _mapper.Map<TransferPriceRange>(priceRange);
                newPrice.TransferDetailPriceId = model.Id;
                newPrice.IsDeleted = false;
                model.TransferPriceRange.Add(newPrice);
            }
            else
            {
                _mapper.Map(priceRange, existingPriceRange);
                if (existingPriceRange.IsDeleted)
                    existingPriceRange.IsDeleted = false;
            }
        }

        foreach (var priceRange in model.TransferPriceRange.Where(p => !Ids.Contains(p.Id)))
        {
            priceRange.IsDeleted = true;
        }
    }
}
