using hotelBooking.Application.Common.AppSession;
using hotelBooking.Application.Contracts.Persistence.AppClients;
using hotelBooking.Application.Models.Users;
using hotelBooking.Domain.Entities;
using hotelBooking.Domain.Entities.Blog.DatabaseModel;
using hotelBooking.Domain.Entities.Booking.DatabaseModel;
using hotelBooking.Domain.Entities.Client.DatabaseModel;
using hotelBooking.Domain.Entities.Coupon.DatabaseModel;
using hotelBooking.Domain.Entities.Cregis.DatabaseEntity;
using hotelBooking.Domain.Entities.Destination.DatabaseModel;
using hotelBooking.Domain.Entities.DynamicPages.DatabaseModel;
using hotelBooking.Domain.Entities.Enquiries.DatabaseModel;
using hotelBooking.Domain.Entities.ExternalHotelSurcharges.DatabaseModel;
using hotelBooking.Domain.Entities.Forex;
using hotelBooking.Domain.Entities.GlobalSettings.DatabaseModel;
using hotelBooking.Domain.Entities.GuideAndTips.DatabaseModel;
using hotelBooking.Domain.Entities.Hotel.DatbaseModel;
using hotelBooking.Domain.Entities.HotelRoom.DatabaseModel;
using hotelBooking.Domain.Entities.Master.DatabaseModel;
using hotelBooking.Domain.Entities.Media.DatabaseModel;
using hotelBooking.Domain.Entities.Package.DatabaseModel;
using hotelBooking.Domain.Entities.PackageMaster.DatabaseModel;
using hotelBooking.Domain.Entities.Payment.DatabaseModel;
using hotelBooking.Domain.Entities.Region.DatabaseModel;
using hotelBooking.Domain.Entities.RoomRates.DatabaseModel;
using hotelBooking.Domain.Entities.Settings.DatabaseModel;
using hotelBooking.Domain.Entities.Tenant.DatabaseEntity;
using hotelBooking.Domain.Entities.Transfer.DatabaseModel;
using hotelBooking.Domain.Entities.TravelPrologue;
using hotelBooking.Domain.Entities.UserDetails.DatabaseModel;
using hotelBooking.Infrastructure.Auditing;
using hotelBooking.Infrastructure.Converter;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using ServiceRestriction.Domain.Entities.Coupon.DatabaseModel;
using System.ComponentModel;
using System.Reflection;

namespace hotelBooking.Infrastructure.Persistence.Context
{
    public partial class RepositoryContext : IdentityDbContext<ApplicationUser, ApplicationRole,
string, IdentityUserClaim<string>, IdentityUserRole<string>, IdentityUserLogin<string>, ApplicationRoleClaim, IdentityUserToken<string>>
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        protected readonly ICurrentUser _currentUser;

        protected readonly IAppClientContext _appClientContext;
        public DbSet<Trail> AuditTrails => Set<Trail>();
        public DbSet<UserDetail> UserDetails => Set<UserDetail>();
        public DbSet<UserTransaction> UserTransactions => Set<UserTransaction>();
        public DbSet<UserHotel> UserHotels => Set<UserHotel>();
        public DbSet<ApplicationRefreshToken> ApplicationRefreshToken => Set<ApplicationRefreshToken>();

        #region Transactions
        public DbSet<TransactionLog> TransactionLog => Set<TransactionLog>();
        #endregion

        #region Global Setting
        public DbSet<GlobalSetting> GlobalSetting => Set<GlobalSetting>();
        public DbSet<HotelCommission> HotelCommission => Set<HotelCommission>();
        public DbSet<HotelPaymentConfig> HotelPaymentConfig => Set<HotelPaymentConfig>();
        #endregion

        #region Forex
        public DbSet<CurrencyRate> CurrencyRate => Set<CurrencyRate>();
        #endregion

        #region Dynamic Page
        public DbSet<DynamicPage> DynamicPage => Set<DynamicPage>();
        #endregion

        #region Booking

        public DbSet<BookingDetail> BookingDetail => Set<BookingDetail>();
        public DbSet<BookingDetailList> BookingDetailList => Set<BookingDetailList>();
        public DbSet<BookedRooms> BookedRooms => Set<BookedRooms>();
        public DbSet<BookedRoomDetail> BookedRoomDetails => Set<BookedRoomDetail>();
        public DbSet<BookingUserDetail> BookingUserDetails => Set<BookingUserDetail>();

