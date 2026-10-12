using AutoMapper;
using hotelBooking.Application.Contracts.Persistence.Base;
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
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Repositories.Blog;
using hotelBooking.Infrastructure.Repositories.Booking;
using hotelBooking.Infrastructure.Repositories.Client;
using hotelBooking.Infrastructure.Repositories.Coupon;
using hotelBooking.Infrastructure.Repositories.Dashboard;
using hotelBooking.Infrastructure.Repositories.Destination;
using hotelBooking.Infrastructure.Repositories.DynamicPages;
using hotelBooking.Infrastructure.Repositories.Enquiries;
using hotelBooking.Infrastructure.Repositories.ExternalHotelSurchases;
using hotelBooking.Infrastructure.Repositories.Forex;
using hotelBooking.Infrastructure.Repositories.GlobalSettings;
using hotelBooking.Infrastructure.Repositories.GuideAndTips;
using hotelBooking.Infrastructure.Repositories.Hotel;
using hotelBooking.Infrastructure.Repositories.HotelRates;
using hotelBooking.Infrastructure.Repositories.HotelRoom;
using hotelBooking.Infrastructure.Repositories.Master;
using hotelBooking.Infrastructure.Repositories.Media;
using hotelBooking.Infrastructure.Repositories.Package;
using hotelBooking.Infrastructure.Repositories.PackageMaster;
using hotelBooking.Infrastructure.Repositories.Payment;
using hotelBooking.Infrastructure.Repositories.Region;
using hotelBooking.Infrastructure.Repositories.Transfer;
using hotelBooking.Infrastructure.Repositories.TravelPrologues;
using hotelBooking.Infrastructure.Repositories.UserDetails;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Configuration;
using Quartz;

namespace hotelBooking.Infrastructure.Repositories.Base
{
    public class RepositoryManager : IRepositoryManager
    {
        private RepositoryContext _repositoryContext;
        private readonly IConfiguration _configuration;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IRequestCurrencyService _currency;
        private readonly ISchedulerFactory _schedulerFactory;


        public RepositoryManager(RepositoryContext repositoryContext, IConfiguration configuration, IMapper mapper, IHttpContextAccessor httpContextAccessor, IRequestCurrencyService currency, ISchedulerFactory schedulerFactory)
        {
            _repositoryContext = repositoryContext;
            _configuration = configuration;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _currency = currency;
            _schedulerFactory = schedulerFactory;
        }
        public Task SaveAsync() => _repositoryContext.SaveChangesAsync();

        public IDbContextTransaction BeginTran()
        {
            return _repositoryContext.Database.BeginTransaction();
        }
        public IUserDetailsRepository userDetailsRepository => new UserDetailsRepository(_configuration, _repositoryContext);
        public IUserTransactionRepository userTransactionRepository => new UserTransactionRepository(_configuration, _repositoryContext);
        public IUserHotelRepository userHotelRepository => new UserHotelRepository(_configuration, _repositoryContext);

        #region Payment
        public ITransactionLogRepository transactionLogRepository => new TransactionLogRepository(_configuration, _repositoryContext);
        #endregion

        #region Global Settings
        public IHotelCommissionRepository hotelCommissionRepository => new HotelCommissionRepository(_configuration, _repositoryContext);
        public IGlobalSettingRepository globalSettingRepository => new GlobalSettingRepository(_configuration, _repositoryContext);
        public IHotelPaymentConfigRepository hotelPaymentConfigRepository => new HotelPaymentConfigRepository(_configuration, _repositoryContext);
        #endregion

        #region Forex
        public ICurrencyRateRepository currencyRateRepository => new CurrencyRateRepository(_configuration, _repositoryContext);
        #endregion

        #region Dynamic Page
        public IDynamicPageRepository dynamicPageRepository => new DynamicPageRepository(_configuration, _repositoryContext);
        #endregion

        #region Hotel Config
        public IHotelDetailRepository hotelDetailsRepository => new HotelDetailRepository(_configuration, _repositoryContext, _httpContextAccessor);
        public IHotelAmenitiesRepository hotelAmenitiesRepository => new HotelAmenitiesRepository(_configuration, _repositoryContext);
        public IHotelContactPersonRepository hotelContactPersonRepository => new HotelContactPersonRepository(_configuration, _repositoryContext);
        public IHotelAddressRepository hotelAddressRepository => new HotelAddressRepository(_configuration, _repositoryContext);
        public IHotelFacilitiesRepository hotelFacilitiesRepository => new HotelFacilitiesRepository(_configuration, _repositoryContext);
        public IHotelConfigurationRepository hotelConfigurationRepository => new HotelConfigurationRepository(_configuration, _repositoryContext);
        public IHotelBeddingTypeRepository hotelBeddingTypeRepository => new HotelBeddingTypeRepository(_configuration, _repositoryContext);
        public IHotelBeddingRepository hotelBeddingRepository => new HotelBeddingRepository(_configuration, _repositoryContext);
        public ICountryGroupRepository countryGroupRepository => new CountryGroupRepository(_configuration, _repositoryContext);
        public IPopularLandmarkRepository popularLandmarkRepository => new PopularLandmarkRepository(_configuration, _repositoryContext);
        public IHotelTranscationRepository hotelTranscationRepository => new HotelTranscationRepository(_configuration, _repositoryContext);
        #endregion

