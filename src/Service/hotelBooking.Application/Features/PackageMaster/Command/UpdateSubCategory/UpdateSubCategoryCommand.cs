using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.PackageMaster.Command.UpdateActivity;
using hotelBooking.Domain.Common;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.PackageMaster.Command.UpdateSubCategory;
public class UpdateSubCategoryCommand : MasterUpdateModel, IRequest<ResponseModel<string>>
{
    public Guid ProductCategoryId { get; set; }
}

public class UpdateSubCategoryCommandHandler : IRequestHandler<UpdateSubCategoryCommand, ResponseModel<string>>
{
    private readonly IRepositoryManager _repository;
    private readonly IMapper _mapper;

    public UpdateSubCategoryCommandHandler(IRepositoryManager repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<ResponseModel<string>> Handle(UpdateSubCategoryCommand request, CancellationToken cancellationToken)
    {
        var data = _repository.productSubCategoryRepository.FindById(request.Id);
        _mapper.Map(request, data);
        _repository.productSubCategoryRepository.Update(data);
        await _repository.SaveAsync();
        return new ResponseModel<string>()
        {
            Message = MessageConstants.UpdatedSuccess("Activity"),
            Succeeded = true
        };
    }
}
