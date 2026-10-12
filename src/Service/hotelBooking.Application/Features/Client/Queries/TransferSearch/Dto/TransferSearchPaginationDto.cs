using hotelBooking.Domain.Entities.Transfer.DataTransferObjects;

namespace hotelBooking.Application.Features.Client.Queries.TransferSearch.Dto;
public class TransferSearchPaginationDto
{
    public int TotalRows { get; set; }
    public List<ClientTransferListModel> DataList { get; set; }
}
