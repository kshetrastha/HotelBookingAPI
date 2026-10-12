using hotelBooking.Application.Common.Helper.HelperInterface;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Media.DatabaseModel;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Command.UploadHotelFile
{
    public class UploadHotelFileCommandHandler : IRequestHandler<UploadHotelFileCommand, ResponseModel<string>>
    {
        private readonly IFileHelper _fileHelper;
        private readonly IRepositoryManager _repository;
        public UploadHotelFileCommandHandler(IFileHelper fileHelper, IRepositoryManager repository)
        {
            _fileHelper = fileHelper;
            _repository = repository;
        }
        public async Task<ResponseModel<string>> Handle(UploadHotelFileCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var data = new List<FileMapping>();
                foreach (var item in request.FileIds)
                {
                    data.Add(new FileMapping { FileDetailId = item, TargetId = request.Id, FileCategoryId = request.FileTypeId });
                }
                await _repository.mediaRepository.AddOrUpdate(data);
                await _repository.SaveAsync();
                return new ResponseModel<string>(true,MessageConstants.CreatedSuccess("Files"),null);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        //public async Task<Guid> SaveInDatabase(FileResponseModel model)
        //{
        //    return await _repository.mediaRepository.Create(new FileDetail
        //    {
        //        OriginalName = model.File.FileName,
        //        FileName = model.SavedFileName,
        //        FileURL = model.SavedLocation,
        //        ContentType = model.File.ContentType,
        //    });
        //}
    }
}
