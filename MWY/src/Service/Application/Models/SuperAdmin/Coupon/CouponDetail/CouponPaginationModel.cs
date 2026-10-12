using Application.Models.Common;
using Application.Models.SuperAdmin.Transfer.TransferDetail;
using System.Text.Json.Serialization;

namespace Application.Models.SuperAdmin.Coupon.CouponDetail;

public class CouponPaginationModel
{
    public CouponPaginationModel() => PaginationSetting = new PaginationModel();

    public PaginationModel PaginationSetting { get; set; }
    public string? Keyword { get; set; }

    [JsonIgnore]
    public List<CouponDetailDto> DataList { get; set; }
}


