using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Package.DatabaseModel;
using hotelBooking.Domain.Entities.Package.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Package.Command.CreateStaticPackage;
public class CreateStaticPackageCommand : StaticPackageCreateModel, IRequest<ResponseModel<Guid>>
{

}

public class CreateStaticPackageCommandHandler : IRequestHandler<CreateStaticPackageCommand, ResponseModel<Guid>>
{
    private readonly IRepositoryManager _repository;
    private readonly IMapper _mapper;

    public CreateStaticPackageCommandHandler(IRepositoryManager repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<ResponseModel<Guid>> Handle(CreateStaticPackageCommand request, CancellationToken cancellationToken)
    {
        var data = _mapper.Map<StaticDetail>(request);
        _repository.staticPackage.Create(data);
        await _repository.SaveAsync();
        return new ResponseModel<Guid>()
        {
            Data = data.Id,
            Succeeded = true,
            Message = MessageConstants.CreatedSuccess("Package")
        };
    }
}
