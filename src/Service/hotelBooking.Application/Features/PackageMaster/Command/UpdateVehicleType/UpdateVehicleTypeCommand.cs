using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.PackageMaster.DatabaseModel;
using hotelBooking.Domain.Entities.PackageMaster.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.PackageMaster.Command.UpdateVehicleType;
public class UpdateVehicleTypeCommand : VehicleTypeDto, IRequest<ResponseModel<string>>
{
}

public class UpdateVehicleTypeCommandHandler : IRequestHandler<UpdateVehicleTypeCommand, ResponseModel<string>>
{
    private readonly IRepositoryManager _repository;
    private readonly IMapper _mapper;

    public UpdateVehicleTypeCommandHandler(IRepositoryManager repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<ResponseModel<string>> Handle(UpdateVehicleTypeCommand request, CancellationToken cancellationToken)
    {
        var data = await _repository.vehicleTypeRepository.Detail(request.Id);
        _mapper.Map(request,data);
        if (request.PaxRange != null)
        {
            // Maintain a list of IDs in the incoming request
            var requestFaqIds = request.PaxRange.Select(faq => faq.Id).ToHashSet();

            // Remove PAX that are not in the request
            var faqsToRemove = data.PaxRange
                 .Where(existingPaxRange => !requestFaqIds.Contains(existingPaxRange.Id))
                 .ToList();

            // Update or add FAQs
            foreach (var faqDto in request.PaxRange)
            {
                var existingPaxRange = data.PaxRange.FirstOrDefault(f => f.Id == faqDto.Id);
                if (existingPaxRange != null)
                    _mapper.Map(faqDto, existingPaxRange);
                else
                {
                    var newPaxRange = _mapper.Map<PaxRange>(faqDto);
                    newPaxRange.VehicleTypeId = data.Id;
                    data.PaxRange.Add(newPaxRange);
                }
            }

            var faqIdsToRemove = data.PaxRange
                .Where(f => !requestFaqIds.Contains(f.Id))
                .ToList();

            foreach (var faq in faqIdsToRemove)
                faq.IsDeleted = true;
        }
        await _repository.vehicleTypeRepository.UpdateAsync(data);
        await _repository.SaveAsync();
        return new ResponseModel<string>()
        {
            Succeeded = true,
            Message = MessageConstants.UpdatedSuccess("Vehicle Type")
        };
    }
}