        #region Hotel Room Config
        public IHotelRoomAmenitiesRepository hotelRoomAmenitiesRepository => new HotelRoomAmenitiesRepository(_configuration, _repositoryContext);
        public IInventoryRepository inventoryRepository => new InventoryRepository(_configuration, _repositoryContext);
        public IHotelRoomTypeRepository hotelRoomTypeRepository => new HotelRoomTypeRepository(_configuration, _repositoryContext);
        public IHotelRoomFacilitiesRepository hotelRoomFacilitiesRepository => new HotelRoomFacilitiesRepository(_configuration, _repositoryContext);
        public IInclusionsRepository inclusionsRepository => new InclusionsRepository(_configuration, _repositoryContext);
        public IHotelRoomAttributeRepository hotelRoomAttributeRepository => new HotelRoomAttributeRepository(_configuration, _repositoryContext);
        public IHotelRoomNumberRepository hotelRoomNumberRepository => new HotelRoomNumberRepository(_configuration, _repositoryContext);
        #endregion

        #region Room rates
        public IRatePlanRepository ratePlanRepository => new RatePlanRepository(_configuration, _repositoryContext, _mapper);
        public IRateRepository rateRepository => new RateRepository(_configuration, _repositoryContext);
        public IChargeablesRepository chargeablesRepository => new ChargeablesRepository(_configuration, _repositoryContext);
        public IAllotmentRepository allotmentRepository => new AllotmentRepository(_configuration, _repositoryContext);
        public IHotelCancellationRepository hotelCancellationRepository => new HotelCancellationRepository(_configuration, _repositoryContext, _mapper);
        public ISurChargeRepository surChargeRepository => new SurChargeRepository(_configuration, _repositoryContext, _mapper);
        public IMarketRestrictionRepository marketRestrictionRepository => new MarketRestrictionRepository(_configuration, _repositoryContext, _mapper);
        public IHotelRestrictionRepository hotelRestrictionRepository => new HotelRestrictionRepository(_configuration, _repositoryContext, _mapper);
        #endregion

        #region Media
        public IMediaRepository mediaRepository => new MediaRepository(_configuration, _repositoryContext);
        #endregion

        #region Master Config
        public IRoomTypeRepository roomTypeRepository => new RoomTypeRepository(_configuration, _repositoryContext);
        public IMasterAmenitiesRepository masterAmenitiesRepository => new MasterAmenitiesRepository(_configuration, _repositoryContext);
        public IMealTypeRepository mealTypeRepository => new MealTypeRepository(_configuration, _repositoryContext);
        public IRoomAmenitiesRepository roomAmenitiesRepository => new RoomAmenitiesRepository(_configuration, _repositoryContext);
        public IPropertyRepository propertyRepository => new PropertyRepository(_configuration, _repositoryContext);
        public IPhotocategoryRepository photocategoryRepository => new PhotocategoryRepository(_configuration, _repositoryContext);
        public IFacilitiesRepository facilitiesRepository => new FacilitiesRepository(_configuration, _repositoryContext);
        public IBoardBasisRepository boardBasisRepository => new BoardBasisRepository(_configuration, _repositoryContext);
        public IBeddingTypeRepository beddingTypeRepository => new BeddingTypeRepository(_configuration, _repositoryContext);
        public IClientTypeRepository clientTypeRepository => new ClientTypeRepository(_configuration, _repositoryContext);
        public IRoomFacilitiesRepository roomFacilitiesRepository => new RoomFacilitiesRepository(_configuration, _repositoryContext);
        public IRoomAttributeRepository roomAttributeRepository => new RoomAttributeRepository(_configuration, _repositoryContext);
        public IRoomPhotoRepository roomPhotoRepository => new RoomPhotoRepository(_configuration, _repositoryContext);
        public IContactTypeRepository contactTypeRepository => new ContactTypeRepository(_configuration, _repositoryContext);
        public ICancellationPolicyRepository cancellationPolicyRepository => new CancellationPolicyRepository(_configuration, _repositoryContext);
        public ISurChargeTypeRepository surChargeTypeRepository => new SurChargeTypeRepository(_configuration, _repositoryContext);
        public IRestrictionTypeRepository restrictionTypeRepository => new RestrictionTypeRepository(_configuration, _repositoryContext);
        public IHotelChainRepository hotelChainRepository => new HotelChainRepository(_configuration, _repositoryContext);
        public IHotelSubChainRepository hotelSubChainRepository => new HotelSubChainRepository(_configuration, _repositoryContext);
        public IEBankRepository eBankRepository => new EBankRepository(_configuration, _repositoryContext);
        #endregion

