using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Contracts.Persistence.Forex;
using hotelBooking.Application.Features.TravelPrologue.Queries.GetHotelDetailByHotelId;
using hotelBooking.Domain.Entities.Client.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using hotelBooking.Application.Common.Helper;
using hotelBooking.Application.Contracts.Persistence.TravelPrologues;
using hotelBooking.Shared.ConfigurationModels;
using hotelBooking.Shared.TravelPrologueModel;
using MediatR;
using Microsoft.Extensions.Options;

namespace hotelBooking.Application.Features.Client.Queries.HotelDetail
{
    public class SearchHotelDetailQueryHandler : IRequestHandler<SearchHotelDetailQuery, ResponseModel<HotelDetailSearchDto>>
    {
        private readonly IRepositoryManager _repository;
        private readonly IMediator _mediator;
        private readonly IRequestCurrencyService _currency;
        private readonly ITravelAffiliateHotelDetailRepository _travelAffiliateHotels;
        private readonly TravelAffiliateSyncSettings _syncSettings;

        public SearchHotelDetailQueryHandler(IRepositoryManager repository, IMediator mediator, IRequestCurrencyService currency,
            ITravelAffiliateHotelDetailRepository travelAffiliateHotels, IOptions<TravelPrologueSettings> travelPrologueSettings)
        {
            _repository = repository;
            _mediator = mediator;
            _currency = currency;
            _travelAffiliateHotels = travelAffiliateHotels;
            _syncSettings = travelPrologueSettings.Value.Sync ?? new TravelAffiliateSyncSettings();
        }

        private async Task<HotelDetailSearchDto?> BuildFromStoredContentAsync(string tpHotelId)
        {
            var hotel = await _travelAffiliateHotels.GetByTpHotelId(tpHotelId);
            if (hotel == null)
            {
                return null;
            }
            var images = new List<TravelPrologueHotelImage>();
            try
            {
                images = System.Text.Json.JsonSerializer.Deserialize<List<TravelPrologueHotelImage>>(hotel.ImagesJson ?? "[]") ?? new();
            }
            catch (System.Text.Json.JsonException)
            {
            }
            double.TryParse(hotel.StarRating, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var star);
            return new HotelDetailSearchDto
            {
                Id = Guid.Empty,
                HotelName = hotel.HotelName,
                Description = hotel.Description,
                Star = (int)Math.Round(star),
                PropertyType = "Hotel",
                CountryName = hotel.CountryName,
                CityName = hotel.CityName,
                AddressLine1 = hotel.Address,
                Zip = hotel.PostalCode ?? "",
                StateName = "",
                Alpha2Code = hotel.TPCountryCode ?? "",
                FileURL = images.FirstOrDefault()?.URL ?? "",
                TotalImage = images.Count.ToString(),
                LstRooms = new List<TravelPrologueRoomGroup>(),
                ImageList = images.Select(a => new ImageSearchDto { OriginalName = a.Title, FileURL = a.URL }).ToList(),
                ExternalSurcharges = await _repository.externalHotelSurchaseRepository.GetAllActive(),
                Currency = _currency.Current.Currency
            };
        }

