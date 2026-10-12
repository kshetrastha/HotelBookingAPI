using hotelBooking.Application.Common.Caching;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Infrastructure.TravelPrologue;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Contracts.Persistence.TravelPrologues;
using hotelBooking.Domain.Entities.TravelPrologue;
using hotelBooking.Shared.TravelPrologueModel;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Threading;

namespace hotelBooking.Application.Features.TravelPrologue.Queries.GetHotelList
{

    public class GetHotelListQueryHandler : IRequestHandler<GetTPHotelListQuery, ResponseModel<SearchTpHotelListDetailsResponse>>
    {
        private readonly ITravelPrologueService _travelPrologueService;
        private readonly IRepositoryManager _repository;
        private readonly ICacheKeyService _cacheKeys;
        private readonly ICacheService _cache;
        private readonly ITravelAffiliateHotelDetailRepository _tpHotelDetailRepo;
        private readonly IRepositoryManager repositoryManager;
        public bool FirstTimeRequest = false;
        private const string AtcSupplier = "ATC";
        private const string ChariotSupplier = "CHARIOT";
        private const string TravelAffiliate = "TRAVEL AFFILIATE";
        public GetHotelListQueryHandler(ITravelPrologueService travelPrologueService, IRepositoryManager repository, ICacheKeyService cacheKeys, ICacheService cache, ITravelAffiliateHotelDetailRepository tpHotelDetailRepo, IRepositoryManager repositoryManager)
        {
            _travelPrologueService = travelPrologueService;
            _repository = repository;
            _cacheKeys = cacheKeys;
            _cache = cache;
            _tpHotelDetailRepo = tpHotelDetailRepo;
            this.repositoryManager = repositoryManager;
        }

        public async Task<ResponseModel<SearchTpHotelListDetailsResponse>> Handle(GetTPHotelListQuery request, CancellationToken cancellationToken)
        {

            #region getting internal Hotels
            var internalHotels = await _repository.hotelSupplierSettingsRepository.GetALlSupplierInternalHotel();
            List<string>? AtcHotels = internalHotels.FirstOrDefault(x => x.SupplierName == AtcSupplier && x.IsActive)?.
                InternalHotels.Select(a => a.TpHotelId).ToList();

            List<string>? ChariotHotels = internalHotels.FirstOrDefault(x => x.SupplierName == ChariotSupplier && x.IsActive)?.
                InternalHotels.Select(a => a.TpHotelId).ToList();
            //List<string> ChariotHotels = _repository.internalHotelRepository.FindByCondition(x => x.IsActive, true).Select(a => a.TpHotelId).ToList();



            #endregion

            #region caching and filtering hotelIds
            var cacheData = await GetHotelCaching(request, cancellationToken);
            // remove ATC / our hotels
            if (AtcHotels != null && AtcHotels.Count > 0)
                cacheData.HotelIds = cacheData.HotelIds
                  .Except(AtcHotels)
                  .ToList();
            var predicate = new Func<string, bool>(x => !ChariotHotels.Contains(x));
            if (request.IsChariot)
            {
                predicate = new Func<string, bool>(x => ChariotHotels.Contains(x));
            }
            #endregion

            #region batch searhing and api call
            const int batchSize = 25;
            var hotelsIds = cacheData.HotelIds.Where(predicate).Take(batchSize).Distinct().ToList();
            var hotelDetailsList = new SearchTpHotelListDetailsResponse();

            request.HotelIds = hotelsIds.ToArray();
            if (request.HotelIds.Count() > 0)
            {
                if (request.IsChariot)
                {
                    hotelDetailsList = await _travelPrologueService.SearchHotelDetailLists(request);

                }
                else
                {
                    var tpHotels = new List<TravelAffiliateHotelDetails>(); ;

                    foreach (var ht in request.HotelIds)
                    {

                        #region calldetailsAPI
                        var content = await _travelPrologueService.GetHotelDetailByHotelIdAsync(
                      ht,
                      request.CheckInDate.ToString("yyyy-MM-dd"),
                      request.CheckOutDate.ToString("yyyy-MM-dd"),
                      request.PAX.Sum(a => a.Adult), request.PAX.Sum(a => a.Child), request.PAX.Max(a => a.RoomNumber), request.Nationality ?? "SG",
                     request.PAX);
                        if (content == null || content.LstRooms.Count == 0)
                        {
                            continue;
                        }
                        var hotelRooms = content.LstRooms;
                        var images = content.LstHotelImages;
                        var lstRoomDetails = content.LstRooms.SelectMany(x => x.LstRoomDetails).ToList();
                        var cheapestRoom = lstRoomDetails.OrderBy(x => x.TotalCostInclusive).FirstOrDefault();
                        var hotel = repositoryManager.travelAffiliateHotelsRepository
               .FindByCondition(a => a.IsActive && !a.IsDeleted && a.TpHotelId == ht, false).FirstOrDefault();
                        if (hotel == null)
                        {
                            continue;
                        }

                        var cheapestRoomPrice = (decimal)(content.LstRooms.Min(x => x.LstRoomDetails.Min(x => x.TotalCostInclusive)));
                        var details = new TravelAffiliateHotelDetails
                        {
                            TpHotelId = ht,
                            HotelName = !string.IsNullOrEmpty(content?.HotelName) ? content.HotelName : hotel.HotelName,
                            Description = content?.Description,
                            Address = content?.street1,
                            PostalCode = content?.postalCode,
                            Latitude = content?.latitude ?? 0,
                            Longitude = content?.longitude ?? 0,
                            StarRating = content?.StarRating.ToString(),
                            CityName = hotel.CityName,
                            CityId = hotel.CityId,
                            TPCityId = hotel.TPCityId,
                            CountryName = hotel.CountryName,
                            CountryId = hotel.CountryId,
                            ImagesJson = JsonSerializer.Serialize(images),
                            RawContentJson = content != null ? JsonSerializer.Serialize(content) : null,
                            MinPrice = cheapestRoomPrice,
                            PriceCurrency = cheapestRoom?.Currency,
                            PriceCheckIn = request.CheckInDate.ToDateTime(TimeOnly.MinValue),
                            PriceCheckOut = request.CheckOutDate.ToDateTime(TimeOnly.MinValue),
                            PriceInfoJson = hotelRooms.Count > 0 ? JsonSerializer.Serialize(hotelRooms) : null,
                            LastSyncedDate = DateTime.UtcNow
                        };
                        tpHotels.Add(details);
                    }
                    #endregion


                    if (tpHotels != null && tpHotels.Count() > 0)
                        hotelDetailsList = new SearchTpHotelListDetailsResponse
                        {
                            IsSuccess = true,
                            Hotels = tpHotels.Select(a => new TP_Hotel
                            {

                                TPHotelID = a.TpHotelId,
                                HotelName = a.HotelName,
                                HasFreeInternet = false,
                                Promotions = new string[0],
                                TotalCostInclusive = ((float)(a.MinPrice ?? 0)) * request.PAX.Count,
                                Currency = a.PriceCurrency ?? "SGD",
                                City = a.CityName ?? "",
                                Country = a.CountryName ?? "",
                                RoomId = "",
                                RoomName = "",
                                IsBreakfastIncluded = false,
                                StarRating = float.Parse(a.StarRating ?? "0.0"),
                                Images = (JsonSerializer.Deserialize<List<TravelPrologueHotelImage>>(a.ImagesJson, new JsonSerializerOptions
                                {
                                    PropertyNamingPolicy = null,
                                    WriteIndented = true
                                })?.Select(a => new TPHotelImage
                                {
                                    URL = a.URL,
                                    Title = a.Title
                                }).ToArray() ?? new TPHotelImage[0])

                            }).ToArray()
                        };

                }

            }
            #endregion

            #region Remove processed items and caching

            cacheData.HotelIds = cacheData.HotelIds
                .Except(hotelsIds)
                .ToList();
            if (cacheData.HotelIds.Where(predicate).Count() == 0)
            {
                hotelDetailsList.IsExhausted = true;
            }
            else
            {
                await _cache.RemoveAsync(cacheData.CacheKey, cancellationToken);
                await _cache.SetAsync(cacheData.CacheKey, cacheData, TimeSpan.FromHours(6), cancellationToken);
            }
            hotelDetailsList.RequestId = cacheData.RequestId;
            hotelDetailsList.Total = FirstTimeRequest ? cacheData.HotelIds.Count() : 0;

            #endregion




            return new ResponseModel<SearchTpHotelListDetailsResponse>
            {
                Succeeded = true,
                Data = hotelDetailsList,
                Message = "Fetched successfully"
            };
        }

