using Application.Enum;
using Application.Models.Common;
using Application.Models.SuperAdmin.Hotel.Common;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Policy;

namespace Application.Models.SuperAdmin.ExternalHotelSurcharges
{
    public class SurchargePaginationModel
    {
        public SurchargePaginationModel() => PaginationSetting = new PaginationModel();
        public PaginationModel PaginationSetting { get; set; }
        public string? Keyword { get; set; }
        public int ActiveStatus { get; set; }
        public List<SurchargeListModel> DataList { get; set; }

    }

    public class SurchargeListModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public string SelectedDays { get; set; }
        public double? Amount { get; set; }
        public bool IsAmountPercentage { get; set; }
        public Guid SurChargeTypeId { get; set; }
        public string SurchargeType { get; set; }
        public int RoomCategory { get; set; }
        public int Source { get; set; }
        public bool IsActive { get; set; }
        public bool isDeleted { get; set; }
        public Guid SurchargeId { get; set; }

        public DateTime CreatedDate { get; set; }
    }

    public class CreateExternalSurchargeModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public string SelectedDays { get; set; }
        public Guid SurChargeTypeId { get; set; }
        public double? Amount { get; set; }
        public bool IsAmountPercentage { get; set; }
        public List<int> HotelRoomTypeIds { get; set; }
        public bool IsChild { get; set; }
        public bool IsActive { get; set; }
        public int Source { get; set; }
        public Guid SurchargeId { get; set; }
        public ChargeFor ChargeFor { get; set; }
        public List<SelectListItem> RoomTypeList { get; set; } = new List<SelectListItem>();
        public List<HotelDropdownModel> SurchargeTypeList { get; set; } = new List<HotelDropdownModel>();
    }
    public class UpdateExternalSurchargeModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public string SelectedDays { get; set; }
        public Guid SurChargeTypeId { get; set; }
        public double? Amount { get; set; }
        public bool IsAmountPercentage { get; set; }
        public int RoomCategory { get; set; }
        public bool IsChild { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
        public int Source { get; set; }
        public Guid SurchargeId { get; set; }

        public ChargeFor ChargeFor { get; set; }
        public List<SelectListItem> RoomTypeList { get; set; } = new List<SelectListItem>();
        public List<HotelDropdownModel> SurchargeTypeList { get; set; } = new List<HotelDropdownModel>();
    }

    
}
