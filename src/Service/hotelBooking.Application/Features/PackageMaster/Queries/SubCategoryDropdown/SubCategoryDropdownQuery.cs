using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Hotel.Queries.GetParentHotelDropDown.Dto;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.PackageMaster.Queries.SubCategoryDropdown;
public class SubCategoryDropdownQuery : IRequest<ResponseModel<List<ParentDropdownModel>>>
{
    public Guid Id { get; set; }
    public string? Keyword { get; set; }
}

public class SubCategoryDropdownQueryHandler : IRequestHandler<SubCategoryDropdownQuery, ResponseModel<List<ParentDropdownModel>>>
{
    private readonly IRepositoryManager _repository;

    public SubCategoryDropdownQueryHandler(IRepositoryManager repository)
    {
        _repository = repository;
    }

    public async Task<ResponseModel<List<ParentDropdownModel>>> Handle(SubCategoryDropdownQuery request, CancellationToken cancellationToken)
    {
        var data = _repository.productSubCategoryRepository
            .FindByCondition(x => (string.IsNullOrWhiteSpace(request.Keyword) || x.Name.Contains(request.Keyword)) 
            && x.IsActive && !x.IsDeleted && x.ProductCategoryId == request.Id, false).Select(x => new ParentDropdownModel()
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