using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.PackageMaster.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.PackageMaster.Queries.SubCategoryDetail;
public class SubCategoryDetailQuery : IRequest<ResponseModel<ProductSubCategoryDto>>
{
    public Guid Id { get; set; }
}

public class SubCategoryDetailQueryHandler : IRequestHandler<SubCategoryDetailQuery, ResponseModel<ProductSubCategoryDto>>
{
    private readonly IRepositoryManager _repository;
    public SubCategoryDetailQueryHandler(IRepositoryManager repository)
    {
        _repository = repository;
    }

    public async Task<ResponseModel<ProductSubCategoryDto>> Handle(SubCategoryDetailQuery request, CancellationToken cancellationToken)
    {
        var data = await _repository.productSubCategoryRepository.Detail(request.Id);
        return new ResponseModel<ProductSubCategoryDto>()
        {
            Data = data,
            Succeeded = true,
            Message = MessageConstants.Fetched
        };
    }
}