        public async Task<ResponseModel<HotelDetailSearchDto>> Handle(SearchHotelDetailQuery request, CancellationToken cancellationToken)
        {
            if (request.ThirdParty && !string.IsNullOrEmpty(request.TpHotelId))
            {
                var dateError = SearchDateRules.Validate(request.CheckInDate, request.CheckOutDate, _syncSettings.MaxSearchDaysAhead);
                if (dateError != null)
                {
                    return new ResponseModel<HotelDetailSearchDto> { Succeeded = false, Message = dateError };
                }

                // live availability (Check availability): rooms and rates for the searched dates and guests
                ResponseModel<TravelPrologueHotelDetailData>? resp = null;
                try
                {
                    resp = await _mediator.Send(new GetHotelDetailByHotelIdQuery()
                    {
                        CheckInDate = request.CheckInDate,
                        CheckOutDate = request.CheckOutDate,
                        HotelId = request.TpHotelId,
                        PAX = request.PAX.Select(a => new TravelPrologue.Queries.GetHotelList.SearchPAXModel
                        {
                            Adult = a.Adult,
                            Child = a.Child,
                            RoomNumber = a.RoomNumber,
                            ChildAges = a.ChildAges ?? new()
                        }).ToList(),
                        PassportIssuanceCountry = "",
                    }, cancellationToken);
                }
                catch (Exception)
                {
                    resp = null;
                }

                if (resp == null || !resp.Succeeded || resp.Data == null)
                {
                    // no rooms for these dates (or supplier unavailable): show the synced hotel content without rooms
                    var stored = await BuildFromStoredContentAsync(request.TpHotelId);
                    if (stored == null)
                    {
                        return new ResponseModel<HotelDetailSearchDto>()
                        {
                            Succeeded = false,
                            Message = MessageConstants.Error
                        };
                    }
                    stored.AvailabilityMessage = resp == null
                        ? "We could not check availability right now. Please try again in a moment."
                        : "No rooms are available for the selected dates and guests. Please try different dates.";
                    return new ResponseModel<HotelDetailSearchDto>
                    {
                        Data = stored,
                        Succeeded = true,
                        Message = stored.AvailabilityMessage
                    };
                }
                int.TryParse(resp.Data.StarRating, out int star);
                var model = new HotelDetailSearchDto()
                {
                    Id = Guid.Empty,
                    HotelName = resp.Data.HotelName,
                    Currency = resp.Data.Currency,
                    Description = resp.Data.Description,
                    Star = star,
                    //EstablishedYear = resp.Data.EstablishedYear,
                    ImportantNotes = resp.Data.HotelMessage,
                    //HotelStrength = resp.Data.HotelStrength,
                    PropertyType = "Hotel",
                    CountryName = resp.Data.Destination,
                    CityName = resp.Data.city,
                    AddressLine1 = resp.Data.street1,
                    //AddressLine2 = resp.Data.,
                    //Website = resp.Data.Website,
                    Zip = resp.Data.postalCode ?? "",
                    StateName = "",
                    Alpha2Code = "",
                    FileURL = resp.Data.LstHotelImages.FirstOrDefault()?.URL ?? "",
                    TotalImage = (resp.Data.LstHotelImages.Count()).ToString(),
                    LstRooms = resp.Data.LstRooms,
                    ImageList = resp.Data.LstHotelImages.Select(a => new ImageSearchDto
                    {
                        OriginalName = a.Title,
                        FileURL = a.URL
                    }).ToList(),
                    //Amenities = resp.Data.Amenities.Select(a => new FacilitiesSearchDto
                    //{
                    //    FacilitiesId = a.FacilitiesId,
                    //    FacilitiesName = a.FacilitiesName
                    //}).ToList(),
                    //Facilities = resp.Data.Facilities.Select(a => new FacilitiesSearchDto
                    //{
                    //    FacilitiesId = a.FacilitiesId,
                    //    FacilitiesName = a.FacilitiesName
                    //}).ToList(),
                    //PopularLandmarks = resp.Data.PopularLandmarks.Select(a => new LandmarkSearchDto
                    //{
                    //    LandmarkId = a.LandmarkId,
                    //    LandmarkName = a.LandmarkName
                    //}).ToList()
                };
                if (model != null)
                {
                    foreach (var bd in model.LstRooms)
                    {
                        foreach (var rt in bd.LstRoomDetails)
                        {
                           
                            rt.Amount = (await _currency.ConvertToCurrent("SGD", (decimal)rt.Amount));
                            rt.TotalCost = (await _currency.ConvertToCurrent("SGD", (decimal)rt.TotalCost));
                            rt.TotalCostInclusive = (await _currency.ConvertToCurrent("SGD", (decimal)rt.TotalCostInclusive));
                            rt.Currency = _currency.Current.Currency;
                        }
                    }
                }
                model.ExternalSurcharges = await _repository.externalHotelSurchaseRepository.GetAllActive();
                model.Currency = _currency.Current.Currency;

                return new ResponseModel<HotelDetailSearchDto>()
                {
                    Data = model,
                    Succeeded = true,
                    Message = MessageConstants.Fetched
                };
            }
            var data = await _repository.hotelSearchService.GetDetail(request);
            if(data!=null)
            {
                foreach (var  bd in data.BeddingList) 
                {
                    foreach(var rt in bd.Rates)
                    {
                        rt.DisplayAmount = (double)( await _currency.ConvertToCurrent("MYR", (decimal)rt.Amount));
                        rt.Currency = _currency.Current.Currency;
                    }
                }
            }
            data.Currency = _currency.Current.Currency;
            return new ResponseModel<HotelDetailSearchDto>()
            {
                Data = data,
                Succeeded = true,
                Message = MessageConstants.Fetched
            };
        }
    }
}