        #endregion

        #region Client
        public DbSet<ContactPerson> ContactPerson => Set<ContactPerson>();
        public DbSet<ContactPersonDocument> ContactPersonDocument => Set<ContactPersonDocument>();
        public DbSet<SearchHistory> SearchHistory => Set<SearchHistory>();

        #endregion

        #region Region DbSets

        public DbSet<Country> Country => Set<Country>();
        public DbSet<State> State => Set<State>();
        public DbSet<City> City => Set<City>();

        #endregion

        #region Hotel DbSets

        public DbSet<HotelDetails> HotelDetails => Set<HotelDetails>();
        public DbSet<HotelAmenities> HotelAmenities => Set<HotelAmenities>();
        public DbSet<HotelAddress> HotelAddress => Set<HotelAddress>();
        public DbSet<HotelFacilities> HotelFacilities => Set<HotelFacilities>();
        public DbSet<HotelContactPerson> HotelContactPerson => Set<HotelContactPerson>();
        public DbSet<HotelConfiguration> HotelConfiguration => Set<HotelConfiguration>();
        public DbSet<HotelStories> HotelStories => Set<HotelStories>();
        public DbSet<ChildConfig> ChildConfig => Set<ChildConfig>();
        public DbSet<HotelBeddings> HotelBeddings => Set<HotelBeddings>();
        public DbSet<PopularLandmark> PopularLandmarks => Set<PopularLandmark>();
        public DbSet<HotelTranscation> HotelTranscation => Set<HotelTranscation>();
        #endregion

        #region Hotel Room DbSets
        public DbSet<HotelBeddingType> HotelBeddingType => Set<HotelBeddingType>();
        public DbSet<HotelRoomType> HotelRoomType => Set<HotelRoomType>();
        public DbSet<HotelRoomAmenities> HotelRoomAmenities => Set<HotelRoomAmenities>();
        public DbSet<BeddingRoomTypeMatrix> BeddingRoomTypeMatrix => Set<BeddingRoomTypeMatrix>();
        public DbSet<HotelRoomFacilities> HotelRoomFacilities => Set<HotelRoomFacilities>();
        public DbSet<BeddingRoomTypeAttribute> BeddingRoomTypeAttribute => Set<BeddingRoomTypeAttribute>();
        public DbSet<Inclusions> Inclusions => Set<Inclusions>();
        public DbSet<HotelRoomNumber> HotelRoomNumbers => Set<HotelRoomNumber>();

        #endregion

        #region Room rates

        public DbSet<RatePlan> RatePlan => Set<RatePlan>();
        public DbSet<Rate> Rate => Set<Rate>();
        public DbSet<Chargeables> Chargeables => Set<Chargeables>();
        public DbSet<Allotment> Allotment => Set<Allotment>();
        public DbSet<HotelCancellation> HotelCancellation => Set<HotelCancellation>();
        public DbSet<HotelRestriction> HotelRestriction => Set<HotelRestriction>();
        public DbSet<MealPlan> MealPlan => Set<MealPlan>();
        public DbSet<ChildMealPlan> ChildMealPlan => Set<ChildMealPlan>();
        public DbSet<ExtraBedConfig> ExtraBedConfig => Set<ExtraBedConfig>();
        public DbSet<ChildExtraBedConfig> ChildExtraBedConfig => Set<ChildExtraBedConfig>();
        public DbSet<SurCharge> SurCharge => Set<SurCharge>();
        public DbSet<MarketRestriction> MarketRestriction => Set<MarketRestriction>();

        #endregion

        #region Master DbSets

