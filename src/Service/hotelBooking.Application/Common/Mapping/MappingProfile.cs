#region Usings
using AutoMapper;
using hotelBooking.Application.Features.Blog.Command.CreateBlog;
using hotelBooking.Application.Features.Client.Command.CreateBooking;
using hotelBooking.Application.Features.Client.Command.CreateSearchHistory;
using hotelBooking.Application.Features.Client.Command.CreateTransferBooking;
using hotelBooking.Application.Features.Coupon.Command.CreateCouponDetail;
using hotelBooking.Application.Features.Coupon.Command.UpdateCouponDetail;
using hotelBooking.Application.Features.Destination.Command.AddUpdatePopularDestination;
using hotelBooking.Application.Features.DynamicPages.Command.UpdateDynamicPage;
using hotelBooking.Application.Features.Enquiries.Command.CreateEnquiry;
using hotelBooking.Application.Features.ExternalHotelSurcharges.Command.CreateSurcharge;
using hotelBooking.Application.Features.ExternalHotelSurcharges.Command.UpdateSurcharge;
using hotelBooking.Application.Features.ExternalHotelSurcharges.Query.GetPaginated.DTO;
using hotelBooking.Application.Features.Forex.Command.CreateCurrencyRate;
using hotelBooking.Application.Features.Forex.Command.UpdateCurrencyRate;
using hotelBooking.Application.Features.GlobalConfiguration.Command.CreateHotelPaymentConfig;
using hotelBooking.Application.Features.GlobalConfiguration.Command.UpdateHotelCommission;
using hotelBooking.Application.Features.GlobalConfiguration.Command.UpdateHotelPaymentConfig;
using hotelBooking.Application.Features.GuideAndTips.Command.CreateTour;
using hotelBooking.Application.Features.GuideAndTips.Command.EditTour;
using hotelBooking.Application.Features.Hotel.Command.CreateCountryGroup;
using hotelBooking.Application.Features.Hotel.Command.CreateHotelAddress;
using hotelBooking.Application.Features.Hotel.Command.CreateHotelAmenities;
using hotelBooking.Application.Features.Hotel.Command.CreateHotelConfiguration;
using hotelBooking.Application.Features.Hotel.Command.CreateHotelContactPerson;
using hotelBooking.Application.Features.Hotel.Command.CreateHotelDetail;
using hotelBooking.Application.Features.Hotel.Command.CreateHotelFacilities;
using hotelBooking.Application.Features.Hotel.Command.CreatePopularLandmark;
using hotelBooking.Application.Features.Hotel.Command.CreateSelfBooking;
using hotelBooking.Application.Features.Hotel.Command.FrontDeskReservation;
using hotelBooking.Application.Features.Hotel.Command.HotelTransationHandler;
using hotelBooking.Application.Features.Hotel.Command.UpdateCountryGroup;
using hotelBooking.Application.Features.Hotel.Command.UpdateHotelAddress;
using hotelBooking.Application.Features.Hotel.Command.UpdateHotelAmenities;
using hotelBooking.Application.Features.Hotel.Command.UpdateHotelConfiguration;
using hotelBooking.Application.Features.Hotel.Command.UpdateHotelContactPerson;
using hotelBooking.Application.Features.Hotel.Command.UpdateHotelDetail;
using hotelBooking.Application.Features.Hotel.Command.UpdateHotelFacilities;
using hotelBooking.Application.Features.Hotel.Command.UpdatePopularLandmark;
using hotelBooking.Application.Features.HotelRates.Command.CreateChargeables;
using hotelBooking.Application.Features.HotelRates.Command.CreateHotelCancellation;
using hotelBooking.Application.Features.HotelRates.Command.CreateHotelRestriction;
using hotelBooking.Application.Features.HotelRates.Command.CreateRate.Model;
using hotelBooking.Application.Features.HotelRates.Command.CreateRatePlan;
using hotelBooking.Application.Features.HotelRates.Command.CreateSurCharge;
using hotelBooking.Application.Features.HotelRates.Command.OverrideCancellation;
using hotelBooking.Application.Features.HotelRates.Command.UpdateCancellationList;
using hotelBooking.Application.Features.HotelRates.Command.UpdateChargeables;
using hotelBooking.Application.Features.HotelRates.Command.UpdateExtraBed.Model;
using hotelBooking.Application.Features.HotelRates.Command.UpdateHotelCancellation;
using hotelBooking.Application.Features.HotelRates.Command.UpdateHotelRestriction;
using hotelBooking.Application.Features.HotelRates.Command.UpdateRate;
using hotelBooking.Application.Features.HotelRates.Command.UpdateRate.Model;
using hotelBooking.Application.Features.HotelRates.Command.UpdateRatePlan;
using hotelBooking.Application.Features.HotelRates.Command.UpdateRatePlan.Model;
using hotelBooking.Application.Features.HotelRates.Command.UpdateRestrictionList;
using hotelBooking.Application.Features.HotelRates.Command.UpdateSingleAllotment;
using hotelBooking.Application.Features.HotelRates.Command.UpdateSurCharge;
using hotelBooking.Application.Features.HotelRates.Command.UpdateSurchargeList;
using hotelBooking.Application.Features.HotelRoom.Command.CreateHotelBeddingType;
using hotelBooking.Application.Features.HotelRoom.Command.CreateHotelRoomAmenities.Dto;
using hotelBooking.Application.Features.HotelRoom.Command.CreateHotelRoomAttribute.Dto;
using hotelBooking.Application.Features.HotelRoom.Command.CreateHotelRoomFacilities.Dto;
using hotelBooking.Application.Features.HotelRoom.Command.CreateHotelRoomType;
using hotelBooking.Application.Features.HotelRoom.Command.CreateInventory;
using hotelBooking.Application.Features.HotelRoom.Command.UpdateHotelBeddingType;
using hotelBooking.Application.Features.HotelRoom.Command.UpdateHotelRoomAmenities.Dto;
using hotelBooking.Application.Features.HotelRoom.Command.UpdateHotelRoomFacilities.Dto;
using hotelBooking.Application.Features.HotelRoom.Command.UpdateHotelRoomType;
using hotelBooking.Application.Features.HotelRoom.Command.UpdateInventory;
using hotelBooking.Application.Features.HotelRoom.Command.UpdateInventoryDetail;
using hotelBooking.Application.Features.Master.Command.CreateBeddingType;
using hotelBooking.Application.Features.Master.Command.CreateBoardBasis;
using hotelBooking.Application.Features.Master.Command.CreateCancellationPolicy;
using hotelBooking.Application.Features.Master.Command.CreateClientType;
using hotelBooking.Application.Features.Master.Command.CreateContactType;
using hotelBooking.Application.Features.Master.Command.CreateEBank;
using hotelBooking.Application.Features.Master.Command.CreateHotelChain;
using hotelBooking.Application.Features.Master.Command.CreateHotelSubChain;
using hotelBooking.Application.Features.Master.Command.CreateMasterAmenities;
using hotelBooking.Application.Features.Master.Command.CreateMasterFacilities;
using hotelBooking.Application.Features.Master.Command.CreateMasterRoomType;
using hotelBooking.Application.Features.Master.Command.CreateMealType;
using hotelBooking.Application.Features.Master.Command.CreatePhotoCategory;
using hotelBooking.Application.Features.Master.Command.CreateProperty;
using hotelBooking.Application.Features.Master.Command.CreateRestrictionType;
using hotelBooking.Application.Features.Master.Command.CreateRoomAmenities;
using hotelBooking.Application.Features.Master.Command.CreateRoomAttribute;
using hotelBooking.Application.Features.Master.Command.CreateRoomFacilities;
using hotelBooking.Application.Features.Master.Command.CreateRoomPhoto;
using hotelBooking.Application.Features.Master.Command.CreateSurchargeType;
using hotelBooking.Application.Features.Master.Command.UpdateBeddingType;
using hotelBooking.Application.Features.Master.Command.UpdateBoardBasis;
using hotelBooking.Application.Features.Master.Command.UpdateCancellationPolicy;
using hotelBooking.Application.Features.Master.Command.UpdateClientType;
using hotelBooking.Application.Features.Master.Command.UpdateContactType;
using hotelBooking.Application.Features.Master.Command.UpdateEBank;
using hotelBooking.Application.Features.Master.Command.UpdateHotelChain;
using hotelBooking.Application.Features.Master.Command.UpdateHotelSubChain;
using hotelBooking.Application.Features.Master.Command.UpdateMasterAmenities;
using hotelBooking.Application.Features.Master.Command.UpdateMasterFacilities;
using hotelBooking.Application.Features.Master.Command.UpdateMasterRoomType;
using hotelBooking.Application.Features.Master.Command.UpdateMealType;
using hotelBooking.Application.Features.Master.Command.UpdatePhotoCategory;
using hotelBooking.Application.Features.Master.Command.UpdateProperty;
using hotelBooking.Application.Features.Master.Command.UpdateRestrictionType;
using hotelBooking.Application.Features.Master.Command.UpdateRoomAmenities;
using hotelBooking.Application.Features.Master.Command.UpdateRoomAttribute;
using hotelBooking.Application.Features.Master.Command.UpdateRoomFacilities;
using hotelBooking.Application.Features.Master.Command.UpdateRoomPhoto;
using hotelBooking.Application.Features.Master.Command.UpdateSurChargeType;
using hotelBooking.Application.Features.Package.Command.BookStaticPackage;
using hotelBooking.Application.Features.Package.Command.CreatePackageCancelation;
using hotelBooking.Application.Features.Package.Command.CreateStaticPackage;
using hotelBooking.Application.Features.Package.Command.CreateUpdateItinerary;
using hotelBooking.Application.Features.Package.Command.UpdatePackageCancelation;
using hotelBooking.Application.Features.Package.Command.UpdateStaticPackage;
using hotelBooking.Application.Features.Package.Queries.PackageCancellationDetail;
using hotelBooking.Application.Features.PackageMaster.Command.CreateActivity;
using hotelBooking.Application.Features.PackageMaster.Command.CreateCategory;
using hotelBooking.Application.Features.PackageMaster.Command.CreateSubCategory;
using hotelBooking.Application.Features.PackageMaster.Command.CreateVehicleType;
using hotelBooking.Application.Features.PackageMaster.Command.UpdateActivity;
using hotelBooking.Application.Features.PackageMaster.Command.UpdateCategory;
using hotelBooking.Application.Features.PackageMaster.Command.UpdateSubCategory;
using hotelBooking.Application.Features.PackageMaster.Command.UpdateVehicleType;
using hotelBooking.Application.Features.Payment.Command.CreateTransactionLog;
using hotelBooking.Application.Features.Transfer.Command.CreateTransferCancellation;
using hotelBooking.Application.Features.Transfer.Command.CreateTransferDetail;
using hotelBooking.Application.Features.Transfer.Command.CreateTransferPlace;
using hotelBooking.Application.Features.Transfer.Command.CreateTransferPrice;
using hotelBooking.Application.Features.Transfer.Command.CreateTransferZone;
using hotelBooking.Application.Features.Transfer.Command.UpdateTransferCancellation;
using hotelBooking.Application.Features.Transfer.Command.UpdateTransferDetail;
using hotelBooking.Application.Features.Transfer.Command.UpdateTransferPlace;
using hotelBooking.Application.Features.Transfer.Command.UpdateTransferPrice;
using hotelBooking.Application.Features.Transfer.Command.UpdateTransferZone;
using hotelBooking.Application.Features.Users.Commands.CreateUserDetails;
using hotelBooking.Application.Features.Users.Commands.UpdateUserDetails;
using hotelBooking.Application.Features.Users.Commands.UserTransationHandler;
using hotelBooking.Application.Models.Users;
using hotelBooking.Domain.Entities;
using hotelBooking.Domain.Entities.Blog.DatabaseModel;
using hotelBooking.Domain.Entities.Booking.DatabaseModel;
using hotelBooking.Domain.Entities.Booking.DataTransferObjects;
using hotelBooking.Domain.Entities.Client.DatabaseModel;
using hotelBooking.Domain.Entities.Client.DataTransferObjects;
using hotelBooking.Domain.Entities.Coupon.DatabaseModel;
using hotelBooking.Domain.Entities.Coupon.DataTransferObjects;
using hotelBooking.Domain.Entities.Destination.DatabaseModel;
using hotelBooking.Domain.Entities.Destination.DataTransferObjects;
using hotelBooking.Domain.Entities.DynamicPages.DatabaseModel;
using hotelBooking.Domain.Entities.Enquiries.DatabaseModel;
using hotelBooking.Domain.Entities.ExternalHotelSurcharges.DatabaseModel;
using hotelBooking.Domain.Entities.Forex;
using hotelBooking.Domain.Entities.Forex.DataTransferObjects;
using hotelBooking.Domain.Entities.GlobalSettings.DatabaseModel;
using hotelBooking.Domain.Entities.GuideAndTips.DatabaseModel;
using hotelBooking.Domain.Entities.Hotel.DatbaseModel;
using hotelBooking.Domain.Entities.HotelRoom.DatabaseModel;
using hotelBooking.Domain.Entities.HotelRoom.DataTransferObjects;
using hotelBooking.Domain.Entities.Master.DatabaseModel;
using hotelBooking.Domain.Entities.Package.DatabaseModel;
using hotelBooking.Domain.Entities.Package.DataTransferObjects;
using hotelBooking.Domain.Entities.PackageMaster.DatabaseModel;
using hotelBooking.Domain.Entities.PackageMaster.DataTransferObjects;
using hotelBooking.Domain.Entities.Payment.DatabaseModel;
using hotelBooking.Domain.Entities.Roles.DataTransferObjects;
using hotelBooking.Domain.Entities.RoomRates.DatabaseModel;
using hotelBooking.Domain.Entities.RoomRates.DataTransferObjects;
using hotelBooking.Domain.Entities.Settings.DatabaseModel;
using hotelBooking.Domain.Entities.Transfer.DatabaseModel;
using hotelBooking.Domain.Entities.Transfer.DataTransferObjects;
using hotelBooking.Domain.Entities.TravelPrologue;
using hotelBooking.Domain.Entities.UserDetails.DatabaseModel;
using hotelBooking.Domain.Entities.UserDetails.DataTransferObjects;
using hotelBooking.Shared.settings;
using ServiceRestriction.Domain.Entities.Coupon.DatabaseModel;
#endregion

