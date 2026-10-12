using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Package.DatabaseModel;
using hotelBooking.Domain.Entities.Package.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Package.Command.CreatePackageCancelation;
public class CreatePackageCancelationCommand : PackageCancelationCreateModel, IRequest<ResponseModel<string>>
{
}

public class CreatePackageCancelationCommandHandler : IRequestHandler<CreatePackageCancelationCommand, ResponseModel<string>>
{
    private readonly IRepositoryManager _repository;
    private readonly IMapper _mapper;

    public CreatePackageCancelationCommandHandler(IRepositoryManager repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<ResponseModel<string>> Handle(CreatePackageCancelationCommand request, CancellationToken cancellationToken)
    {
        PackageCancellation data = new();
        _mapper.Map(request, data);
        _repository.packageCancellationRepository.Create(data);
        await _repository.SaveAsync();
        return new ResponseModel<string>()
        {
            Succeeded = true,
            Message = MessageConstants.CreatedSuccess("Cancellation")
        };
    }
}
