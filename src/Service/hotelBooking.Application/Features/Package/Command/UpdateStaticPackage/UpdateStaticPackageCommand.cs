using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Package.DatabaseModel;
using hotelBooking.Domain.Entities.Package.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace hotelBooking.Application.Features.Package.Command.UpdateStaticPackage;

public class UpdateStaticPackageCommand : StaticPackageDto, IRequest<ResponseModel<string>>
{
}

public class UpdateStaticPackageCommandHandler : IRequestHandler<UpdateStaticPackageCommand, ResponseModel<string>>
{
    private readonly IRepositoryManager _repository;
    private readonly IMapper _mapper;

    public UpdateStaticPackageCommandHandler(IRepositoryManager repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<ResponseModel<string>> Handle(UpdateStaticPackageCommand request, CancellationToken cancellationToken)
    {
        var data = await _repository.staticPackage.FindByCondition(x => x.Id == request.Id, false).Include(x => x.Destination)
            .Include(x=> x.PackageItinerary).FirstOrDefaultAsync();
        _mapper.Map(request, data);
        if (request.Destination != null)
        {
            // Maintain a list of IDs in the incoming request
            var requestIds = request.Destination.Select(faq => faq.Id).ToHashSet();

            // Remove FAQs that are not in the request
            var faqsToRemove = data.Destination
                 .Where(existingIds => !requestIds.Contains(existingIds.Id))
                 .ToList();

            // Update or add FAQs
            foreach (var faqDto in request.Destination)
            {
                var existingIds = data.Destination.FirstOrDefault(f => f.Id == faqDto.Id);
                if (existingIds != null)
                    _mapper.Map(faqDto, existingIds);
                else
                {
                    var newFaq = _mapper.Map<PackageDestination>(faqDto);
                    newFaq.StaticDetailId = data.Id;
                    data.Destination.Add(newFaq);
                }
            }

            var IdsToRemove = data.Destination
                .Where(f => !requestIds.Contains(f.Id))
                .ToList();

            foreach (var dest in IdsToRemove)
                dest.IsDeleted = true;
        }
        _repository.staticPackage.Update(data);
        await _repository.SaveAsync();
        return new ResponseModel<string>()
        {
            Message = MessageConstants.UpdatedSuccess("Package"),
            Succeeded = true,
        };
    }
}
