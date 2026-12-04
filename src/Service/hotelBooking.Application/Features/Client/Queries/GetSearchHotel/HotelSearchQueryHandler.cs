using hotelBooking.Application.Common.Helper;
using hotelBooking.Application.Common.AppSession;
using hotelBooking.Application.Common.Caching;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Contracts.Persistence.Forex;
using hotelBooking.Application.Features.TravelPrologue.Queries.GetHotelList;
using hotelBooking.Domain.Entities.Client.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using hotelBooking.Application.Contracts.Persistence.TravelPrologues;
using hotelBooking.Shared.ConfigurationModels;
using hotelBooking.Shared.TravelPrologueModel;
using MediatR;
using Microsoft.Extensions.Options;

namespace hotelBooking.Application.Features.Client.Queries.GetSearchHotel;

public class HotelSearchQueryHandler : IRequestHandler<HotelSearchQuery, ResponseModel<SearchHotelPaginatedDto>>
{
    private const int PageSize = 10;
    private int DataCount = 0;
    private const string AtcSupplier = "ATC";
    private const string ChariotSupplier = "CHARIOT";
    private const string TravelAffiliate = "TRAVEL AFFILIATE";
    public bool ATCExhausted = false;
    public bool ChariotExhausted = false;
    public bool TravelPrologueExhausted = false;
    public int ATCCount = 0;
    public int TotalCount = 0;
    public int ChariotCount = 0;
    public int TravelAffiliateCount = 0;
    public string? requestId = string.Empty;

    public bool ATCStarted = false;
    public bool ChariotStarted = false;
    public bool TPStarted = false;

    private readonly IRepositoryManager _repository;
    private readonly ICurrentUser _currentUser;
    private readonly IMediator _mediator;
    private readonly ICacheService _cache;
    private readonly IRequestCurrencyService _currency;
    private readonly ITravelAffiliateHotelDetailRepository _travelAffiliateHotels;
    private readonly TravelAffiliateSyncSettings _syncSettings;

    public HotelSearchQueryHandler(IRepositoryManager repository, ICurrentUser currentUser, IMediator mediator, ICacheService cache, IRequestCurrencyService currency,
        ITravelAffiliateHotelDetailRepository travelAffiliateHotels, IOptions<TravelPrologueSettings> travelPrologueSettings)
    {
        _repository = repository;
        _currentUser = currentUser;
        _mediator = mediator;
        _cache = cache;
        _currency = currency;
        _travelAffiliateHotels = travelAffiliateHotels;
        _syncSettings = travelPrologueSettings.Value.Sync ?? new TravelAffiliateSyncSettings();
    }