        #region Package Master
        public IProductCategoryRepository productCategoryRepository => new ProductCategoryRepository(_configuration, _repositoryContext);
        public IProductSubCategoryRepository productSubCategoryRepository => new ProductSubCategoryRepository(_configuration, _repositoryContext);
        public IMasterActivityRepository masterActivityRepository => new MasterActivityRepository(_configuration, _repositoryContext);
        public IVehicleTypeRepository vehicleTypeRepository => new VehicleTypeRepository(_configuration, _repositoryContext);
        public IPaxRangeRepository paxRangeRepository => new PaxRangeRepository(_configuration, _repositoryContext);
        #endregion

        #region Package
        public IStaticPackageRepository staticPackage => new StaticPackageRepository(_configuration, _repositoryContext);
        public IPackageItineraryRepository packageItineraryRepository => new PackageItineraryRepository(_configuration, _repositoryContext);
        public IDayToDayItineraryRepository dayToDayItinerary => new DayToDayItineraryRepository(_configuration, _repositoryContext);
        public IPackageCancellationRepository packageCancellationRepository => new PackageCancellationRepository(_configuration, _repositoryContext);
        public IStaticPackagePriceRepository staticPackagePriceRepository => new StaticPackagePriceRepository(_configuration, _repositoryContext);
        public IMasterPriceFieldRepository masterPriceFieldRepository => new MasterPriceFieldRepository(_configuration, _repositoryContext);
        public IPackageHotelRepository packageHotelRepository => new PackageHotelRepository(_configuration, _repositoryContext);

        #endregion

        #region Region   
        public IRegionRepository regionRepository => new RegionRepository(_configuration, _repositoryContext, _schedulerFactory);
        #endregion

        #region Booking   
        public IBookingDetailService bookingDetailRepository => new BookingDetailService(_configuration, _repositoryContext,_schedulerFactory);
        public IBookedRoomsService bookedRoomsRepository => new BookedRoomsService(_configuration, _repositoryContext);
        public IBookedRoomDetailService bookedRoomDetailService => new BookedRoomDetailService(_configuration, _repositoryContext);
        public IBookingContactPersonService bookingContactPersonService => new BookingContactPersonService(_configuration, _repositoryContext);
        #endregion

        #region Guide And Tips
        public ITourGuideRepository tourGuideRepository => new TourGuideRepository(_configuration, _repositoryContext);
        #endregion      

        #region Blog
        public IBlogRepository blogRepository => new BlogRepository(_configuration, _repositoryContext);
        #endregion

        #region Enquiry
        public ITourEnquiriyRepository tourEnquiriyRepository => new TourEnquiriyRepository(_configuration, _repositoryContext);
        #endregion

        #region Client
        public IHotelSearchService hotelSearchService => new HotelSearchService(_configuration, _repositoryContext);
        public IHotelBookingService hotelBookingService => new HotelBookingService(_configuration, _repositoryContext);
        public ISearchHistoryService searchHistoryService => new SearchHistoryService(_configuration, _repositoryContext);
        #endregion

        #region Destination
        public IPopularDestinationRepository popularDestinationRepository => new PopularDestinationRepository(_configuration, _repositoryContext);
        #endregion

        #region Transfer
        public ITransferPlaceRepository transferPlaceRepository => new TransferPlaceRepository(_configuration, _repositoryContext);
        public ITransferZoneRepository transferZoneRepository => new TransferZoneRepository(_configuration, _repositoryContext);
        public ITransferDetailRepository transferDetailRepository => new TransferDetailRepository(_configuration, _repositoryContext);
        public ITransferCancellationRepository transferCancellationRepository => new TransferCancellationRepository(_configuration, _repositoryContext);
        public ITransferDetailPriceRepository transferDetailPriceRepository => new TransferDetailPriceRepository(_configuration, _repositoryContext);
        #endregion

        #region Coupon
        public ICouponDetailService couponDetailService => new CouponDetailService(_configuration, _repositoryContext);
        #endregion

        #region Dashboard
        public IDashboardService dashboardService => new DashboardService(_configuration, _repositoryContext);
        #endregion

        #region Travel Prologues   
        public IBookingResponseLogRepository bookingResponseLogRepository => new BookingResponseLogRepository(_configuration, _repositoryContext);
        public IBookingOrderRepository bookingOrderRepository => new BookingOrderRepository(_configuration, _repositoryContext);
        public IBookingCancelLogRepository bookingCancelLogRepository => new BookingCancelLogRepository(_configuration, _repositoryContext);
        public IInternalHotelRepository internalHotelRepository => new InternalHotelRepository(_configuration, _repositoryContext);
        public ITravelAffiliateHotelsRepository travelAffiliateHotelsRepository => new TravelAffiliateHotelsRepository(_configuration, _repositoryContext);
        #endregion 
        public IExternalHotelSurchaseRepository externalHotelSurchaseRepository => new ExternalHotelSurchaseRepository(_configuration, _repositoryContext,_currency);
        public IHotelSupplierSettingsRepository hotelSupplierSettingsRepository  => new hotelBooking.Infrastructure.Repositories.Setting.HotelSupplierSettingsRepository(_configuration, _repositoryContext);
        public IJobSchedulesRepository jobSchedulesRepository => new hotelBooking.Infrastructure.Repositories.Setting.JobSchedulesRepository(_configuration, _repositoryContext);

    }
}
