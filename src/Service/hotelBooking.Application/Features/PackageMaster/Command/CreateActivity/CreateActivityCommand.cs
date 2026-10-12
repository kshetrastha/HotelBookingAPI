using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Common;
using hotelBooking.Domain.Entities.PackageMaster.DatabaseModel;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.PackageMaster.Command.CreateActivity;
public class CreateActivityCommand : MasterCreateModel, IRequest<ResponseModel<string>>
{
}

public class CreateActivityCommandHandler : IRequestHandler<CreateActivityCommand, ResponseModel<string>>
{
    private readonly IRepositoryManager _repository;
    private readonly IMapper _mapper;

    public CreateActivityCommandHandler(IRepositoryManager repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }
    public async Task<ResponseModel<string>> Handle(CreateActivityCommand request, CancellationToken cancellationToken)
    {
        var data = _mapper.Map<MasterActivity>(request);
        _repository.masterActivityRepository.Create(data);
        await _repository.SaveAsync();
        return new ResponseModel<string>()
        {
            Message = MessageConstants.CreatedSuccess("Activity"),
            Succeeded = true
        };
    }
}