    public async Task<ResponseModel<SearchHotelPaginatedDto>> Handle(HotelSearchQuery request, CancellationToken cancellationToken)
    {
        #region preperation
        var dateError = SearchDateRules.Validate(request.CheckInDate, request.CheckOutDate, _syncSettings.MaxSearchDaysAhead);
        if (dateError != null)
        {
            return new ResponseModel<SearchHotelPaginatedDto>
            {
                Succeeded = false,
                Message = dateError,
                Data = new SearchHotelPaginatedDto { DataList = new List<SearchDetailDto>() }
            };
        }
        var result = new SearchHotelPaginatedDto();
        result.DataList ??= new List<SearchDetailDto>();
        requestId = request.RequestId;
        if (string.IsNullOrEmpty(requestId))
        {
            requestId = Guid.NewGuid().ToString();
        }
        var key = $"HotelSearchReq_{request.City}_{requestId}";
        var cacheRequest = await _cache.GetAsync<HotelSearchQuery?>(key, cancellationToken);
        if (cacheRequest != null)
        {
            request.ATCExhausted = cacheRequest.ATCExhausted;
            request.ChariotExhausted = cacheRequest.ChariotExhausted;
            request.TravelPrologueExhausted = cacheRequest.TravelPrologueExhausted;

            request.ATCCount = cacheRequest.ATCCount;
            request.ChariotCount = cacheRequest.ChariotCount;
            request.TravelAffiliateCount = cacheRequest.TravelAffiliateCount;

            request.ATCStarted = cacheRequest.ATCStarted;
            request.ChariotStarted = cacheRequest.ChariotStarted;
            request.TPStarted = cacheRequest.TPStarted;

        }
        ATCExhausted = request.ATCExhausted;
        ChariotExhausted = request.ChariotExhausted;
        TravelPrologueExhausted = request.TravelPrologueExhausted;

        ATCStarted = request.ATCStarted;
        ChariotStarted = request.ChariotStarted;
        TPStarted = request.TPStarted;

        ATCCount = request.ATCCount;
        ChariotCount = request.ChariotCount;
        TravelAffiliateCount = request.TravelAffiliateCount;
        #endregion

        #region Ordering and Data search main Logic
        var orderedSuppliers = await _repository.hotelSupplierSettingsRepository.GetAsync(
                orderBy: query => query.OrderBy(x => x.PrecedenceOrder), includes: null,
                trackChanges: false);
        foreach (var supp in orderedSuppliers)
        {
            if (supp.SupplierName.ToUpper() == AtcSupplier && !ATCExhausted
                && (!ChariotStarted || ChariotExhausted)
                && (!TPStarted || TravelPrologueExhausted)
                )
            {
                ATCStarted = true;
                var data = await _repository.hotelSearchService.GetData(request);
                foreach (var dt in data.DataList)
                {
                    dt.Amount = (double)(await _currency.ConvertToCurrent("MYR", (decimal)dt.Amount));
                    dt.Currency = _currency.Current.Currency;
                }
                result.DataList.AddRange(data.DataList);
                ATCCount += data.DataList.Count();
                if (data.TotalRow >= ATCCount)
                {
                    ATCExhausted = true;
                }
                DataCount += data.DataList.Count();
                TotalCount += data.TotalRow;
            }
            else if (supp.SupplierName.ToUpper() == ChariotSupplier && !ChariotExhausted
                 && (!ATCStarted || ATCExhausted)
                && (!TPStarted || TravelPrologueExhausted)
                )
            {
                ChariotStarted = true;
                var tpHotels = new List<SearchDetailDto>();

                if (!string.IsNullOrWhiteSpace(request.City))
                {
                    tpHotels = await GetTravelAffiliateHotelsAsync(request, true);
                    result.DataList.AddRange(tpHotels);
                }
            }
            else if (supp.SupplierName.ToUpper() == TravelAffiliate && !TravelPrologueExhausted
                 && (!ChariotStarted || ChariotExhausted)
                && (!ATCStarted || ATCExhausted)
                )
            {
                TPStarted = true;

                if (!string.IsNullOrWhiteSpace(request.City))
                {
                    // listed from the hotels / prices stored by the Travel Affiliate sync: no live call here.
                    // Live rooms and rates are fetched on the detail page (check availability).
                    var tpHotels = await GetStoredTravelAffiliateHotelsAsync(request);
                    result.DataList.AddRange(tpHotels);
                }
                else
                {
                    TravelPrologueExhausted = true;
                }
            }
        }
        #endregion

        #region return and caching Logic
        result.ExternalSurcharges = await _repository.externalHotelSurchaseRepository.GetAllActive();
        result.TotalRow = TotalCount;

        request.ATCExhausted = result.ATCExhausted = ATCExhausted;
        request.ChariotExhausted = result.ChariotExhausted = ChariotExhausted;
        request.TravelPrologueExhausted = result.TravelPrologueExhausted = TravelPrologueExhausted;
        request.ATCCount = result.ATCCount = ATCCount;
        request.ChariotCount = result.ChariotCount = ChariotCount;
        request.TravelAffiliateCount = result.TravelAffiliateCount = TravelAffiliateCount;
        request.RequestId = result.RequestId = requestId;

        request.ATCStarted = ATCStarted;
        request.ChariotStarted = ChariotStarted;
        request.TPStarted = TPStarted;


        await _cache.RemoveAsync(key, cancellationToken);
        await _cache.SetAsync(key, request, null, cancellationToken);
        #endregion

      


        return new ResponseModel<SearchHotelPaginatedDto>()
        {
            Data = result,
            Succeeded = true,
            Message = MessageConstants.Fetched
        };
    }

