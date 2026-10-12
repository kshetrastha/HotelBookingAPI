using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Hotel.Queries.GetParentHotelDropDown.Dto;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.PackageMaster.Queries.CategoryDropdown;
public class CategoryDropdownQuery : IRequest<ResponseModel<List<ParentDropdownModel>>>
{
    public string? Keyword { get; set; }
}

public class CategoryDropdownQueryHandler : IRequestHandler<CategoryDropdownQuery, ResponseModel<List<ParentDropdownModel>>>
{
    private readonly IRepositoryManager _repository;

    public CategoryDropdownQueryHandler(IRepositoryManager repository)
    {
        _repository = repository;
    }

    public async Task<ResponseModel<List<ParentDropdownModel>>> Handle(CategoryDropdownQuery request, CancellationToken cancellationToken)
    {
        var data = _repository.productCategoryRepository.FindByCondition(x => (string.IsNullOrWhiteSpace(request.Keyword) || x.Name.Contains(request.Keyword)) && x.IsActive && !x.IsDeleted, false).Select(x => new ParentDropdownModel()
        {
            Id = x.Id,
            Name = x.Name
        }).ToList();
        return new ResponseModel<List<ParentDropdownModel>>()
        {
            Data = data,
            Message = MessageConstants.Fetched,
            Succeeded = true
        };
    }
}