        private async Task<HotelListCacheData> GetHotelCaching(GetTPHotelListQuery request, CancellationToken cancellationToken)
        {
            string cacheKey = string.Empty;
            string requestId = string.Empty;
            if (string.IsNullOrEmpty(request.RequestId))
            {

                requestId = Guid.NewGuid().ToString();
            }
            else
            {
                requestId = request.RequestId;
            }
            cacheKey = _cacheKeys.GetCacheKey(requestId, request.City.ToString(), true);
            var cacheData = await _cache.GetAsync<HotelListCacheData>(cacheKey, cancellationToken);
            if (cacheData != null)
            {
                if (cacheData.CacheRefreshDate.AddHours(6) < DateTime.UtcNow)
                {
                    await _cache.RemoveAsync(cacheKey, cancellationToken);
                    var hotelListData = await GetHotelListByCity(request.City);
                    if (hotelListData != null)
                    {
                        hotelListData.RequestId = requestId;
                        hotelListData.CacheKey = cacheKey;
                        await _cache.SetAsync(cacheKey, hotelListData, TimeSpan.FromHours(6), cancellationToken);
                        return hotelListData;
                    }
                    return new();
                }
                else
                {
                    return cacheData;
                }
            }
            else
            {

                var hotelListData = await GetHotelListByCity(request.City);
                if (hotelListData != null)
                {
                    hotelListData.RequestId = requestId;
                    hotelListData.CacheKey = cacheKey;
                    await _cache.SetAsync(cacheKey, hotelListData, TimeSpan.FromHours(6), cancellationToken);
                    return hotelListData;
                }
                return new();
            }
        }

        private async Task<HotelListCacheData?> GetHotelListByCity(int cityId)
        {
            FirstTimeRequest = true;
            var data = await _travelPrologueService.GetHotelListByCity(new Shared.TravelPrologueModel.TPGetHotelListByCityRequest
            {
                CityId = cityId,
            });
            if (data == null || !data.IsSuccess || data?.Hotels?.Count() == 0)
            {
                return null;
            }
            var model = new HotelListCacheData
            {
                CacheRefreshDate = DateTime.UtcNow,
                CityId = cityId,
                HotelIds = data.Hotels.Select(a => a.TpHotelId).Distinct().ToList()
            };
            return model;
        }

        public class HotelListCacheData
        {
            public DateTime CacheRefreshDate { get; set; }
            public string RequestId { get; set; }
            public string CacheKey { get; set; }
            public int CityId { get; set; }
            public List<string> HotelIds { get; set; }
        }
    }
}
