using hotelBooking.Application.Contracts.Persistence.Blog;
using hotelBooking.Application.Contracts.Persistence.Booking;
using hotelBooking.Application.Contracts.Persistence.Client;
using hotelBooking.Application.Contracts.Persistence.Coupon;
using hotelBooking.Application.Contracts.Persistence.Dashboard;
using hotelBooking.Application.Contracts.Persistence.Destination;
using hotelBooking.Application.Contracts.Persistence.DynamicPages;
using hotelBooking.Application.Contracts.Persistence.Enquiries;
using hotelBooking.Application.Contracts.Persistence.ExternalHotelSurchases;
using hotelBooking.Application.Contracts.Persistence.Forex;
using hotelBooking.Application.Contracts.Persistence.GlobalSettings;
using hotelBooking.Application.Contracts.Persistence.GuideAndTips;
using hotelBooking.Application.Contracts.Persistence.Hotel;
using hotelBooking.Application.Contracts.Persistence.HotelRates;
using hotelBooking.Application.Contracts.Persistence.HotelRoom;
using hotelBooking.Application.Contracts.Persistence.Master;
using hotelBooking.Application.Contracts.Persistence.Media;
using hotelBooking.Application.Contracts.Persistence.Package;
using hotelBooking.Application.Contracts.Persistence.PackageMaster;
using hotelBooking.Application.Contracts.Persistence.Payment;
using hotelBooking.Application.Contracts.Persistence.Region;
using hotelBooking.Application.Contracts.Persistence.Setting;
using hotelBooking.Application.Contracts.Persistence.Transfer;
using hotelBooking.Application.Contracts.Persistence.TravelPrologues;
using hotelBooking.Application.Contracts.Persistence.UserDetails;
using Microsoft.EntityFrameworkCore.Storage;

namespace hotelBooking.Application.Contracts.Persistence.Base
{
    public interface IRepositoryManager
    {
        Task SaveAsync();
        IDbContextTransaction BeginTran();
        IUserDetailsRepository userDetailsRepository { get; }
        IUserTransactionRepository userTransactionRepository { get; }
        IUserHotelRepository userHotelRepository { get; }

        #region Payment
        ITransactionLogRepository transactionLogRepository { get; }
        #endregion

        #region Global Settings
        IHotelCommissionRepository hotelCommissionRepository { get; }
        IGlobalSettingRepository globalSettingRepository { get; }
        IHotelPaymentConfigRepository hotelPaymentConfigRepository { get; }
        #endregion

        #region Forex
        ICurrencyRateRepository currencyRateRepository { get; }
        #endregion

        #region Dynamic Page
        IDynamicPageRepository dynamicPageRepository { get; }
        #endregion

        #region Hotel Configuration
        IHotelDetailRepository hotelDetailsRepository { get; }
        IHotelAmenitiesRepository hotelAmenitiesRepository { get; }
        IHotelContactPersonRepository hotelContactPersonRepository { get; }
        IHotelAddressRepository hotelAddressRepository { get; }
        IHotelFacilitiesRepository hotelFacilitiesRepository { get; }
        IHotelConfigurationRepository hotelConfigurationRepository { get; }
        IHotelBeddingTypeRepository hotelBeddingTypeRepository { get; }
        IHotelBeddingRepository hotelBeddingRepository { get; }
        ICountryGroupRepository countryGroupRepository { get; }
        IPopularLandmarkRepository popularLandmarkRepository { get; }
        IHotelTranscationRepository hotelTranscationRepository { get; }
        #endregion

        #region Room Configuration      
        IHotelRoomAmenitiesRepository hotelRoomAmenitiesRepository { get; }
        IInventoryRepository inventoryRepository { get; }
        IHotelRoomTypeRepository hotelRoomTypeRepository { get; }
        IHotelRoomFacilitiesRepository hotelRoomFacilitiesRepository { get; }
        IInclusionsRepository inclusionsRepository { get; }
        IHotelRoomAttributeRepository hotelRoomAttributeRepository { get; }
        IHotelRoomNumberRepository hotelRoomNumberRepository { get; }
        #endregion

        #region Room rates
        IRatePlanRepository ratePlanRepository { get; }
        IRateRepository rateRepository { get; }
        IChargeablesRepository chargeablesRepository { get; }
        IAllotmentRepository allotmentRepository { get; }
        IHotelCancellationRepository hotelCancellationRepository { get; }
        ISurChargeRepository surChargeRepository { get; }
        IMarketRestrictionRepository marketRestrictionRepository { get; }
        IHotelRestrictionRepository hotelRestrictionRepository { get; }
        #endregion