namespace hotelBooking.Application.Common.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            UserConfiguration();

            GlobalConfiguration();

            DynamicPageConfiguration();

            RoleConfiguration();

            HotelConfiguration();

            HotelRoomConfiguration();

            HotelRatesConfiguration();

            MasterConfiguration();

            PackageMasterConfiguration();

            PackageConfiguration();

            BookingConfiguration();

            GuideAndTipsConfiguration();

            EnquiriesConfiguration();

            PaymentConfiguration();

            BlogConfiguration();

            DestinationConfiguration();

            TransferConfiguration();

            CouponConfiguration();

            ForexConfiguration();
        }

        void RoleConfiguration()
        {
            CreateMap<ApplicationRole, RoleListDto>().ReverseMap();
        }

        void GlobalConfiguration()
        {
            CreateMap<UpdateHotelCommissionCommand, HotelCommission>().ReverseMap();
        }

        void DynamicPageConfiguration()
        {
            CreateMap<UpdateDynamicPageCommand, DynamicPage>().ReverseMap();
        }

        void PaymentConfiguration()
        {
            CreateMap<CreateTransactionLogCommand, TransactionLog>().ReverseMap();
            CreateMap<HotelPaymentConfig, CreateHotelPaymentConfigCommand>().ReverseMap();
            CreateMap<HotelPaymentConfig, UpdateHotelPaymentConfigCommand>().ReverseMap();
        }

        void UserConfiguration()
        {
            CreateMap<UserDetail, CreateUserDetailsCommand>().ReverseMap();
            CreateMap<UserRegisterModel, CreateUserDetailsCommand>().ReverseMap();
            CreateMap<UserDetailsDtos, UserDetail>().ReverseMap();
            CreateMap<UserUpdateModel, UpdateUserDetailsCommand>().ReverseMap();
            CreateMap<UpdateUserDetailsCommand, UserDetail>().ReverseMap();
            CreateMap<CreateUserDetailsCommand, UserCreateModel>().ReverseMap();
            CreateMap<UserTransationCommand, UserTransaction>().ReverseMap();
        }

        void MasterConfiguration()
        {
            CreateMap<Amenities, CreateMasterAmenitiesCommand>().ReverseMap();
            CreateMap<Amenities, UpdateMasterAmenitiesCommand>().ReverseMap();
            CreateMap<RoomAmenities, CreateRoomAmenitiesCommand>().ReverseMap();
            CreateMap<RoomAmenities, UpdateRoomAmenitiesCommand>().ReverseMap();
            CreateMap<RoomType, CreateMasterRoomTypeCommand>().ReverseMap();
            CreateMap<RoomType, UpdateMasterRoomTypeCommand>().ReverseMap();
            CreateMap<PhotoCategory, CreatePhotoCategoryCommand>().ReverseMap();
            CreateMap<PhotoCategory, UpdatePhotoCategoryCommand>().ReverseMap();
            CreateMap<Facilities, CreateMasterFacilitiesCommand>().ReverseMap();
            CreateMap<Facilities, UpdateMasterFacilitiesCommand>().ReverseMap();
            CreateMap<BoardBasis, CreateBoardBasisCommand>().ReverseMap();
            CreateMap<BoardBasis, UpdateBoardBasisCommand>().ReverseMap();
            CreateMap<ClientType, CreateClientTypeCommand>().ReverseMap();
            CreateMap<ClientType, UpdateClientTypeCommand>().ReverseMap();
            CreateMap<BeddingType, CreateBeddingTypeCommand>().ReverseMap();
            CreateMap<BeddingType, UpdateBeddingTypeCommand>().ReverseMap();
            CreateMap<Property, CreatePropertyCommand>().ReverseMap();
            CreateMap<Property, UpdatePropertyCommand>().ReverseMap();
            CreateMap<RoomFacilities, CreateRoomFacilitiesCommand>().ReverseMap();
            CreateMap<RoomFacilities, UpdateRoomFacilitiesCommand>().ReverseMap();
            CreateMap<RoomAttribute, CreateRoomAttributeCommand>().ReverseMap();
            CreateMap<RoomAttribute, UpdateRoomAttributeCommand>().ReverseMap();
            CreateMap<BeddingRoomTypeMatrix, InventoryDto>().ReverseMap();
            CreateMap<RoomPhoto, CreateRoomPhotoCommand>().ReverseMap();
            CreateMap<RoomPhoto, UpdateRoomPhotoCommand>().ReverseMap();
            CreateMap<ContactType, CreateContactTypeCommand>().ReverseMap();
            CreateMap<ContactType, UpdateContactTypeCommand>().ReverseMap();
            CreateMap<CancellationPolicy, CreateCancellationPolicyCommand>().ReverseMap();
            CreateMap<CancellationPolicy, UpdateCancellationPolicyCommand>().ReverseMap();
            CreateMap<MealType, CreateMealTypeCommand>().ReverseMap();
            CreateMap<MealType, UpdateMealTypeCommand>().ReverseMap();
            CreateMap<SurChargeType, CreateSurChargeTypeCommand>().ReverseMap();
            CreateMap<SurChargeType, UpdateSurChargeTypeCommand>().ReverseMap();
            CreateMap<RestrictionType, CreateRestrictionTypeComman>().ReverseMap();
            CreateMap<RestrictionType, UpdateRestrictionTypeComman>().ReverseMap();

            CreateMap<CreateHotelChainCommand, HotelChain>().ReverseMap();
            CreateMap<UpdateHotelChainCommand, HotelChain>().ReverseMap();

            CreateMap<CreateHotelSubChainCommand, HotelSubChain>().ReverseMap();
            CreateMap<UpdateHotelSubChainCommand, HotelSubChain>().ReverseMap();

            CreateMap<EBankCode, CreateEBankCommand>().ReverseMap();
            CreateMap<EBankCode, UpdateEBankCommand>().ReverseMap();


            CreateMap<HotelSupplierSettings, HotelSupplierSettingDto>().ReverseMap();
            CreateMap<InternalHotels, InternalHotelDto>().ReverseMap();
            CreateMap<JobSchedules, JobSchedulesDto>().ReverseMap();
        }

        void HotelConfiguration()
        {
            CreateMap<HotelDetails, CreateHotelDetailCommand>().ReverseMap();
            CreateMap<HotelDetails, UpdateHotelDetailCommand>().ReverseMap();
            CreateMap<HotelAmenities, CreateHotelAmenitiesCommand>().ReverseMap();
            CreateMap<HotelAmenities, UpdateHotelAmenitiesModel>().ReverseMap();
            CreateMap<HotelContactPerson, CreateHotelContactPersonCommand>().ReverseMap();
            CreateMap<HotelContactPerson, UpdateHotelContactPersonCommand>().ReverseMap();
            CreateMap<HotelAddress, CreateHotelAddressCommand>().ReverseMap();
            CreateMap<CreateHotelAddressCommand, UpdateHotelAddressCommand>().ReverseMap();
            CreateMap<HotelAddress, UpdateHotelAddressCommand>().ReverseMap();
            CreateMap<HotelFacilities, HotelFacilitiesCreateModal>().ReverseMap();
            CreateMap<HotelFacilities, UpdateHotelFacilitiesModel>().ReverseMap();
            CreateMap<HotelConfiguration, CreateHotelConfigurationCommand>().ReverseMap();
            CreateMap<HotelConfiguration, UpdateHotelConfigurationCommand>().ReverseMap();
            CreateMap<HotelStories, StoresCreateModel>().ReverseMap();
            CreateMap<HotelStories, StoresUpdateModel>().ReverseMap();
            CreateMap<ChildConfig, ChildCreateModel>().ReverseMap();
            CreateMap<ChildConfig, ChildUpdateModel>().ReverseMap();
            CreateMap<HotelBeddingType, HotelBeddingTypeCreateModel>().ReverseMap();
            CreateMap<HotelBeddingType, HotelBeddingTypeUpdateModel>().ReverseMap();
            CreateMap<HotelBeddingType, Domain.Entities.Hotel.DataTransferObjects.HotelBeddingTypeDto>().ReverseMap();
            CreateMap<GroupName, CreateCountryGroupCommand>().ReverseMap();
            CreateMap<CountryWiseGroup, CountryGroupDto>().ReverseMap();
            CreateMap<CountryWiseGroup, UpdateCountryGroupList>().ReverseMap();
            CreateMap<GroupName, UpdateCountryGroupCommand>().ReverseMap();
            CreateMap<PopularLandmark, CreatePopularLandmarkCommand>().ReverseMap();
            CreateMap<PopularLandmark, UpdatePopularLandmarkCommand>().ReverseMap();
            CreateMap<HotelTransactionCommand, HotelTranscation>().ReverseMap();
        }

        void HotelRoomConfiguration()
        {
            CreateMap<HotelRoomAmenities, HotelRoomAmenitiesCreateModal>().ReverseMap();
            CreateMap<HotelRoomAmenities, HotelRoomAmenitiesUpdateModal>().ReverseMap();
            CreateMap<HotelRoomType, RoomTypeUpdateDto>().ReverseMap();
            CreateMap<HotelRoomFacilities, HotelRoomFacilitiesCreateModal>().ReverseMap();
            CreateMap<HotelRoomFacilities, HotelRoomFacilitiesUpdateModal>().ReverseMap();
            CreateMap<InventoryCreateModel, BeddingRoomTypeMatrix>().ReverseMap();
            CreateMap<InventoryBasicUpdateModel, BeddingRoomTypeMatrix>().ReverseMap();
            CreateMap<BeddingRoomTypeMatrix, UpdateInventoryDetailCommand>().ReverseMap();
            CreateMap<InventoryConfiguration, InventoryConfigurationDto>().ReverseMap();
            CreateMap<InclusionsDto, Inclusions>().ReverseMap();
            CreateMap<HotelRoomType, UpdateHotelRoomTypeCommand>().ReverseMap();
            CreateMap<HotelRoomType, CreateHotelRoomTypeCommand>().ReverseMap();
            CreateMap<BeddingRoomTypeAttribute, HotelRoomAttributeCreateModal>().ReverseMap();
            CreateMap<HotelRoomNumber, HotelRoomNumberDto>().ReverseMap();
        }

        void HotelRatesConfiguration()
        {
            CreateMap<RatePlan, CreateRatePlanCommand>().ReverseMap();
            CreateMap<RatePlan, UpdateRatePlanCommand>().ReverseMap();
            CreateMap<Rate, UpdateRateCommand>().ReverseMap();
            CreateMap<Rate, RateCreateModel>().ReverseMap();
            CreateMap<Rate, RateUpdateModel>().ReverseMap();
            CreateMap<Chargeables, CreateChargeablesCommand>().ReverseMap();
            CreateMap<Chargeables, UpdateChargeablesCommand>().ReverseMap();
            CreateMap<Allotment, UpdateSingleAllotmentCommand>().ReverseMap();
            CreateMap<HotelCancellation, CreateHotelCancellationCommand>().ReverseMap();
            CreateMap<HotelCancellation, UpdateHotelCancellationCommand>().ReverseMap();
            CreateMap<HotelCancellation, OverrideCancellationCommand>().ReverseMap();

            CreateMap<RateMealPlanModel, MealPlan>().ReverseMap().ForMember(x => x.BeddingRoomTypeMatrixIds, opt => opt.Ignore());
            CreateMap<ChildMealPlan, RateChildMealPlan>().ReverseMap();

            CreateMap<RateEBConfigModel, ExtraBedConfig>().ReverseMap().ForMember(x => x.BeddingRoomTypeMatrixIds, opt => opt.Ignore());
            CreateMap<RateChildEBConfigModel, ChildExtraBedConfig>().ReverseMap();
            CreateMap<UpdateCancellationListCommand, HotelCancellation>().ReverseMap();
            CreateMap<CreateSurChargeCommand, SurCharge>().ReverseMap();
            CreateMap<UpdateSurChargeCommand, SurCharge>().ReverseMap();
            CreateMap<UpdateSurchargeListCommand, SurCharge>().ReverseMap();
            CreateMap<MarketRestriction, MarketRestrictionDto>().ReverseMap();

            CreateMap<CreateHotelRestrictionCommand, HotelRestriction>().ReverseMap();
            CreateMap<UpdateHotelRestrictionCommand, HotelRestriction>().ReverseMap();
            CreateMap<UpdateRestrictionListCommand, HotelRestriction>().ReverseMap();

            CreateMap<CreateExtSurchargeCommand, ExternalHotelSurcharge>().ReverseMap();
            CreateMap<ExternalSurchargeDto, ExternalHotelSurcharge>().ReverseMap();
            CreateMap<UpdateSurchargeCommand, ExternalHotelSurcharge>().ReverseMap();
        }

        void BookingConfiguration()
        {
            CreateMap<CreateSelfBookingCommand, BookingDetail>().ReverseMap();
            CreateMap<CreateBookingCommand, BookingDetail>().ReverseMap();
            CreateMap<CreateTransferBookingCommand, BookingDetail>().ReverseMap();
            CreateMap<FrontDeskReservationCommand, BookingDetail>().ReverseMap();

            CreateMap<ContactPerson, ContactPersonDetailDto>().ReverseMap();
            CreateMap<SelfBookingContactPersonDetailDto, ContactPerson>().ReverseMap();

            CreateMap<SelectedHotelRoomDto, BookedRooms>().ReverseMap();
            CreateMap<CreateSearchHistoryCommand, SearchHistory>().ReverseMap();

            //CreateMap<ReservationRoomListDto, ExendedBookingDetailDto>().ReverseMap();
            CreateMap<ReservationRoomListDetailDto, HotelRoomWithDetailDto>().ReverseMap();

        }

        void GuideAndTipsConfiguration()
        {
            CreateMap<CreateTourCommand, TourGuide>().ReverseMap();
            CreateMap<EditTourCommand, TourGuide>().ReverseMap();
        }

        void EnquiriesConfiguration()
        {
            CreateMap<CreateEnquiryCommand, TourEnquiries>().ReverseMap();
        }

        void BlogConfiguration()
        {
            CreateMap<BlogDetail, CreateBlogCommand>().ReverseMap();
        }

        void DestinationConfiguration()
        {
            CreateMap<PopularDestiation, AddUpdatePopularDestinationCommand>().ReverseMap().ForMember(x => x.State, opt => opt.Ignore()).ForMember(x => x.Country, opt => opt.Ignore());
            CreateMap<LocalWeatherDto, LocalWeather>().ReverseMap();
            CreateMap<BestVisitTimeDto, BestVisitTime>().ReverseMap();
            CreateMap<PopularDestiation, PopularDestinationDto>().ReverseMap();
        }

        void PackageMasterConfiguration()
        {
            CreateMap<CreateActivityCommand, MasterActivity>().ReverseMap();
            CreateMap<UpdateActivityCommand, MasterActivity>().ReverseMap();

            CreateMap<CreateCategoryCommand, ProductCategory>().ReverseMap();
            CreateMap<UpdateCategoryCommand, ProductCategory>().ReverseMap();

            CreateMap<CreateSubCategoryCommand, ProductSubCategory>().ReverseMap();
            CreateMap<UpdateSubCategoryCommand, ProductSubCategory>().ReverseMap();

            CreateMap<CreateVehicleTypeCommand, VehicleType>().ForMember(x => x.ProductCategory, opt => opt.Ignore());
            CreateMap<PaxRange, PaxRangeDto>().ReverseMap();
            CreateMap<UpdateVehicleTypeCommand, VehicleType>()
                .ForMember(x => x.PaxRange, opt => opt.Ignore())
                .ForMember(x => x.ProductCategory, opt => opt.Ignore());
        }

        void PackageConfiguration()
        {
            CreateMap<PackageCancelationDto, PackageCancellation>().ReverseMap();
            CreateMap<CreatePackageCancelationCommand, PackageCancellation>().ReverseMap();
            CreateMap<UpdatePackageCancellationCommand, PackageCancellation>().ReverseMap();

            CreateMap<CreateStaticPackageCommand, StaticDetail>().ReverseMap();
            CreateMap<UpdateStaticPackageCommand, StaticDetail>().ForMember(x => x.Destination, opt => opt.Ignore());
            CreateMap<DestinationCreateUpdateModel, PackageDestination>().ReverseMap();

            CreateMap<DayToDayItinerary, DayToDayItineraryCreateUpdateModel>().ReverseMap();
            CreateMap<PackageItinerary, CreateUpdateItinerary>().ReverseMap();

            CreateMap<CreateUpdateStaticPriceModel, StaticPackagePrice>().ReverseMap();

            CreateMap<BookingDetail, BookStaticPackageCommand>().ReverseMap();
            CreateMap<RequestRoomPrice, RequestRoomPriceModel>().ReverseMap();
            CreateMap<PackageContactPerson, ContactPersonDetailDto>().ReverseMap();
        }

        void TransferConfiguration()
        {
            CreateMap<CreateTransferPlaceCommand, TransferPlace>().ReverseMap();
            CreateMap<UpdateTransferPlaceCommand, TransferPlace>().ReverseMap();

            CreateMap<CreateTransferZoneCommand, TransferZone>().ForMember(x => x.PlaceList, opt => opt.Ignore());
            CreateMap<UpdateTransferZoneCommand, TransferZone>().ForMember(x => x.PlaceList, opt => opt.Ignore());

            CreateMap<CreateTransferDetailCommand, TransferDetail>();
            CreateMap<UpdateTransferDetailCommand, TransferDetail>();
            CreateMap<TransferDetailCreateModel, TransferDetail>()
                .ForMember(x => x.VehicleType, opt => opt.Ignore())
                .ForMember(x => x.TransferDetailZone, opt => opt.Ignore()); //need to add other members over here

            CreateMap<TransferDetail, TransferDetailDto>()
                .ForMember(x => x.ZoneFromIds, opt => opt.Ignore())
                .ForMember(x => x.ZoneToIds, opt => opt.Ignore())
                .ForMember(x => x.VehicleTypeIds, opt => opt.Ignore());

            CreateMap<CreateTransferCancellationCommand, TransferCancellation>().ReverseMap();
            CreateMap<UpdateTransferCancellationCommand, TransferCancellation>().ReverseMap();
            CreateMap<TransferCancellationDto, TransferCancellation>().ReverseMap();

            CreateMap<CreateTransferPriceCommand, TransferDetailPrice>().ReverseMap();
            CreateMap<TransferPricePerService, TransferPricePerServiceModel>().ReverseMap();
            CreateMap<TransferSICPrice, TransferSICPriceModel>().ReverseMap();
            CreateMap<TransferPriceRange, TransferPriceRangeModel>().ReverseMap();
            CreateMap<TransferDetailPrice, TransferPriceDetailDto>().ReverseMap();
            CreateMap<TransferDetailPriceUpdateModel, TransferDetailPrice>().ReverseMap();

            CreateMap<UpdateTransferPriceCommand, TransferDetailPrice>().ForMember(x => x.TransferPricePerService, opt => opt.Ignore())
                .ForMember(x => x.TransferSICPrice, opt => opt.Ignore()).ForMember(x => x.TransferPriceRange, opt => opt.Ignore());
        }

        void CouponConfiguration()
        {
            CreateMap<CreateCouponCommand, CouponDetail>()
                .ForMember(x => x.CouponServiceRestriction, opt => opt.Ignore());

            CreateMap<UpdateCouponCommand, CouponDetail>()
                .ForMember(x => x.CouponServiceRestriction, opt => opt.Ignore());

            CreateMap<CouponDetailWithService, CouponDetail>().ReverseMap();
            CreateMap<CouponServiceRestrictionDto, CouponServiceRestriction>().ReverseMap();
        }

        void ForexConfiguration()
        {
            CreateMap<CreateCurrencyRateCommand, CurrencyRate>().ReverseMap();
            CreateMap<UpdateCurrencyRateCommand, CurrencyRate>().ReverseMap();
            CreateMap<CurrencyRate, CurrencyRateDto>()
                .ForMember(x => x.CountryName, opt => opt.MapFrom(x => x.Country != null ? x.Country.CountryName : null))
                .ReverseMap();
        }
    }
}
