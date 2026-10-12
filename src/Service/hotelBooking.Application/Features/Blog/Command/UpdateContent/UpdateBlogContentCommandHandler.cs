using hotelBooking.Application.Common.Helper.HelperInterface;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.GuideAndTips.Command.UpdateContent;
using hotelBooking.Shared.ResponseMessage;
using MediatR;
using System.Text.RegularExpressions;

namespace hotelBooking.Application.Features.Blog.Command.UpdateContent
{
    public class UpdateBlogContentCommandHandler : IRequestHandler<UpdateBlogContentCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;
        private readonly IFileHelper _fileHelper;

        public UpdateBlogContentCommandHandler(IRepositoryManager repository, IFileHelper fileHelper)
        {
            _repository = repository;
            _fileHelper = fileHelper;
        }

        public async Task<ResponseModel<string>> Handle(UpdateBlogContentCommand request, CancellationToken cancellationToken)
        {
            var data = _repository.blogRepository.FindById(request.Id);
            data.Content = await ManageContent(request);
            await _repository.blogRepository.UpdateAsync(data);
            await _repository.SaveAsync();
            return new ResponseModel<string>(MessageConstants.UpdatedSuccess("Blog Content"));
        }

        public async Task<string> ManageContent(UpdateBlogContentCommand request)
        {
            var base64ImagePattern = @"<img.*?src=""data:image/(?<type>.+?);base64,(?<data>.+?)"".*?>";
            var regex = new Regex(base64ImagePattern);
            var matches = regex.Matches(request.Content);
            foreach (Match match in matches)
            {
                var imageUrl = await _fileHelper.UploadFile(match, $"Files/Blog/{request.Id}");
                var newImgTag = Regex.Replace(match.Value, @"src=""data:image/.+?;base64,.+?""", $"src=\"{imageUrl}\"");
                request.Content = request.Content.Replace(match.Value, newImgTag);
                request.Content = request.Content.Replace(match.Value, match.Value.Replace(match.Groups["data"].Value, imageUrl));
            }
            return request.Content;
        }

    }
}
