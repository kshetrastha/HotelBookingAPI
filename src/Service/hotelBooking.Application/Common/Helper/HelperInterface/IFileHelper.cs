using hotelBooking.Domain.Common;
using hotelBooking.Domain.Entities.Media.DatabaseModel;
using Microsoft.AspNetCore.Http;
using System.Text.RegularExpressions;

namespace hotelBooking.Application.Common.Helper.HelperInterface
{
    public interface IFileHelper
    {
        delegate Task<Guid> MyFunctionDelegate(FileDetail model);
        Task<List<Guid>> UploadMultipleFiles(string destination, List<IFormFile> files,
            MyFunctionDelegate createInDatabase);

        Task<Guid> UploadSingleFiles(string destination, IFormFile file,
            MyFunctionDelegate createInDatabase);

        Task<bool> UploadedFile(IFormFile file, string folder);
        Task<string> UploadFile(Match match, string destination);
    }
}
