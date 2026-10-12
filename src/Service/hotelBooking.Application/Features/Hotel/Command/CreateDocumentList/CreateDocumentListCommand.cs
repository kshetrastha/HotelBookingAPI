using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Client.DatabaseModel;
using hotelBooking.Domain.Entities.Client.DataTransferObjects;
using hotelBooking.Shared.Enumerations.BookingEnumerations;
using hotelBooking.Shared.ResponseMessage;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace hotelBooking.Application.Features.Hotel.Command.CreateDocumentList;
public class CreateDocumentListCommand : IRequest<ResponseModel<string>>
{
    public string BookingNumber { get; set; }
    public List<DocumentListModel> DocumentList { get; set; }
}

public class CreateDocumentListCommandHandler : IRequestHandler<CreateDocumentListCommand, ResponseModel<string>>
{
    private readonly IRepositoryManager _repository;

    public CreateDocumentListCommandHandler(IRepositoryManager repository)
    {
        _repository = repository;
    }

    public async Task<ResponseModel<string>> Handle(CreateDocumentListCommand request, CancellationToken cancellationToken)
    {
        var contactPerson = _repository.bookingDetailRepository.FindByCondition(x => x.BookingNumber == request.BookingNumber, false)
            .Include(x => x.ContactPerson).Select(x => x.ContactPerson).FirstOrDefault();
        contactPerson.DocumentList = await GetDocuments(request.DocumentList, contactPerson.BookingDetailId);
        _repository.bookingContactPersonService.Update(contactPerson);
        await _repository.SaveAsync();
        return new ResponseModel<string>()
        {
            Succeeded = true,
            Message = MessageConstants.CreatedSuccess("Documents")
        };
    }


    public async Task<List<ContactPersonDocument>> GetDocuments(List<DocumentListModel> docList, Guid contactPersonId)
    {
        List<ContactPersonDocument> dataList = new();
        foreach (var docs in docList)
        {
            ContactPersonDocument doc = new();
            doc.IdNo = docs.IdNo;
            doc.Type = docs.Type;
            doc.TargetId = contactPersonId;
            doc.TargetType = (int)DocumentTargetType.ContactPerson;
            doc.FrontDocumentFileId = docs.FrontDocumentFileId;
            doc.BackDocumentFileId = docs.BackDocumentFileId;
            dataList.Add(doc);
        }
        return dataList;
    }
}