//using hotelBooking.Application.Common.Helper.HelperInterface;
//using hotelBooking.Application.Common.Model;
//using hotelBooking.Application.Contracts.Persistence.Base;
//using hotelBooking.Domain.Common;
//using hotelBooking.Domain.Entities.HotelRoom.DatabaseModel;
//using MediatR;
//using System.Transactions;

//namespace hotelBooking.Application.Features.HotelRoom.Command.UploadHotelRoomFile
//{
//    public class UploadHotelRoomFileCommandHandler : IRequestHandler<UploadHotelRoomFileCommand, ResponseModel<List<FileResponseModel>>>
//    {
//        private readonly IFileHelper _fileHelper;
//        private readonly IRepositoryManager _repository;
//        public UploadHotelRoomFileCommandHandler(IFileHelper fileHelper, IRepositoryManager repository)
//        {
//            _fileHelper = fileHelper;
//            _repository = repository;
//        }
//        public async Task<ResponseModel<List<FileResponseModel>>> Handle(UploadHotelRoomFileCommand request, CancellationToken cancellationToken)
//        {
//            try
//            {
//                using (TransactionScope scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
//                {
//                    var saveUrl = $"Files/Hotel/{request.HotelId}/{request.HotelRoomTypeId}/{request.FileTypeId}";
//                    var data = await _fileHelper.UploadMultipleFiles(saveUrl, request.Files, SaveInDatabase, request.HotelRoomTypeId, request.FileTypeId);
//                    await _repository.SaveAsync();
//                    scope.Complete();
//                    return new ResponseModel<List<FileResponseModel>>
//                    {
//                        Message = "Uploaded successfully",
//                        Succeeded = true,
//                    };
//                }
//            }
//            catch (Exception)
//            {
//                throw;
//            }
//        }
//        public async Task SaveInDatabase(FileResponseModel model, Guid? Id, Guid? typeId)
//        {
//            _repository.hotelRoomFilesRepository.Create(new HotelRoomFiles
//            {
//                HotelRoomTypeId = Id.Value,
//                OriginalName = model.File.FileName,
//                FileName = model.SavedFileName,
//                FileURL = model.SavedLocation,
//                ContentType = model.File.ContentType,
//                PhotoCategoryId = typeId.Value
//            });
//        }
//    }
//}
