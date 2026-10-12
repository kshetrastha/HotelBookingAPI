using Application.Interface;
using Application.Interface.SuperAdmin.Blog;
using Application.Models.Common;
using Application.Models.SuperAdmin.Blog;
using Application.Models.SuperAdmin.TourGuide.TourModel;

namespace Application.Repository.SuperAdmin.Blog
{
    public class BlogService : IBlogService
    {
        private readonly IClientService _client;

        public BlogService(IClientService client)
        {
            _client = client;
        }

        public async Task<ResponseModel<Guid>> CreateUpdate(BlogCreateUpdateModel model)
        {
            var data = await _client.PostAsync<ResponseModel<Guid>>("Blog/Create", model);
            return data;
        }

        public async Task<ResponseModel<string>> DeleteFile(Guid Id)
        {
            var data = await _client.PostAsync<ResponseModel<string>>("Media/DeleteFile", Id);
            return data;
        }

        public async Task<ResponseModel<string>> SaveContent(TourContentModel model)
        {
            var data = await _client.PostAsync<ResponseModel<string>>("Blog/UpdateContent", model);
            return data;
        }

        public async Task<BlogPaginationModel> GetAll(BlogPaginationModel model)
        {
            var data = await _client.PostAsync<ResponseModel<BlogPaginationModel>>("Blog/GetList", model);
            return data.Data;
        }

        public async Task<BlogCreateUpdateModel> GetDetail(Guid Id)
        {
            var data = await _client.GetAsync<ResponseModel<BlogCreateUpdateModel>>($"Blog/GetDetail?Id={Id}");
            return data.Data;
        }
    }
}