    #region Travel Affiliate hotels from the synced tables
    private async Task<List<SearchDetailDto>> GetStoredTravelAffiliateHotelsAsync(HotelSearchQuery request)
    {
        var tpCityIds = await _repository.regionRepository.GetTravelAffiliateCityIds(request.City!);
        if (tpCityIds.Count == 0)
        {
            TravelPrologueExhausted = true;
            return new List<SearchDetailDto>();
        }

        // ATC and Chariot hotels are listed by their own suppliers
        var internalHotels = await _repository.hotelSupplierSettingsRepository.GetALlSupplierInternalHotel();
        var exclude = internalHotels
            .Where(x => x.IsActive && (x.SupplierName.ToUpper() == AtcSupplier || x.SupplierName.ToUpper() == ChariotSupplier))
            .SelectMany(x => x.InternalHotels ?? new List<Domain.Entities.TravelPrologue.InternalHotels>())
            .Select(x => x.TpHotelId)
            .Where(x => !string.IsNullOrEmpty(x))
            .Distinct()
            .ToList();

        var take = Math.Max(0, PageSize - DataCount);
        var page = await _travelAffiliateHotels.SearchByCity(tpCityIds, exclude, _syncSettings.ListHotelsWithoutPrice, TravelAffiliateCount, take);

        var nights = Math.Max(1, request.CheckOutDate.DayNumber - request.CheckInDate.DayNumber);
        var rooms = Math.Max(1, request.PAX?.Count ?? request.Room);
        var hotelList = new List<SearchDetailDto>();
        foreach (var hotel in page.Hotels)
        {
            var priceAvailable = hotel.MinPrice.HasValue && hotel.MinPrice > 0;
            // stored price is per night for one room (2 adults); scale it to the searched stay as a "starting from" estimate
            var amount = priceAvailable
                ? await _currency.ConvertToCurrent(hotel.PriceCurrency ?? "SGD", hotel.MinPrice!.Value * nights * rooms)
                : 0;
            double.TryParse(hotel.StarRating, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var star);

            hotelList.Add(new SearchDetailDto
            {
                TpHotelId = hotel.TpHotelId,
                ThirdParty = true,
                IsChariot = false,
                Name = hotel.HotelName,
                CityName = hotel.CityName,
                CountryName = hotel.CountryName,
                Description = hotel.Description,
                Star = (int)Math.Round(star),
                FileURL = FirstImage(hotel.ImagesJson),
                Facilities = new List<FacilitiesSearchDto>(),
                Amount = (double)amount,
                Currency = _currency.Current.Currency,
                IsIndicativePrice = true,
                PriceAvailable = priceAvailable
            });
        }

        TravelAffiliateCount += hotelList.Count;
        DataCount += hotelList.Count;
        TotalCount += page.Total;
        TravelPrologueExhausted = TravelAffiliateCount >= page.Total;
        return hotelList;
    }

    private static string FirstImage(string? imagesJson)
    {
        if (string.IsNullOrWhiteSpace(imagesJson)) return string.Empty;
        try
        {
            var images = System.Text.Json.JsonSerializer.Deserialize<List<TravelPrologueHotelImage>>(imagesJson);
            return images?.FirstOrDefault(i => !string.IsNullOrWhiteSpace(i.URL))?.URL ?? string.Empty;
        }
        catch (System.Text.Json.JsonException)
        {
            return string.Empty;
        }
    }
    #endregion

    #region API call and transformation logic for travel affiliate hotels
    private async Task<List<SearchDetailDto>> GetTravelAffiliateHotelsAsync(HotelSearchQuery request, bool IsChariot)
    {
        var city = await _repository.regionRepository.getCityByName(request.City!);
        if (city == null || !city.TravelAffiliatesId.HasValue || city.TravelAffiliatesId <= 0)
        {
            return new List<SearchDetailDto>();
        }

        var nationality = "SG";
        if (request.Nationality != null)
        {
            var countryDetails = await _repository.regionRepository.GetCountryById(request.Nationality.Value);
            nationality = countryDetails?.Alpha2Code ?? "SG";
        }

        var hotelList = new List<SearchDetailDto>();

        for (var i = DataCount; i < PageSize; i++)
        {
            var travelPrologueData = await _mediator.Send(new GetTPHotelListQuery
            {
                CheckInDate = request.CheckInDate,
                CheckOutDate = request.CheckOutDate,
                PAX = request.PAX.Select(a => new SearchPAXModel
                {
                    Adult = a.Adult,
                    Child = a.Child,
                    RoomNumber = a.RoomNumber,
                    ChildAges = a.ChildAges
                }).ToList(),
                City = city.TravelAffiliatesId.Value,
                Nationality = nationality,
                RequestId = requestId,
                IsChariot = IsChariot,
                CityName = city.CityName
            });
            requestId = travelPrologueData?.Data?.RequestId;
            TotalCount += travelPrologueData?.Data?.Total ?? 0;
            if (IsChariot)
                ChariotExhausted = travelPrologueData?.Data?.IsExhausted ?? false;
            else
                TravelPrologueExhausted = travelPrologueData?.Data?.IsExhausted ?? false;

            if (travelPrologueData?.Succeeded != true ||
                travelPrologueData.Data?.IsSuccess != true ||
                travelPrologueData.Data.Hotels == null ||
                !travelPrologueData.Data.Hotels.Any())      
            {
                continue;
            }

            var uniqueHotels = travelPrologueData.Data.Hotels
     .GroupBy(h => new { h.TPHotelID, h.RoomId })
     .Select(g => g.First())
     .ToList();

            var hotelDtos = await Task.WhenAll(uniqueHotels.Select(async hotel => new SearchDetailDto
            {
                TpHotelId = hotel.TPHotelID,
                ThirdParty = true,
                Star = (int)hotel.StarRating,
                Name = hotel.HotelName,
                CityName = hotel.City,
                CountryName = hotel.Country,
                FileURL = hotel.Images?.FirstOrDefault()?.URL ?? string.Empty,
                Facilities = hotel.Promotions.Select(p => new FacilitiesSearchDto
                {
                    Name = p,
                    Price = null,
                    IsPaid = false
                }).ToList(),
                Amount = (double)(await _currency.ConvertToCurrent(hotel.Currency, (decimal)hotel.TotalCostInclusive)),
                Currency = _currency.Current.Currency,
                IsChariot = IsChariot
            }));

            hotelList.AddRange(hotelDtos);
            i += uniqueHotels.Count;
        }
        if (IsChariot)
            ChariotCount += hotelList.Count();
        else
            TravelAffiliateCount += hotelList.Count();
        DataCount += hotelList.Count();
        return hotelList;

    }


