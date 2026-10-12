using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.PackageMaster.Queries.SubCategoryList.Dto;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.PackageMaster.Queries.SubCategoryList;
public class SubCategoryListQuery : PaginationModel, IRequest<ResponseModel<SubCategoryPaginationDto>>
{
    public string? Keyword { get; set; }
    public int ActiveStatus { get; set; }
}

public class SubCategoryListQueryHandler : IRequestHandler<SubCategoryListQuery, ResponseModel<SubCategoryPaginationDto>>
{
    private readonly IRepositoryManager _repository;
    public SubCategoryListQueryHandler(IRepositoryManager repository)
    {
        _repository = repository;
    }
    public async Task<ResponseModel<SubCategoryPaginationDto>> Handle(SubCategoryListQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var data = await _repository.productSubCategoryRepository.GetList(request);
            return new ResponseModel<SubCategoryPaginationDto>
            {
                Succeeded = true,
                Message = MessageConstants.Fetched,
                Data = data
            };
        }
        catch (Exception)
        {
            throw;
        }
    }
}