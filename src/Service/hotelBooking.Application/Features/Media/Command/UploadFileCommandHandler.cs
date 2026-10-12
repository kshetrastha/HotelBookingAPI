using hotelBooking.Application.Common.Helper.HelperInterface;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Media.DatabaseModel;
using hotelBooking.Shared.ResponseMessage;
using MediatR;
using System.Transactions;

namespace hotelBooking.Application.Features.Media.Command
{
    public class UploadFileCommandHandler : IRequestHandler<UploadFileCommand, ResponseModel<List<Guid>>>
    {
        private readonly IFileHelper _fileHelper;
        private readonly IRepositoryManager _repository;
        public UploadFileCommandHandler(IFileHelper fileHelper, IRepositoryManager repository)
        {
            _fileHelper = fileHelper;
            _repository = repository;
        }

        public async Task<ResponseModel<List<Guid>>> Handle(UploadFileCommand request, CancellationToken cancellationToken)
        {
            try
            {
                using (TransactionScope scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                {
                    var saveUrl = $"Files/{request.FileLocation}";
                    var data = await _fileHelper.UploadMultipleFiles(saveUrl, request.Files, SaveInDatabase);
                    await _repository.SaveAsync();
                    scope.Complete();
                    return new ResponseModel<List<Guid>>
                    {
                        Data = data,
                        Message = MessageConstants.FileUploadSuccess,
                        Succeeded = true,
                    };
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<Guid> SaveInDatabase(FileDetail model)
        {
            return await _repository.mediaRepository.Create(model);
        }
    }
}
