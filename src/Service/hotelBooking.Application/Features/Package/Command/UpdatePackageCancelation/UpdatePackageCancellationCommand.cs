using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Package.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Package.Command.UpdatePackageCancelation;
public class UpdatePackageCancellationCommand : PackageCancelationCreateModel, IRequest<ResponseModel<string>>
{
    public Guid Id { get; set; }
}

public class UpdatePackageCancellationCommandHandler : IRequestHandler<UpdatePackageCancellationCommand, ResponseModel<string>>
{
    private readonly IRepositoryManager _repository;
    private readonly IMapper _mapper;

    public UpdatePackageCancellationCommandHandler(IRepositoryManager repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<ResponseModel<string>> Handle(UpdatePackageCancellationCommand request, CancellationToken cancellationToken)
    {
        var data = _repository.packageCancellationRepository.FindById(request.Id);
        _mapper.Map(request, data);
        _repository.packageCancellationRepository.Update(data);
        await _repository.SaveAsync();
        return new ResponseModel<string>()
        {
            Message = MessageConstants.UpdatedSuccess("Package Cancellation"),
            Succeeded = true,
        };
    }
}
