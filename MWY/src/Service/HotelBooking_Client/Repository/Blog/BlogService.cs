using HotelBooking_Client.Interface;
using HotelBooking_Client.Interface.Blog;
using HotelBooking_Client.Models.Blog;
using HotelBooking_Client.Models.Common;
using System.Reflection;

namespace HotelBooking_Client.Repository.Blog
{
    public class BlogService : IBlogService
    {
        private readonly IClientService _client;

        public BlogService(IClientService client)
        {
            _client = client;
        }

        public async Task<BlogDetailViewModel> GetDetail(Guid Id)
        {
            var data = await _client.GetAsync<ResponseModel<BlogDetailViewModel>>($"Blog/GetDetail?Id={Id}");
            return data.Data;
        }

        public async Task<List<BlogListViewModel>> GetPopular()
        {
            var data = await _client.GetAsync<ResponseModel<List<BlogListViewModel>>>($"Blog/GetPopular");
            return data.Data;
        }

        public async Task ViewCount(Guid Id)
        {
            await _client.GetAsync<ResponseModel<string>>($"Blog/ViewCount?Id={Id}");
        }

        public async Task<BlogPaginationModel> GetAll(BlogPaginationModel model)
        {
            var data = await _client.PostAsync<ResponseModel<BlogPaginationModel>>("Blog/GetList", model);
            return data.Data;
        }

        public async Task<List<BlogCategoryCountModel>> CategoryCount()
        {
            var data = await _client.GetAsync<ResponseModel<List<BlogCategoryCountModel>>>("Blog/CategotyCount");
            return data.Data;
        }
    }
}