    private async Task<List<SearchDetailDto>> GetInternalTravelAffiliateHotelsAsync(HotelSearchQuery request, bool IsChariot)
    {
        var city = await _repository.regionRepository.getCityByName(request.City!);
        if (city == null || !city.TravelAffiliatesId.HasValue || city.TravelAffiliatesId <= 0)
        {
            return new List<SearchDetailDto>();
        }

        var nationality = "SG";
        if (request.Nationality != null)
        {
            var countryDetails = await _repository.regionRepository.GetCountryById(request.Nationality.Value);
            nationality = countryDetails?.Alpha2Code ?? "SG";
        }

        var hotelList = new List<SearchDetailDto>();

        for (var i = DataCount; i < PageSize; i++)
        {
            var travelPrologueData = await _mediator.Send(new GetTPHotelListQuery
            {
                CheckInDate = request.CheckInDate,
                CheckOutDate = request.CheckOutDate,
                PAX = request.PAX.Select(a => new SearchPAXModel
                {
                    Adult = a.Adult,
                    Child = a.Child,
                    RoomNumber = a.RoomNumber,
                    ChildAges = a.ChildAges
                }).ToList(),
                City = city.TravelAffiliatesId.Value,
                Nationality = nationality,
                RequestId = requestId,
                IsChariot = IsChariot
            });
            requestId = travelPrologueData?.Data?.RequestId;
            TotalCount += travelPrologueData?.Data?.Total ?? 0;
            if (IsChariot)
                ChariotExhausted = travelPrologueData?.Data?.IsExhausted ?? false;
            else
                TravelPrologueExhausted = travelPrologueData?.Data?.IsExhausted ?? false;

            if (travelPrologueData?.Succeeded != true ||
                travelPrologueData.Data?.IsSuccess != true ||
                travelPrologueData.Data.Hotels == null ||
                !travelPrologueData.Data.Hotels.Any())
            {
                continue;
            }

            var uniqueHotels = travelPrologueData.Data.Hotels
     .GroupBy(h => new { h.TPHotelID, h.RoomId })
     .Select(g => g.First())
     .ToList();

            var hotelDtos = await Task.WhenAll(uniqueHotels.Select(async hotel => new SearchDetailDto
            {
                TpHotelId = hotel.TPHotelID,
                ThirdParty = true,
                Star = (int)hotel.StarRating,
                Name = hotel.HotelName,
                CityName = hotel.City,
                CountryName = hotel.Country,
                FileURL = hotel.Images?.FirstOrDefault()?.URL ?? string.Empty,
                Facilities = hotel.Promotions.Select(p => new FacilitiesSearchDto
                {
                    Name = p,
                    Price = null,
                    IsPaid = false
                }).ToList(),
                Amount = (double)(await _currency.ConvertToCurrent(hotel.Currency, (decimal)hotel.TotalCostInclusive)),
                Currency = _currency.Current.Currency,
                IsChariot = IsChariot
            }));

            hotelList.AddRange(hotelDtos);
            i += uniqueHotels.Count;
        }
        if (IsChariot)
            ChariotCount += hotelList.Count();
        else
            TravelAffiliateCount += hotelList.Count();
        DataCount += hotelList.Count();
        return hotelList;

    }


    #endregion
}