        public DbSet<RoomAmenities> RoomAmenities => Set<RoomAmenities>();
        public DbSet<MealType> MealType => Set<MealType>();
        public DbSet<Amenities> Amenities => Set<Amenities>();
        public DbSet<Property> Property => Set<Property>();
        public DbSet<RoomAttribute> RoomAttribute => Set<RoomAttribute>();
        public DbSet<RoomType> RoomType => Set<RoomType>();
        public DbSet<RoomFacilities> RoomFacilities => Set<RoomFacilities>();
        public DbSet<PhotoCategory> PhotoCategory => Set<PhotoCategory>();
        public DbSet<Facilities> Facilities => Set<Facilities>();
        public DbSet<BoardBasis> BoardBasis => Set<BoardBasis>();
        public DbSet<ClientType> ClientType => Set<ClientType>();
        public DbSet<CancellationPolicy> CancellationPolicy => Set<CancellationPolicy>();
        public DbSet<BeddingType> BeddingType => Set<BeddingType>();
        public DbSet<RoomPhoto> RoomPhoto => Set<RoomPhoto>();
        public DbSet<GroupName> GroupName => Set<GroupName>();
        public DbSet<CountryWiseGroup> CountryWiseGroup => Set<CountryWiseGroup>();
        public DbSet<ContactType> ContactType => Set<ContactType>();
        public DbSet<SurChargeType> SurChargeType => Set<SurChargeType>();
        public DbSet<RestrictionType> RestrictionType => Set<RestrictionType>();
        public DbSet<HotelChain> HotelChain => Set<HotelChain>();
        public DbSet<HotelSubChain> HotelSubChain => Set<HotelSubChain>();
        public DbSet<EBankCode> EBankCode => Set<EBankCode>();
        #endregion

        #region Package Master
        public DbSet<MasterActivity> Activities => Set<MasterActivity>();
        public DbSet<ProductCategory> Category => Set<ProductCategory>();
        public DbSet<ProductSubCategory> SubCategory => Set<ProductSubCategory>();
        public DbSet<VehicleType> VehicleType => Set<VehicleType>();
        public DbSet<PaxRange> PaxRange => Set<PaxRange>();
        #endregion

        #region Packge
        public DbSet<MasterPriceField> MasterPriceField => Set<MasterPriceField>();
        public DbSet<DayToDayItinerary> DayToDayItinerary => Set<DayToDayItinerary>();
        public DbSet<PackageCancellation> PackageCancellation => Set<PackageCancellation>();
        public DbSet<PackageDestination> PackageDestination => Set<PackageDestination>();
        public DbSet<PackageItinerary> PackageItinerary => Set<PackageItinerary>();
        public DbSet<StaticDetail> StaticDetail => Set<StaticDetail>();
        public DbSet<StaticPackagePrice> StaticPackagePrice => Set<StaticPackagePrice>();
        //public DbSet<PackageBooking> PackageBooking => Set<PackageBooking>();
        public DbSet<RequestRoomPrice> RequestRoomPrice => Set<RequestRoomPrice>();
        //public DbSet<PackageContactPerson> PackageContactPerson => Set<PackageContactPerson>();
        public DbSet<PackageHotel> PackageHotel => Set<PackageHotel>();
        #endregion

        #region Media
        public DbSet<FileDetail> FileDetail => Set<FileDetail>();
        public DbSet<FileMapping> FileMapping => Set<FileMapping>();
        #endregion

        #region Tours and Travel
        public DbSet<TourGuide> TourGuide => Set<TourGuide>();
        #endregion

        #region Blog
        public DbSet<BlogDetail> BlogDetail => Set<BlogDetail>();
        #endregion

        #region Enquiries
        public DbSet<TourEnquiries> TourEnquiries => Set<TourEnquiries>();
        #endregion

        #region Destination
        public DbSet<PopularDestiation> PopularDestiation => Set<PopularDestiation>();
        public DbSet<LocalWeather> LocalWeather => Set<LocalWeather>();
        public DbSet<BestVisitTime> BestVisitTime => Set<BestVisitTime>();

        #endregion

        #region Transfer
        public DbSet<TransferPlace> TransferPlace => Set<TransferPlace>();
        public DbSet<TransferZone> TransferZone => Set<TransferZone>();
        public DbSet<ZoneTransferPlace> ZoneTransferPlace => Set<ZoneTransferPlace>();
        public DbSet<TransferDetail> TransferDetail => Set<TransferDetail>();
        public DbSet<TransferVehicleType> TransferVehicleType => Set<TransferVehicleType>();
        public DbSet<TransferDetailZone> TransferDetailZone => Set<TransferDetailZone>();
        public DbSet<TransferCancellation> TransferCancellation => Set<TransferCancellation>();
        public DbSet<TransferRequest> TransferRequest => Set<TransferRequest>();
        #endregion

