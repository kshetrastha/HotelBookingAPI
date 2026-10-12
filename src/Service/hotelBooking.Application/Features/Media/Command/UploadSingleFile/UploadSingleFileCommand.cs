using hotelBooking.Application.Common.Helper.HelperInterface;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Media.DatabaseModel;
using hotelBooking.Shared.ResponseMessage;
using MediatR;
using Microsoft.AspNetCore.Http;
using System.Transactions;

namespace hotelBooking.Application.Features.Media.Command.UploadSingleFile;
public class UploadSingleFileCommand : IRequest<ResponseModel<Guid>>
{
    public string FileLocation { get; set; }
    public IFormFile File { get; set; }
}

public class UploadSingleFileCommandHandler : IRequestHandler<UploadSingleFileCommand, ResponseModel<Guid>>
{
    private readonly IFileHelper _fileHelper;
    private readonly IRepositoryManager _repository;
    public UploadSingleFileCommandHandler(IFileHelper fileHelper, IRepositoryManager repository)
    {
        _fileHelper = fileHelper;
        _repository = repository;
    }
    public async Task<ResponseModel<Guid>> Handle(UploadSingleFileCommand request, CancellationToken cancellationToken)
    {
        try
        {
            using (TransactionScope scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                var saveUrl = $"Files/{request.FileLocation}";
                var data = await _fileHelper.UploadSingleFiles(saveUrl, request.File, SaveInDatabase);
                await _repository.SaveAsync();
                scope.Complete();
                return new ResponseModel<Guid>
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