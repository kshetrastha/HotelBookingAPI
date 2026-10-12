using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Common;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.PackageMaster.Command.UpdateCategory;
public class UpdateCategoryCommand : MasterUpdateModel, IRequest<ResponseModel<string>>
{
}

public class UpdateCategoryCommandHandler : IRequestHandler<UpdateCategoryCommand, ResponseModel<string>>
{
    private readonly IRepositoryManager _repository;
    private readonly IMapper _mapper;

    public UpdateCategoryCommandHandler(IRepositoryManager repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }
    public async Task<ResponseModel<string>> Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
    {
        var data = _repository.productCategoryRepository.FindById(request.Id);
        _mapper.Map(request, data);
        _repository.productCategoryRepository.Update(data);
        await _repository.SaveAsync();
        return new ResponseModel<string>()
        {
            Message = MessageConstants.UpdatedSuccess("Activity"),
            Succeeded = true
        };
    }
}