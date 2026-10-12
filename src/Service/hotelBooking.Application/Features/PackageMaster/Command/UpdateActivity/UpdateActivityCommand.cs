using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Common;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.PackageMaster.Command.UpdateActivity;
public class UpdateActivityCommand : MasterUpdateModel, IRequest<ResponseModel<string>>
{
}

public class UpdateActivityCommandHandler : IRequestHandler<UpdateActivityCommand, ResponseModel<string>>
{
    private readonly IRepositoryManager _repository;
    private readonly IMapper _mapper;

    public UpdateActivityCommandHandler(IRepositoryManager repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<ResponseModel<string>> Handle(UpdateActivityCommand request, CancellationToken cancellationToken)
    {
        var data = _repository.masterActivityRepository.FindById(request.Id);
        _mapper.Map(request, data);
        _repository.masterActivityRepository.Update(data);
        await _repository.SaveAsync();
        return new ResponseModel<string>()
        {
            Message = MessageConstants.UpdatedSuccess("Activity"),
            Succeeded = true
        };
    }
}
