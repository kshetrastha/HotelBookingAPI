namespace hotelBooking.Domain.Entities.Transfer.DataTransferObjects;
public class TransferPriceDetailDto : TransferDetailPriceUpdateModel
{
}


public class TransferPriceDetailListDto 
{
    public List<TransferPriceDetailDto> PriceList { get; set; }
}