        #region Media
        IMediaRepository mediaRepository { get; }
        #endregion

        #region Master Configuration
        IRoomTypeRepository roomTypeRepository { get; }
        IMasterAmenitiesRepository masterAmenitiesRepository { get; }
        IMealTypeRepository mealTypeRepository { get; }
        IPropertyRepository propertyRepository { get; }
        IRoomAmenitiesRepository roomAmenitiesRepository { get; }
        IPhotocategoryRepository photocategoryRepository { get; }
        IFacilitiesRepository facilitiesRepository { get; }
        IBoardBasisRepository boardBasisRepository { get; }
        IBeddingTypeRepository beddingTypeRepository { get; }
        IClientTypeRepository clientTypeRepository { get; }
        ICancellationPolicyRepository cancellationPolicyRepository { get; }
        IRoomFacilitiesRepository roomFacilitiesRepository { get; }
        IRoomAttributeRepository roomAttributeRepository { get; }
        IRoomPhotoRepository roomPhotoRepository { get; }
        IContactTypeRepository contactTypeRepository { get; }
        ISurChargeTypeRepository surChargeTypeRepository { get; }
        IRestrictionTypeRepository restrictionTypeRepository { get; }
        IHotelChainRepository hotelChainRepository { get; }
        IHotelSubChainRepository hotelSubChainRepository { get; }
        IEBankRepository eBankRepository { get; }
        #endregion

        #region Package Master
        IProductCategoryRepository productCategoryRepository { get; }
        IProductSubCategoryRepository productSubCategoryRepository { get; }
        IMasterActivityRepository masterActivityRepository { get; }
        IVehicleTypeRepository vehicleTypeRepository { get; }
        IPaxRangeRepository paxRangeRepository { get; }
        #endregion

        #region Package
        IStaticPackageRepository staticPackage { get; }
        IPackageItineraryRepository packageItineraryRepository { get; }
        IDayToDayItineraryRepository dayToDayItinerary { get; }
        IPackageCancellationRepository packageCancellationRepository { get; }
        IStaticPackagePriceRepository staticPackagePriceRepository { get; }
        IMasterPriceFieldRepository masterPriceFieldRepository { get; }
        IPackageHotelRepository packageHotelRepository { get; }
        #endregion

        #region Region
        IRegionRepository regionRepository { get; }
        #endregion

        #region Booking
        IBookingDetailService bookingDetailRepository { get; }
        IBookedRoomsService bookedRoomsRepository { get; }
        IBookedRoomDetailService bookedRoomDetailService { get; }
        IBookingContactPersonService bookingContactPersonService { get; }
        #endregion

        #region Guide And Tips
        ITourGuideRepository tourGuideRepository { get; }
        #endregion

        #region Blog
        IBlogRepository blogRepository { get; }
        #endregion

        #region Enquiry
        ITourEnquiriyRepository tourEnquiriyRepository { get; }
        #endregion

        #region Client
        IHotelSearchService hotelSearchService { get; }
        IHotelBookingService hotelBookingService { get; }
        ISearchHistoryService searchHistoryService { get; }
        #endregion

        #region Destination
        IPopularDestinationRepository popularDestinationRepository { get; }
        #endregion

        #region Transfer
        ITransferPlaceRepository transferPlaceRepository { get; }
        ITransferZoneRepository transferZoneRepository { get; }
        ITransferDetailRepository transferDetailRepository { get; }
        ITransferCancellationRepository transferCancellationRepository { get; }
        ITransferDetailPriceRepository transferDetailPriceRepository { get; }
        #endregion

        #region Coupon
        ICouponDetailService couponDetailService { get; }
        #endregion

        #region Dashboard
        IDashboardService dashboardService { get; }
        #endregion

        #region travel Prologue
        IBookingResponseLogRepository bookingResponseLogRepository { get; }
        IBookingOrderRepository bookingOrderRepository { get; }
        IBookingCancelLogRepository bookingCancelLogRepository { get; }
        IInternalHotelRepository internalHotelRepository { get; }
        ITravelAffiliateHotelsRepository travelAffiliateHotelsRepository { get; }
        #endregion
        IExternalHotelSurchaseRepository externalHotelSurchaseRepository { get; }
        IHotelSupplierSettingsRepository hotelSupplierSettingsRepository { get; }
        IJobSchedulesRepository jobSchedulesRepository { get; }
        }
}
