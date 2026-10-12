using Application.Interface;
using Application.Interface.SuperAdmin.Coupon;
using Application.Models.Common;
using Application.Models.SuperAdmin.Coupon.CouponDetail;
using Application.Models.SuperAdmin.Transfer.TransferDetail;

namespace Application.Repository.SuperAdmin.Coupon;

public class CouponDetailService : ICouponDetailService
{
    private readonly IClientService _client;
    public CouponDetailService(IClientService client)
    {
        _client = client;
    }

    public async Task<ResponseModel<string>> Create(CouponDetailCreateModel model)
    {
        var data = await _client.PostAsync<ResponseModel<string>>("Coupon/Create", model);
        return data;
    }

    public async Task<CouponDetailWithService> GetDetail(Guid Id)
    {
        var data = await _client.GetAsync<ResponseModel<CouponDetailWithService>>($"Coupon/Detail?Id={Id}");
        return data.Data;
    }

    public async Task<CouponPaginationModel> GetList(CouponPaginationModel model)
    {
        var data = await _client.PostAsync<ResponseModel<CouponPaginationModel>>("Coupon/GetList", model);
        if (data.Succeeded)
        {
            return data.Data;
        }
        return model;
    }

    public async Task<ResponseModel<string>> Update(CouponDetailUpdateModel model)
    {
        var data = await _client.PutAsync<ResponseModel<string>>("Coupon/Update", model);
        return data;
    }
}