        #region Coupon
        public DbSet<CouponDetail> CouponDetail => Set<CouponDetail>();
        public DbSet<CouponServiceRestriction> CouponServiceRestriction => Set<CouponServiceRestriction>();
        public DbSet<CouponClaimHistory> CouponClaimHistory => Set<CouponClaimHistory>();

        #endregion

        #region travel prologue
        public DbSet<BookingResponseLog> BookingResponseLog => Set<BookingResponseLog>();
        public DbSet<BookingOrder> BookingOrder => Set<BookingOrder>();
        public DbSet<BookingCancelLog> BookingCancelLog => Set<BookingCancelLog>();
        public DbSet<InternalHotels> InternalHotels => Set<InternalHotels>();
        public DbSet<TravelAffiliateHotels> TravelAffiliateHotels => Set<TravelAffiliateHotels>();
        public DbSet<TravelAffiliateHotelDetails> TravelAffiliateHotelDetails => Set<TravelAffiliateHotelDetails>();
        public DbSet<TravelAffiliateHotelRoomPrice> TravelAffiliateHotelRoomPrices => Set<TravelAffiliateHotelRoomPrice>();
        public DbSet<TravelAffiliateSyncRun> TravelAffiliateSyncRuns => Set<TravelAffiliateSyncRun>();
        public DbSet<TravelAffiliateSyncRunItem> TravelAffiliateSyncRunItems => Set<TravelAffiliateSyncRunItem>();
        #endregion

        #region Cregis 
        public DbSet<CregisPaymentRequest> CregisPaymentRequest => Set<CregisPaymentRequest>();
        public DbSet<ClientGVCTokenAddress> ClientGVCTokenAddresses => Set<ClientGVCTokenAddress>();
        public DbSet<CregisPaymentLog> CregisPaymentLog => Set<CregisPaymentLog>();
       
        #endregion
        public DbSet<Tenants> Tenants => Set<Tenants>();
        public DbSet<JobSchedules> JobSchedules => Set<JobSchedules>();
        public DbSet<ExternalHotelSurcharge> ExternalHotelSurcharge => Set<ExternalHotelSurcharge>();
        public DbSet<HotelSupplierSettings> HotelSupplierSettings => Set<HotelSupplierSettings>();
        public RepositoryContext(DbContextOptions<RepositoryContext> options, IHttpContextAccessor httpContextAccessor, ICurrentUser currentUser, IAppClientContext appClientContext) : base(options)
        {
            _httpContextAccessor = httpContextAccessor;
            _currentUser = currentUser;
            _appClientContext = appClientContext;
        }

        public RepositoryContext(string connectionString) :
                    base(GetOptions(connectionString))
        { }

