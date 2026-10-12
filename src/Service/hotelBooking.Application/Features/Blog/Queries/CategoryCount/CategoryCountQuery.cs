using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Blog.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Blog.Queries.CategoryCount
{
    public class CategoryCountQuery : IRequest<ResponseModel<List<BlogCategoryCountModel>>>
    {
    }
}
