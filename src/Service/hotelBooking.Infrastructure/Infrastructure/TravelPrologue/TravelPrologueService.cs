using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Infrastructure.TravelPrologue;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Contracts.Persistence.Forex;
using hotelBooking.Application.Features.TravelPrologue.Command;
using hotelBooking.Application.Features.TravelPrologue.Queries.GetHotelList;
using hotelBooking.Application.Features.TravelPrologue.Queries.GetRoomRates;
using hotelBooking.Application.Models.TravelPrologue;
using hotelBooking.Domain.Entities.TravelPrologue;
using hotelBooking.Infrastructure.Scheduler.Jobs;
using hotelBooking.Shared.ConfigurationModels;
using hotelBooking.Shared.Enumerations;
using hotelBooking.Shared.Enumerations.BookingEnumerations;
using hotelBooking.Shared.TravelPrologueModel;
using Microsoft.CodeAnalysis;
using Microsoft.Extensions.Options;
using Quartz;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace hotelBooking.Infrastructure.Infrastructure.TravelPrologue
{
    public class TravelPrologueService : ITravelPrologueService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly TravelPrologueSettings _settings;
        private readonly IRepositoryManager _repositoryManager;
        private const string ChariotSupplier = "CHARIOT";
        private const string TravelAffiliate = "TRAVEL AFFILIATE";
        private readonly IRequestCurrencyService _currency;
        private readonly ISchedulerFactory _schedulerFactory;
        public TravelPrologueService(IHttpClientFactory httpClientFactory, IOptions<TravelPrologueSettings> options, IRepositoryManager repositoryManager, IRequestCurrencyService currency, ISchedulerFactory schedulerFactory)
        {
            _httpClientFactory = httpClientFactory;
            _settings = options.Value;
            _repositoryManager = repositoryManager;
            _currency = currency;
            _schedulerFactory = schedulerFactory;
        }

        public async Task<TravelPrologueCityResponse> GetCitiesAsync(string countryCode, string getCitiesEndpoint)
        {

            var settings = await GetBaseSetting(IsChariot: false);
            var request = new GetCitiesRequest
            {
                Token = settings.Key,
                CountryCode = countryCode
            };
            var data = await PostJsonAsync(settings.BaseUrl + _settings.Endpoints.GetCities, request);
            return JsonSerializer.Deserialize<TravelPrologueCityResponse>(data, new JsonSerializerOptions
            {
                PropertyNamingPolicy = null,
                WriteIndented = true
            }) ?? new TravelPrologueCityResponse { IsSuccess = false, Error = "Failed to deserialize response." };
        }

        public async Task<TravelPrologueHotelDetailData> GetHotelDetailByHotelIdAsync(string tpHotelID, string checkIn,
            string checkOut, int adults, int childs, int rooms, string passportIssuanceCountry, List<SearchPAXModel> PAX)
        {
            bool ISChariot = false;
            var internalHotels = await _repositoryManager.hotelSupplierSettingsRepository.GetALlSupplierInternalHotel();
            List<string>? ChariotHotels = internalHotels.FirstOrDefault(x => x.SupplierName == ChariotSupplier && x.IsActive)?.
                InternalHotels.Select(a => a.TpHotelId).ToList();
            if (ChariotHotels != null && ChariotHotels.Contains(tpHotelID))
            {
                ISChariot = true;
            }

            var settings = await GetBaseSetting(IsChariot: ISChariot);
            var roomInfo = CalculateRoomFormat(PAX);

            var request = new HotelDetailByHotelIdRequest
            {
                Token = settings.Key,
                SubToken = _settings.SubToken ?? "",
                TpHotelID = tpHotelID,
                CheckIn = checkIn,
                CheckOut = checkOut,
                RoomFormat = roomInfo,
                Adults = adults,
                Childs = childs,
                Rooms = rooms,
                PassportIssuanceCountry = "SG"
            };
            var test = Newtonsoft.Json.JsonConvert.SerializeObject(request);
            var data = await PostJsonAsync(settings.BaseUrl + _settings.Endpoints.GetDetailByHotelId, request);
            if (string.IsNullOrEmpty(data))
            {
                return new TravelPrologueHotelDetailData { HotelID = tpHotelID, HotelName = "Unknown", Description = "Failed to deserialize response." };

            }
            var resp = JsonSerializer.Deserialize<TravelPrologueHotelDetailData>(data, new JsonSerializerOptions
            {
                PropertyNamingPolicy = null,
                WriteIndented = true
            }) ?? new TravelPrologueHotelDetailData { HotelID = tpHotelID, HotelName = "Unknown", Description = "Failed to deserialize response." };
            ;
            resp.IsChariot = ISChariot;
            return resp;


        }

        public async Task<TPGetHotelListByCityResponse> GetHotelListByCity(TPGetHotelListByCityRequest request)
        {
            var settings = await GetBaseSetting(IsChariot: false);

            request.Token = settings.Key;
            var data = await PostJsonAsync(settings.BaseUrl + _settings.Endpoints.GetHotels, request);
            return JsonSerializer.Deserialize<TPGetHotelListByCityResponse>(data, new JsonSerializerOptions
            {
                PropertyNamingPolicy = null,
                WriteIndented = true
            }) ?? new TPGetHotelListByCityResponse { IsSuccess = false, Error = "Failed to deserialize response." };
        }

        public async Task<SearchTpHotelListDetailsResponse> SearchHotelDetailLists(GetTPHotelListQuery query)
        {
            var settings = await GetBaseSetting(IsChariot: query.IsChariot);
            var roomInfo = CalculateRoomFormat(query.PAX);
            var model = new SearchTPHotelListDetailsRequest
            {
                TPHotelIds = query.HotelIds ?? Array.Empty<string>(),
                CheckIn = query.CheckInDate.ToString("yyyy-MM-dd"),
                CheckOut = query.CheckOutDate.ToString("yyyy-MM-dd"),
                RoomFormat = roomInfo,
                Token = settings.Key,
                Nationality = query.Nationality ?? ""
            };
            var test = Newtonsoft.Json.JsonConvert.SerializeObject(model);
            var data = await PostJsonAsync(settings.BaseUrl + _settings.Endpoints.GetHotelList, model);
            if (string.IsNullOrEmpty(data))
            {
                return new SearchTpHotelListDetailsResponse { IsSuccess = false, Error = "Failed to deserialize response." };
            }
            return JsonSerializer.Deserialize<SearchTpHotelListDetailsResponse>(data, new JsonSerializerOptions
            {
                PropertyNamingPolicy = null,
                WriteIndented = true
            }) ?? new SearchTpHotelListDetailsResponse { IsSuccess = false, Error = "Failed to deserialize response." };

        }
        public async Task<ResponseModel<BookingOrder>> BookOrder(BookHotelCommand command)
        {
            bool ischariot = false;
            var internalHotels = await _repositoryManager.hotelSupplierSettingsRepository.GetALlSupplierInternalHotel();

            var chariotHotels = internalHotels.Where(a => a.SupplierName == ChariotSupplier).SelectMany(a => a.InternalHotels).ToList().Select(a => a.TpHotelId);
            if (chariotHotels.Contains(command.roomList.FirstOrDefault()?.HotelId))
            {
                ischariot = true;
            }

            var settings = await GetBaseSetting(IsChariot: ischariot);
            var request = new BookHotelRequestModel
            {
                Token = settings.Key,
                BookingSource = command.roomList.FirstOrDefault()?.AvailToken ?? "",
                Travellers = command.PAXDetail.Select(a => new Traveller
                {
                    Index = a.Index,
                    FirstName = a.FirstName,
                    LastName = a.LastName,
                    Email = a.Email,
                    CountryCode = a.CountryCode,
                    PhoneNumber = a.PhoneNumber,
                    TravellerType = a.TravellerType,
                    Salutation = a.Salutation,
                    Nationality = a.Nationality,
                    InRoomNo = a.InRoomNo
                }).ToList(),
                BillingAddressDetails = new BillingAddressDetail
                {
                    BillingLine1 = command.ContactPerson.AddressLine1,
                    BillingLine2 = command.ContactPerson.AddressLine2 ?? "",
                    BillingCity = command.ContactPerson.City,
                    BillingState = command.ContactPerson.State,
                    BillingCountry = command.ContactPerson.Country,
                    BillingZipCode = command.ContactPerson.ZipCode,
                },
                PaymentDetails = null
            };
            var requestHJson = Newtonsoft.Json.JsonConvert.SerializeObject(request);
            var data = new BookingOrder
            {
                UserId = command.UserId,
                HotelId = command.roomList.FirstOrDefault()?.HotelId ?? "",
                BookingSource = BookingEndPoint.PrologueAPI.ToString(),
                SelectedRoomJson = requestHJson,
                Currency = command.Currency,
                Amount = command.TotalAmount + command.Surcharge,
                CheckinDate = command.CheckInDate,
                CheckoutDate = command.CheckOutDate,
                BookingStatus = (int)TravelAffiliateBookingStatus.Hold,
                PaymentStatus = (int)PaymentStatusEnum.Pending,
                ContactPersonJson = Newtonsoft.Json.JsonConvert.SerializeObject(command.ContactPerson),
                RoomInfo = command.RoomInfo,
                Surcharge = command.Surcharge
            };
            await _repositoryManager.bookingOrderRepository.AddAsync(data);
            await ScheduleCancelJobAsync(data.Id);

            // remove this
            //await BookRoom(data.Id);
            //
            return new ResponseModel<BookingOrder> { Succeeded = true, Data = data };
        }

        public async Task<ResponseModel<string>> CancelOrder(Guid BookingOrderId)
        {
            var settings = await GetBaseSetting(IsChariot: false);

            var bookingOrder = _repositoryManager.bookingOrderRepository.FindById(BookingOrderId);
            var bookingRef = bookingOrder.BookingRef;
            if (string.IsNullOrEmpty(bookingRef))
            {
                return new ResponseModel<string> { Succeeded = false, Message = "Booking reference is missing, cannot proceed with cancellation." };
            }
            var bookingLog = _repositoryManager.bookingResponseLogRepository.FindByCondition(a => a.BookingOrderId == BookingOrderId.ToString(), true)?.FirstOrDefault();
            if (bookingLog == null || string.IsNullOrEmpty(bookingLog.Response))
                return new ResponseModel<string> { Succeeded = false, Message = "Booking reference is missing, cannot proceed with cancellation." };

            var bookingResponse = Newtonsoft.Json.JsonConvert.DeserializeObject<BookingResponse>(bookingLog.Response);
            if (bookingResponse == null)
                return new ResponseModel<string> { Succeeded = false, Message = "Booking reference is missing, cannot proceed with cancellation." };

            var request = new CancelBookingRequest
            {
                BookingRef = bookingRef,
                Token = settings.Key,
                Email = bookingResponse.CustomerEmail ?? "",
            };
            var response = await PostJsonAsync(settings.BaseUrl + _settings.Endpoints.Cancel, request);
            CancelBookingResponse? cancelResponse = JsonSerializer.Deserialize<CancelBookingResponse>(response, new JsonSerializerOptions
            {
                PropertyNamingPolicy = null,
                WriteIndented = true
            });
            if (cancelResponse != null && cancelResponse.status)
            {
                bookingOrder.BookingStatus = (int)TravelAffiliateBookingStatus.Canceled;
                await _repositoryManager.bookingCancelLogRepository.AddAsync(new BookingCancelLog
                {
                    BookingOrderId = BookingOrderId,
                    CancellationNumber = cancelResponse.CancellationNumber,
                    Request = JsonSerializer.Serialize(request),
                    Response = JsonSerializer.Serialize(cancelResponse),
                    BookinbRef = bookingRef,
                    Status = cancelResponse.status.ToString()
                });
                await _repositoryManager.bookingOrderRepository.UpdateAsync(bookingOrder);
                return new ResponseModel<string> { Succeeded = cancelResponse?.status ?? false, Message = cancelResponse?.message ?? "" };
            }
            return new ResponseModel<string> { Succeeded = false, Message = cancelResponse?.message ?? "Cancellation failed." };
        }
        public async Task<ResponseModel<BookingResponse>> BookRoom(Guid BookingOrderId)
        {
            var bookingOrder = _repositoryManager.bookingOrderRepository.FindById(BookingOrderId);
            try
            {

                bool ischariot = false;
                var internalHotels = await _repositoryManager.hotelSupplierSettingsRepository.GetALlSupplierInternalHotel();

                var chariotHotels = internalHotels.Where(a => a.SupplierName == ChariotSupplier).SelectMany(a => a.InternalHotels).ToList().Select(a => a.TpHotelId);
                if (chariotHotels.Contains(bookingOrder.HotelId))
                {
                    ischariot = true;
                }

                var settings = await GetBaseSetting(IsChariot: ischariot);
                var request = bookingOrder.SelectedRoomJson;
                var requestData = Newtonsoft.Json.JsonConvert.DeserializeObject<BookHotelRequestModel>(request);
                var response = await PostJsonAsync(settings.BaseUrl + _settings.Endpoints.Book, requestData);
                //string response = @"{""UpdatePurchasedProductDetailsRequest"":null,""UniqueTxnId"":""2026033104520908"",""Amount"":""360"",""CustomerName"":""Chancellor"",""CustomerEmail"":""turec@mailinator.com"",""BookingStatus"":""On Request"",""IsPendingProviderConfirmation"":false,""BookingId"":""4d55a45d-1978-48b1-824c-d60faedd632b"",""Currency"":""SGD"",""ErrorMsg"":null,""ProductType"":""hotel"",""BookingRef"":""ETRAON26033100042312323"",""CustomerBookingRef"":""2026033104520908"",""AgentBookingRef"":null,""MainagentBookingRef"":""ETRAON2603310004"",""ProductBookingId"":""11432"",""ObjActivitySearch"":null,""Status"":false,""IsPayLink"":false,""PaymentId"":""00000000-0000-0000-0000-000000000000"",""PaymentType"":null,""CardNumber"":null,""ExpiryDate"":null,""CreditCardUrl"":"""",""TransactionID"":null,""SourceApplication"":""B2B"",""PNRNumber"":null,""IsPromotion"":false,""AgentID"":0,""paymenttypemsg"":""CreditLimit"",""CreditBalances"":[{""Type"":""Own"",""BalanceAmount"":2547.72,""Currency"":""SGD""}],""TransPK"":0,""Provider"":""hpn"",""CancellationPolicy"":""Amount penalty of $75 charge applies if changes or cancellations are made on or after 07 Apr 2026 00:00.<br />1 night charge applies if changes or cancellations are made on or after 11 Apr 2026 00:00.<br />No show, 1 night penalty applies.<br /><br />The cancellation date and time is based on hotel local time. Please consider local time difference and allow extra time where applicable. Early Check out will be charged for the total length of stay as originally reserved."",""ImportantInformation"":""<p>PROMO / REMARKS. - UAT Agent Account , Wholesale w/BF 24-26.<br /></p><p><strong>HOTEL MESSAGE.</strong> <p>Hotel message BY SAMA Agent - 2027</p></p>"",""AdditionalInformation"":""Additional Information: - Late Check-in: If late arrival is expected please inform the booking office as some hotels have limited reception services after 21:00 hours. Failing to inform the hotel of a late arrival can result in the space being released. - Requests: Specific room types, smoking preferences and bedding types cannot be guaranteed and are subject to availability at the time of check-in. It is always guaranteed that the room provided by the hotel will accommodate the number of guests booked. - Hotel Charges: Additional hotel services, resort fees and city taxes must be paid to the hotel directly. We are not responsible for hidden hotel fees and have no control over their implementation. - Early Check-out: Any early check-out is liable to full charges. In the event of an early check-out please obtain an early check-out slip from the hotel."",""SupplierConfirmationRemarks"":null}";
                BookingResponse? bookingResponseWithSettings = JsonSerializer.Deserialize<BookingResponse>(response, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = null,
                    WriteIndented = true
                });
                if (bookingResponseWithSettings == null)
                {
                    return new ResponseModel<BookingResponse>
                    {
                        Succeeded = false,
                        Message = "Failed to deserialize booking response.",
                        Errors = new[] { "Deserialization error" }
                    };
                }
                var respModel = new ResponseModel<BookingResponse>()
                {
                    Data = bookingResponseWithSettings,
                    Succeeded = bookingResponseWithSettings.BookingStatus == "Success",
                    Message = bookingResponseWithSettings.BookingStatus == "Success" ? $"Booking successful with ref code {bookingResponseWithSettings.BookingRef}" : $"Booking failed: {bookingResponseWithSettings.ErrorMsg}",
                };
                if (bookingResponseWithSettings.BookingStatus == "Success")
                {
                    bookingOrder.BookingStatus = (int)TravelAffiliateBookingStatus.Confirmed;
                    bookingOrder.BookingDate = DateTime.UtcNow;
                    bookingOrder.BookingRef = bookingResponseWithSettings.BookingRef;
                }
                else if (bookingResponseWithSettings.BookingStatus == "Pending Supplier Confirmation")
                {
                    bookingOrder.BookingStatus = (int)TravelAffiliateBookingStatus.SupplierPending;
                    bookingOrder.BookingDate = DateTime.UtcNow;
                    bookingOrder.BookingRef = bookingResponseWithSettings.BookingRef;
                }
                else if (bookingResponseWithSettings.BookingStatus == "On Request")
                {
                    bookingOrder.BookingStatus = (int)TravelAffiliateBookingStatus.OnRequest;
                    bookingOrder.BookingDate = DateTime.UtcNow;
                    bookingOrder.BookingRef = bookingResponseWithSettings.BookingRef;
                }
                else
                {
                    bookingOrder.BookingRef = bookingResponseWithSettings.BookingRef;
                    // refund logic can be implemented here if needed
                    bookingOrder.BookingStatus = (int)TravelAffiliateBookingStatus.Canceled;
                }
                var internalHotel = _repositoryManager.internalHotelRepository.FindByCondition(a => a.TpHotelId == bookingOrder.HotelId, true).FirstOrDefault();
                _repositoryManager.bookingResponseLogRepository.Create(new BookingResponseLog
                {
                    Request = JsonSerializer.Serialize(request),
                    Response = JsonSerializer.Serialize(bookingResponseWithSettings),
                    CreatedDate = DateTime.UtcNow,
                    Reference = internalHotel != null ? $"Chariot-{bookingOrder.HotelId}" : $"TravelAffiliates-{bookingOrder.HotelId}",
                    ClientId = bookingOrder.UserId,
                    Status = bookingResponseWithSettings.BookingStatus,
                    BookingId = bookingResponseWithSettings.BookingId,
                    BookingRef = bookingResponseWithSettings.BookingRef,
                    Currency = bookingResponseWithSettings.Currency,
                    TotalPrice = decimal.TryParse(bookingResponseWithSettings.Amount, out var amount) ? amount : 0,
                    CreditAfterBalance = bookingResponseWithSettings.CreditBalances.FirstOrDefault()?.BalanceAmount ?? 0,
                    UniqueTxnId = bookingResponseWithSettings.UniqueTxnId,
                    ErrorMessage = bookingResponseWithSettings.ErrorMsg,
                    BookingOrderId = BookingOrderId.ToString()
                });
                await _repositoryManager.bookingOrderRepository.UpdateAsync(bookingOrder);
                return respModel;
            }
            catch (Exception ex)
            {
                bookingOrder.BookingStatus = (int)TravelAffiliateBookingStatus.Canceled;
                await _repositoryManager.bookingOrderRepository.UpdateAsync(bookingOrder);

                // refund logic can be implemented here if needed
                return new ResponseModel<BookingResponse>
                {
                    Succeeded = false,
                    Message = $"An error occurred while processing the booking: {ex.Message}",
                    Errors = new[] { ex.ToString() }
                };
            }

        }

        //public async Task<ResponseModel>
        public async Task<GetRoomRatesQuery> GetRoomRates(GetRoomRatesQuery query)
        {
            bool ischariot = false;
            var internalHotels = await _repositoryManager.hotelSupplierSettingsRepository.GetALlSupplierInternalHotel();

            var chariotHotels = internalHotels.Where(a => a.SupplierName == ChariotSupplier).SelectMany(a => a.InternalHotels).ToList().Select(a => a.TpHotelId);
            if (chariotHotels.Contains(query.roomList.FirstOrDefault()?.HotelId))
            {
                ischariot = true;
            }

            var settings = await GetBaseSetting(IsChariot: ischariot);



            foreach (var item in query.roomList)
            {
                try
                {
                    var request = new GetRateRulesModel
                    {
                        RequestCode = item.RequestCode,
                        SubToken = _settings.SubToken ?? "",
                        Token = settings.Key


                    };
                    var data = await PostJsonAsync(settings.BaseUrl + _settings.Endpoints.GetRateRules, request);
                    var resp = JsonSerializer.Deserialize<List<RateRulesResponseModel>>(data, new JsonSerializerOptions
                    {
                        PropertyNamingPolicy = null,
                        WriteIndented = true
                    });
                    if (resp != null)
                    {
                        foreach (var rates in resp)
                        {
                            foreach (var price in rates.PriceBreakDown)
                            {
                                price.DisplayAmount = await _currency.ConvertToCurrent("SGD", (decimal)price.TotalCostInclusive);
                                price.Currency = _currency.Current.Currency;

                            }
                        }


                        item.RoomRates = resp;

                    }
                }
                catch (Exception ex)
                {
                    continue;
                }
            }

            return query;

        }
        private async Task<string> PostJsonAsync<TRequest>(string endpoint, TRequest request)
        {
            if (string.IsNullOrWhiteSpace(endpoint))
            {
                throw new ArgumentException("Endpoint cannot be empty.", nameof(endpoint));
            }

            var client = _httpClientFactory.CreateClient(nameof(TravelPrologueService));
            var jsonOptions = new JsonSerializerOptions
            {
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                PropertyNamingPolicy = null,
                WriteIndented = true
            };
            Console.WriteLine($"end point: {endpoint}");
            var json = JsonSerializer.Serialize(request, jsonOptions);
            Console.WriteLine($"request: {json}");
            using var content = new StringContent(json, Encoding.UTF8, "application/json");
            using var response = await client.PostAsync(endpoint, content);
            var responseBody = await response.Content.ReadAsStringAsync();

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                throw new Exception($"Endpoint not found.{Environment.NewLine}Endpoint: {endpoint}{Environment.NewLine}Response: {responseBody}");
            }

            if (response.StatusCode == HttpStatusCode.UnsupportedMediaType)
            {
                throw new Exception($"Unsupported Media Type.{Environment.NewLine}Endpoint: {endpoint}{Environment.NewLine}Response: {responseBody}");
            }

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Request failed.{Environment.NewLine}Status Code: {(int)response.StatusCode} {response.StatusCode}{Environment.NewLine}Endpoint: {endpoint}{Environment.NewLine}Response: {responseBody}");
            }
            Console.WriteLine($"Response: {responseBody}");
            return responseBody;
        }
        private string CalculateRoomFormat(List<SearchPAXModel> paxes)
        {
            var roomString = "room1=";
            for (int i = 0; i < paxes.Count; i++)
            {
                var data = paxes[i];
                if (i > 0)
                {
                    roomString += $"&room{i + 1}=";
                }
                // add adults
                roomString += $"{data.Adult},0";  // 0 chain adult and child chutyaune
                if (data.Child > 0)
                {
                    for (var j = 0; j < data.Child; j++)
                    {
                        var age = data.ChildAges.FirstOrDefault(a => a.ChildIndex == j + 1);
                        roomString += $",{age?.ChildAge ?? 5}";  // for now
                    }
                }

            }
            return roomString;
        }

        public async Task<BookingDetailsResponse> GetBookingDetails(string bookingRef)
        {
            var settings = await GetBaseSetting(IsChariot: false);

            var data = await PostJsonAsync(settings.BaseUrl + _settings.Endpoints.GetBooking, new GetBookingModel
            {
                Token = settings.Key,
                BookingRef = bookingRef,
                AgentBookingRef = null
            });
            if (data == null || string.IsNullOrEmpty(data))
            {
                return new BookingDetailsResponse
                {
                    IsSuccess = false
                };
            }

            return JsonSerializer.Deserialize<BookingDetailsResponse>(data, new JsonSerializerOptions
            {
                PropertyNamingPolicy = null,
                WriteIndented = true
            }) ?? new BookingDetailsResponse { IsSuccess = false, Error = "Failed to deserialize response." };

        }

        public async Task<CitiesResponse> GetCityList(string countryCode)
        {
            try
            {
                var settings = await GetBaseSetting(IsChariot: false);

                var request = new GetCitiesRequest
                {
                    Token = settings.Key,
                    CountryCode = countryCode
                };
                var data = await PostJsonAsync(settings.BaseUrl + _settings.Endpoints.GetCities, request);
                var resp = JsonSerializer.Deserialize<CitiesResponse>(data, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = null,
                    WriteIndented = true
                });
                return resp ?? new CitiesResponse { IsSuccess = false, Error = "Failed to deserialize response." };
            }
            catch (Exception ex)
            {
                return new CitiesResponse
                {
                    IsSuccess = false
                };
            }
            ;

        }

        private async Task<TravelAffiliateSettingModel> GetBaseSetting(bool IsChariot)
        {
            var suppliers = _repositoryManager.hotelSupplierSettingsRepository
                .FindByCondition(a => a.IsActive && !a.IsDeleted, false).ToList();
            var supplier = suppliers.FirstOrDefault(a => a.SupplierName.ToUpper() == (IsChariot ? ChariotSupplier : TravelAffiliate));

            // fall back to appsettings (TravelPrologueSettings) when the supplier setting is missing or blank;
            // never use the URL as the key
            var baseUrl = string.IsNullOrWhiteSpace(supplier?.ApiEndpoint) ? _settings.BaseUrl : supplier!.ApiEndpoint;
            var key = string.IsNullOrWhiteSpace(supplier?.ApiKey) ? _settings.Token : supplier!.ApiKey;
            baseUrl = baseUrl.Trim();
            if (!baseUrl.EndsWith('/')) baseUrl += "/";

            return await Task.FromResult(new TravelAffiliateSettingModel
            {
                BaseUrl = baseUrl,
                Key = key.Trim(),
            });
        }

        private async Task ScheduleCancelJobAsync(Guid bookingId)
        {
            var scheduler = await _schedulerFactory.GetScheduler();

            var jobKey = new JobKey($"cancel-booking-{bookingId}", "booking-cancellations");

            var job = JobBuilder.Create<CancelPendingBookingJob>()
                .WithIdentity(jobKey)
                .UsingJobData("bookingId", bookingId.ToString())
                .UsingJobData("bookingSource", CregisBookingSource.TpHotel.ToString())
                .StoreDurably(false)
                .Build();

            var trigger = TriggerBuilder.Create()
                .WithIdentity($"trigger-cancel-{bookingId}", "booking-cancellations")
                .StartAt(DateTimeOffset.UtcNow.AddHours(1))
                .Build();

            await scheduler.ScheduleJob(job, trigger);
        }

    }

}