        public async override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var user = _currentUser.GetUserId();
            var auditEntries = HandleAuditingBeforeSaveChanges(user);
            int result = await base.SaveChangesAsync(cancellationToken);
            await HandleAuditingAfterSaveChangesAsync(auditEntries, cancellationToken);
            return result;
        }

        /// <summary>
        /// Saves without writing AuditTrail rows. Used by bulk scheduler jobs (Travel Affiliate sync),
        /// where auditing every hotel row would double the writes and flood the audit table.
        /// Created/Modified stamps are still applied.
        /// </summary>
        public Task<int> SaveChangesWithoutAuditAsync(CancellationToken cancellationToken = default)
        {
            var userId = _currentUser.GetUserId();
            foreach (var entry in ChangeTracker.Entries<EntityBase>())
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.CreatedDate = DateTime.UtcNow;
                    entry.Entity.CreatedBy = userId;
                    entry.Entity.TenantId ??= _appClientContext.Client;
                }
                else if (entry.State == EntityState.Modified)
                {
                    entry.Property(x => x.CreatedDate).IsModified = false;
                    entry.Property(x => x.CreatedBy).IsModified = false;
                    entry.Entity.ModifiedDate = DateTime.UtcNow;
                    entry.Entity.ModifiedBy = userId;
                }
            }
            return base.SaveChangesAsync(cancellationToken);
        }

        private List<AuditTrail> HandleAuditingBeforeSaveChanges(Guid userId)
        {
            foreach (var entry in ChangeTracker.Entries<EntityBase>().ToList())
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        entry.Entity.CreatedDate = DateTime.UtcNow;
                        entry.Entity.CreatedBy = userId;
                        entry.Entity.TenantId = _appClientContext.Client;
                        break;
                    case EntityState.Modified:
                        entry.Property(x => x.CreatedDate).IsModified = false;
                        entry.Property(x => x.CreatedBy).IsModified = false;
                        entry.Entity.ModifiedDate = DateTime.UtcNow;
                        entry.Entity.ModifiedBy = userId;
                        break;
                }
            }
            ChangeTracker.DetectChanges();

            var trailEntries = new List<AuditTrail>();
            foreach (var entry in ChangeTracker.Entries<EntityBase>().Where(e => e.State is EntityState.Added or EntityState.Modified).ToList())
            {
                var trailEntry = new AuditTrail()
                {
                    TableName = entry.Entity.GetType().Name,
                    UserId = userId
                };
                trailEntries.Add(trailEntry);
                foreach (var property in entry.Properties)
                {
                    if (property.IsTemporary)
                    {
                        trailEntry.TemporaryProperties.Add(property);
                        continue;
                    }

                    string propertyName = property.Metadata.Name;
                    if (property.Metadata.IsPrimaryKey())
                    {
                        trailEntry.KeyValues = new Guid(property.CurrentValue.ToString());
                        continue;
                    }

                    switch (entry.State)
                    {
                        case EntityState.Added:
                            trailEntry.TrailType = EntityState.Added.ToString();
                            trailEntry.NewValues[propertyName] = property.CurrentValue;
                            break;

                        case EntityState.Modified:
                            if (property.IsModified)
                            {
                                trailEntry.ChangedColumns.Add(propertyName);
                                trailEntry.TrailType = EntityState.Modified.ToString();
                                trailEntry.OldValues[propertyName] = property.OriginalValue;
                                trailEntry.NewValues[propertyName] = property.CurrentValue;
                            }
                            break;
                    }
                }
            }

            foreach (var auditEntry in trailEntries.Where(e => !e.HasTemporaryProperties))
            {
                AuditTrails.Add(auditEntry.ToAuditTrail());
            }
            return trailEntries.Where(e => e.HasTemporaryProperties).ToList();
        }

        private Task HandleAuditingAfterSaveChangesAsync(List<AuditTrail> trailEntries, CancellationToken cancellationToken = new())
        {
            if (trailEntries == null || trailEntries.Count == 0)
            {
                return Task.CompletedTask;
            }

            foreach (var entry in trailEntries)
            {
                foreach (var prop in entry.TemporaryProperties)
                {
                    if (prop.Metadata.IsPrimaryKey())
                    {
                        entry.KeyValues = new Guid(prop.CurrentValue.ToString());
                    }
                    else
                    {
                        entry.NewValues[prop.Metadata.Name] = prop.CurrentValue;
                    }
                }

                AuditTrails.Add(entry.ToAuditTrail());
            }

            return SaveChangesAsync(cancellationToken);
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<UserTransaction>()
                .Ignore(ut => ut.BookingDetailId);

            foreach (var relationship in builder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            {
                relationship.DeleteBehavior = DeleteBehavior.Restrict;
            }

            foreach (var entityType in builder.Model.GetEntityTypes())
            {
                foreach (var property in entityType.GetProperties())
                {
                    var memberInfo = property.PropertyInfo ?? (MemberInfo)property.FieldInfo;
                    if (memberInfo == null) continue;
                    var defaultValue = Attribute.GetCustomAttribute(memberInfo, typeof(DefaultValueAttribute)) as DefaultValueAttribute;
                    if (defaultValue == null) continue;
                    property.SetDefaultValue(defaultValue.Value);
                }
            }
            OnModelCreatingPartial(builder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);

        protected override void ConfigureConventions(ModelConfigurationBuilder builder)
        {
            base.ConfigureConventions(builder);
            builder.Properties<DateOnly>()
                .HaveConversion<Converter.DateOnlyConverter, DateOnlyComparer>()
                .HaveColumnType("date");

            builder.Properties<TimeOnly>()
                .HaveConversion<Converter.TimeOnlyConverter, TimeOnlyComparer>();
        }

        private static DbContextOptions GetOptions(string connectionString)
        {
            return new DbContextOptionsBuilder().UseSqlServer(connectionString).Options;
        }

    }
}
