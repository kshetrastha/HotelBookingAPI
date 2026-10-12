using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Blog.DataTransferObjects;
using hotelBooking.Shared.Enumerations.BlogEnumeration;
using hotelBooking.Shared.ResponseMessage;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace hotelBooking.Application.Features.Blog.Queries.CategoryCount
{
    public class CategoryCountQueryHandler : IRequestHandler<CategoryCountQuery, ResponseModel<List<BlogCategoryCountModel>>>
    {
        private readonly IRepositoryManager _repository;

        public CategoryCountQueryHandler(IRepositoryManager  repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<List<BlogCategoryCountModel>>> Handle(CategoryCountQuery request, CancellationToken cancellationToken)
        {
            var allCategories = Enum.GetValues(typeof(BlogEnum)).Cast<BlogEnum>();

            var data =  await _repository.blogRepository.FindAll(false).Where(x => x.IsActive && !x.IsDeleted).GroupBy(x => x.Category).Select(x => new
            {
                Category = x.Key,
                Count = x.Count()
            }).ToListAsync();

            var result = allCategories.Select(category => new BlogCategoryCountModel{
                Category = category,
                Count = data.FirstOrDefault(d => d.Category == category)?.Count ?? 0
            }).ToList();

            return new ResponseModel<List<BlogCategoryCountModel>>()
            {
                Data = result,
                Succeeded = true,
                Message = MessageConstants.Fetched
            };
        }
    }
}
