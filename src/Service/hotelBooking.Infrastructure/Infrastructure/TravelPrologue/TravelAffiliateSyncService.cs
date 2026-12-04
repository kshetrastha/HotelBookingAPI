using hotelBooking.Application.Contracts.Infrastructure.TravelPrologue;
using hotelBooking.Domain.Entities.Region.DatabaseModel;
using City = hotelBooking.Domain.Entities.Region.DatabaseModel.City;
using hotelBooking.Domain.Entities.TravelPrologue;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Shared.ConfigurationModels;
using hotelBooking.Shared.TravelPrologueModel;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Diagnostics;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace hotelBooking.Infrastructure.Infrastructure.TravelPrologue
{
    /// <summary>
    /// Travel Affiliate (Travel Prologue Pull API) sync.
    ///
    /// For each country enabled for Travel Affiliate (Region.Country.EnableTravelAffiliate) or the countries asked for:
    ///   1. Cities    - GetCities(countryCode)       -> Region.City (TravelAffiliatesId)
    ///   2. HotelList - GetHotels(cityId)            -> Prologue.TravelAffiliateHotels (upsert, hotels no longer returned are deactivated)
    ///   3. Content   - GetHotelsContent(hotelIds)   -> Prologue.TravelAffiliateHotelDetails (upsert)
    ///   4. Price     - GetHotelList(25 hotelIds, sample stay) -> Prologue.TravelAffiliateHotelRoomPrices (cheapest rate per room type)
    ///                                                  and TravelAffiliateHotelDetails.MinPrice (cheapest room type)
    ///
    /// Every run is recorded in Prologue.TravelAffiliateSyncRun and every record it touches in Prologue.TravelAffiliateSyncRunItem.
    /// Work is saved per city, so a failure keeps everything done so far.
    /// </summary>
    public class TravelAffiliateSyncService : ITravelAffiliateSyncService
    {
        // one sync at a time per process (full and price-only jobs share the same tables)
        private static readonly SemaphoreSlim RunLock = new(1, 1);

        private const string TravelAffiliateSupplier = "TRAVEL AFFILIATE";

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = null,
            NumberHandling = JsonNumberHandling.AllowReadingFromString,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        private readonly RepositoryContext _context;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly TravelPrologueSettings _settings;
        private readonly TravelAffiliateSyncSettings _sync;
        private readonly ILogger<TravelAffiliateSyncService> _logger;

        // per-run state
        private TravelAffiliateSyncRun _run = null!;
        private string _baseUrl = string.Empty;
        private string _token = string.Empty;
        private readonly List<TravelAffiliateSyncRunItem> _pendingItems = new();
        private readonly List<string> _errors = new();
        private int _apiCalls;
        private int _apiFailures;

        public TravelAffiliateSyncService(
            RepositoryContext context,
            IHttpClientFactory httpClientFactory,
            IOptions<TravelPrologueSettings> options,
            ILogger<TravelAffiliateSyncService> logger)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
            _settings = options.Value;
            _sync = options.Value.Sync ?? new TravelAffiliateSyncSettings();
            _logger = logger;
        }

        #region Queue

        public async Task<TravelAffiliateSyncRun> QueueRunAsync(TravelAffiliateSyncRequest request, CancellationToken cancellationToken = default)
        {
            var steps = TravelAffiliateSyncStep.Normalize(request.Steps);
            var countryIds = request.CountryIds?.Distinct().ToList() ?? new List<int>();
            var scope = request.TPCityId.HasValue ? TravelAffiliateSyncScope.City
                : countryIds.Count > 0 ? TravelAffiliateSyncScope.Country
                : TravelAffiliateSyncScope.All;

            var run = new TravelAffiliateSyncRun
            {
                JobName = request.JobName,
                TriggerSource = request.TriggerSource,
                TriggeredBy = request.TriggeredBy,
                TriggeredByName = request.TriggeredByName,
                Scope = scope,
                CountryIds = countryIds.Count > 0 ? string.Join(",", countryIds) : null,
                TPCityId = request.TPCityId,
                Steps = string.Join(",", steps),
                QueuedAt = DateTime.UtcNow,
                Status = TravelAffiliateSyncStatus.Queued,
                ProgressMessage = "Waiting for scheduler"
            };
            _context.TravelAffiliateSyncRuns.Add(run);
            await _context.SaveChangesWithoutAuditAsync(cancellationToken);
            return run;
        }

        #endregion

        #region Execute

        public async Task ExecuteRunAsync(Guid runId, string? fireInstanceId, CancellationToken cancellationToken = default)
        {
            var run = await _context.TravelAffiliateSyncRuns.FirstOrDefaultAsync(a => a.Id == runId, cancellationToken);
            if (run == null)
            {
                _logger.LogWarning("Travel Affiliate sync run {RunId} not found", runId);
                return;
            }
            if (run.Status != TravelAffiliateSyncStatus.Queued)
            {
                _logger.LogWarning("Travel Affiliate sync run {RunId} is {Status}, not Queued; skipped", runId, run.Status);
                return;
            }

            _run = run;
            _run.ProgressMessage = "Waiting for the previous sync to finish";
            await SaveRunAsync(cancellationToken);

            await RunLock.WaitAsync(cancellationToken);
            var stopwatch = Stopwatch.StartNew();
            try
            {
                await MarkInterruptedRunsAsync(cancellationToken);

                _run.Status = TravelAffiliateSyncStatus.Running;
                _run.StartedAt = DateTime.UtcNow;
                _run.MachineName = Environment.MachineName;
                _run.FireInstanceId = fireInstanceId;
                _run.ProgressMessage = "Starting";
                await SaveRunAsync(cancellationToken);

                await ExecuteStepsAsync(cancellationToken);

                _run.Status = _run.ErrorCount == 0
                    ? TravelAffiliateSyncStatus.Success
                    : HasSavedAnything() ? TravelAffiliateSyncStatus.PartialSuccess : TravelAffiliateSyncStatus.Failed;
                _run.ProgressMessage = "Completed";
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                _run.Status = TravelAffiliateSyncStatus.Cancelled;
                _run.ProgressMessage = "Cancelled (application shutting down)";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Travel Affiliate sync run {RunId} failed", runId);
                AddError($"Run aborted: {ex.Message}");
                _run.Status = TravelAffiliateSyncStatus.Failed;
                _run.ProgressMessage = "Aborted";
            }
            finally
            {
                stopwatch.Stop();
                _run.FinishedAt = DateTime.UtcNow;
                _run.DurationMs = stopwatch.ElapsedMilliseconds;
                _run.CurrentStep = null;
                try
                {
                    // never let a cancelled token prevent the final status from being written
                    await FlushItemsAsync(CancellationToken.None);
                    await SaveRunAsync(CancellationToken.None);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Could not save final state of Travel Affiliate sync run {RunId}", runId);
                }
                RunLock.Release();
            }
        }

        private async Task ExecuteStepsAsync(CancellationToken ct)
        {
            if (!await ResolveSupplierSettingsAsync(ct))
            {
                return;
            }

            var steps = _run.Steps.Split(',', StringSplitOptions.RemoveEmptyEntries).ToHashSet(StringComparer.OrdinalIgnoreCase);
            var countries = await GetCountriesAsync(ct);
            if (countries.Count == 0)
            {
                AddError("No country to sync. Enable Travel Affiliate on at least one country, or pass country ids.");
                return;
            }
            _run.CountryCodes = string.Join(",", countries.Select(c => c.Alpha2Code));
            await SaveRunAsync(ct);

            foreach (var country in countries)
            {
                ct.ThrowIfCancellationRequested();
                await SyncCountryAsync(country, steps, ct);
                _run.CountriesProcessed++;
                await SaveRunAsync(ct);
            }

            await CleanupAsync(ct);
        }

        private async Task SyncCountryAsync(Country country, HashSet<string> steps, CancellationToken ct)
        {
            List<(int TpCityId, string CityName, int CityId)> cities;

            if (steps.Contains(TravelAffiliateSyncStep.Cities))
            {
                SetProgress(TravelAffiliateSyncStep.Cities, $"{country.CountryName}: fetching cities");
                var synced = await SyncCitiesAsync(country, ct);
                if (synced == null)
                {
                    return; // failure already logged
                }
                cities = synced;
            }
            else
            {
                cities = await _context.City.AsNoTracking()
                    .Where(c => c.State.CountryId == country.Id && c.TravelAffiliatesId != null && c.TravelAffiliatesId > 0)
                    .Select(c => new ValueTuple<int, string, int>(c.TravelAffiliatesId!.Value, c.CityName, c.Id))
                    .ToListAsync(ct);
            }

            if (_run.TPCityId.HasValue)
            {
                cities = cities.Where(c => c.TpCityId == _run.TPCityId.Value).ToList();
            }

            var index = 0;
            foreach (var city in cities)
            {
                ct.ThrowIfCancellationRequested();
                index++;
                var prefix = $"{country.CountryName} - {city.CityName} ({index}/{cities.Count})";

                if (steps.Contains(TravelAffiliateSyncStep.HotelList))
                {
                    SetProgress(TravelAffiliateSyncStep.HotelList, $"{prefix}: hotel list");
                    var ok = await SyncHotelListAsync(country, city, ct);
                    if (!ok)
                    {
                        await EndCityAsync(ct);
                        continue; // keep the existing data for this city, do not price stale lists
                    }
                }

                var hotels = await _context.TravelAffiliateHotels.AsNoTracking()
                    .Where(h => h.TPCityId == city.TpCityId && h.IsActive && !h.IsDeleted)
                    .ToListAsync(ct);
                hotels = hotels.GroupBy(h => h.TpHotelId).Select(g => g.First()).ToList();

                if (hotels.Count > 0 && steps.Contains(TravelAffiliateSyncStep.Content))
                {
                    SetProgress(TravelAffiliateSyncStep.Content, $"{prefix}: content for {hotels.Count} hotels");
                    await SyncContentAsync(country, city, hotels, ct);
                }

                if (hotels.Count > 0 && steps.Contains(TravelAffiliateSyncStep.Price))
                {
                    SetProgress(TravelAffiliateSyncStep.Price, $"{prefix}: prices for {hotels.Count} hotels");
                    await SyncPricesAsync(country, city, hotels, ct);
                }

                await EndCityAsync(ct);
            }
        }

        #endregion

        #region Step 1 - Cities

        private async Task<List<(int TpCityId, string CityName, int CityId)>?> SyncCitiesAsync(Country country, CancellationToken ct)
        {
            var countryCode = country.Alpha2Code ?? string.Empty;
            var call = await PostAsync<CitiesResponse>(_settings.Endpoints.GetCities,
                new GetCitiesRequest { Token = _token, CountryCode = countryCode }, ct);

            if (call.Data == null || !call.Data.IsSuccess)
            {
                _run.CitiesFailed++;
                var message = call.Error ?? $"GetCities returned no data for {countryCode}";
                AddError($"{country.CountryName}: {message}");
                AddItem(TravelAffiliateSyncStep.Cities, "Failed", countryCode, message: message, httpStatus: call.Status, durationMs: call.DurationMs);
                await FlushItemsAsync(ct);
                return null;
            }

            var states = await _context.State.Where(s => s.CountryId == country.Id).ToListAsync(ct);
            var dbCities = await _context.City.Where(c => c.State.CountryId == country.Id).ToListAsync(ct);
            var result = new List<(City Entity, int TpCityId, string Name)>();

            foreach (var item in call.Data.Cities.Where(c => c.CityId > 0 && !string.IsNullOrWhiteSpace(c.CityName)))
            {
                _run.CitiesFetched++;
                var city = dbCities.FirstOrDefault(c => c.TravelAffiliatesId == item.CityId)
                           ?? dbCities.FirstOrDefault(c => c.CityName.Equals(item.CityName, StringComparison.OrdinalIgnoreCase)
                                                           && (c.TravelAffiliatesId == null || c.TravelAffiliatesId <= 0));
                string action;
                if (city == null)
                {
                    var state = ResolveState(country, states, item.State);
                    city = new City { CityName = Truncate(item.CityName, 100)!, State = state, TravelAffiliatesId = item.CityId };
                    if (state.Id > 0) city.StateId = state.Id;
                    _context.City.Add(city);
                    dbCities.Add(city);
                    _run.CitiesAdded++;
                    action = "Inserted";
                }
                else if (city.TravelAffiliatesId != item.CityId)
                {
                    city.TravelAffiliatesId = item.CityId;
                    _run.CitiesUpdated++;
                    action = "Updated";
                }
                else
                {
                    action = "Unchanged";
                }
                AddItem(TravelAffiliateSyncStep.Cities, action, country.Alpha2Code, item.CityId, item.CityName);
                result.Add((city, item.CityId, item.CityName));
            }

            await _context.SaveChangesWithoutAuditAsync(ct);
            await FlushItemsAsync(ct);
            var cities = result.Select(r => (r.TpCityId, r.Name, r.Entity.Id)).ToList();
            _context.ChangeTracker.Clear();
            return cities;
        }

        // new cities go under the state TP gives, else the country's first state, else a state named after the country
        private State ResolveState(Country country, List<State> states, string? stateName)
        {
            if (!string.IsNullOrWhiteSpace(stateName))
            {
                var named = states.FirstOrDefault(s => s.Name != null && s.Name.Equals(stateName, StringComparison.OrdinalIgnoreCase));
                if (named != null) return named;
            }
            var first = states.FirstOrDefault();
            if (first != null) return first;

            var created = new State { Name = country.CountryName, CountryId = country.Id };
            _context.State.Add(created);
            states.Add(created);
            return created;
        }

        #endregion

        #region Step 2 - Hotel list

        private async Task<bool> SyncHotelListAsync(Country country, (int TpCityId, string CityName, int CityId) city, CancellationToken ct)
        {
            var call = await PostAsync<TPGetHotelListByCityResponse>(_settings.Endpoints.GetHotels,
                new TPGetHotelListByCityRequest { Token = _token, CityId = city.TpCityId }, ct);

            if (call.Data == null || !call.Data.IsSuccess)
            {
                // TP answers "IsSuccess=false" / 204 for cities without hotels: not an error, but nothing to deactivate either
                var noHotels = call.Error == null;
                if (noHotels)
                {
                    AddItem(TravelAffiliateSyncStep.HotelList, "Skipped", country.Alpha2Code, city.TpCityId, city.CityName,
                        message: "No hotels returned for this city", httpStatus: call.Status, durationMs: call.DurationMs);
                    return true;
                }
                var message = call.Error ?? "GetHotels failed";
                AddError($"{country.CountryName} - {city.CityName}: {message}");
                AddItem(TravelAffiliateSyncStep.HotelList, "Failed", country.Alpha2Code, city.TpCityId, city.CityName,
                    message: message, httpStatus: call.Status, durationMs: call.DurationMs);
                return false;
            }

            var now = DateTime.UtcNow;
            var apiHotels = (call.Data.Hotels ?? Array.Empty<PrologueHotel>())
                .Where(h => !string.IsNullOrWhiteSpace(h.TpHotelId))
                .GroupBy(h => h.TpHotelId)
                .Select(g => g.First())
                .ToList();
            _run.HotelsFetched += apiHotels.Count;

            var existingInCity = await _context.TravelAffiliateHotels
                .Where(h => h.TPCityId == city.TpCityId && !h.IsDeleted)
                .ToListAsync(ct);

            // rows duplicated by the previous sync: keep one per hotel
            foreach (var dup in existingInCity.GroupBy(h => h.TpHotelId).SelectMany(g => g.OrderByDescending(h => h.LastSeenAt).Skip(1)))
            {
                dup.IsDeleted = true;
                dup.IsActive = false;
            }
            existingInCity = existingInCity.Where(h => !h.IsDeleted).ToList();

            // hotels may have moved city: look them up by id as well
            var known = existingInCity.GroupBy(h => h.TpHotelId).ToDictionary(g => g.Key, g => g.First());
            var missingIds = apiHotels.Select(h => h.TpHotelId).Where(id => !known.ContainsKey(id)).ToList();
            foreach (var chunk in missingIds.Chunk(500))
            {
                var moved = await _context.TravelAffiliateHotels.Where(h => chunk.Contains(h.TpHotelId) && !h.IsDeleted).ToListAsync(ct);
                foreach (var m in moved.GroupBy(h => h.TpHotelId)) known[m.Key] = m.First();
            }

            foreach (var api in apiHotels)
            {
                if (!known.TryGetValue(api.TpHotelId, out var hotel))
                {
                    hotel = new TravelAffiliateHotels { TpHotelId = api.TpHotelId };
                    _context.TravelAffiliateHotels.Add(hotel);
                    known[api.TpHotelId] = hotel;
                    Map(hotel, api, country, city, now);
                    _run.HotelsInserted++;
                    AddItem(TravelAffiliateSyncStep.HotelList, "Inserted", country.Alpha2Code, city.TpCityId, city.CityName, api.TpHotelId, api.HotelName);
                    continue;
                }

                var changed = hotel.HotelName != api.HotelName || hotel.TPCityId != city.TpCityId || hotel.CityId != city.CityId
                              || hotel.CountryId != country.Id || !hotel.IsActive;
                Map(hotel, api, country, city, now);
                if (changed)
                {
                    _run.HotelsUpdated++;
                    AddItem(TravelAffiliateSyncStep.HotelList, "Updated", country.Alpha2Code, city.TpCityId, city.CityName, api.TpHotelId, api.HotelName);
                }
                else
                {
                    AddItem(TravelAffiliateSyncStep.HotelList, "Unchanged", country.Alpha2Code, city.TpCityId, city.CityName, api.TpHotelId, api.HotelName);
                }
            }

            // hotels TP no longer returns for this city
            var returned = apiHotels.Select(h => h.TpHotelId).ToHashSet();
            var gone = existingInCity.Where(h => h.IsActive && !returned.Contains(h.TpHotelId)).ToList();
            foreach (var hotel in gone)
            {
                hotel.IsActive = false;
                _run.HotelsDeactivated++;
                AddItem(TravelAffiliateSyncStep.HotelList, "Deactivated", country.Alpha2Code, city.TpCityId, city.CityName, hotel.TpHotelId, hotel.HotelName,
                    message: "No longer returned by GetHotels");
            }
            if (gone.Count > 0)
            {
                var goneIds = gone.Select(h => h.TpHotelId).ToList();
                foreach (var chunk in goneIds.Chunk(500))
                {
                    await _context.TravelAffiliateHotelDetails.Where(d => chunk.Contains(d.TpHotelId))
                        .ExecuteUpdateAsync(s => s.SetProperty(d => d.IsActive, false), ct);
                }
            }

            await _context.SaveChangesWithoutAuditAsync(ct);
            await FlushItemsAsync(ct);
            _context.ChangeTracker.Clear();
            return true;
        }

        private static void Map(TravelAffiliateHotels hotel, PrologueHotel api, Country country, (int TpCityId, string CityName, int CityId) city, DateTime now)
        {
            hotel.HotelName = api.HotelName ?? hotel.HotelName ?? string.Empty;
            hotel.CountryId = country.Id;
            hotel.CountryName = country.CountryName;
            hotel.TPCountryCode = country.Alpha2Code;
            hotel.CityId = city.CityId;
            hotel.CityName = city.CityName;
            hotel.TPCityId = city.TpCityId;
            hotel.IsActive = true;
            hotel.LastSeenAt = now;
        }

        #endregion

        #region Step 3 - Content

        private async Task SyncContentAsync(Country country, (int TpCityId, string CityName, int CityId) city,
            List<TravelAffiliateHotels> hotels, CancellationToken ct)
        {
            var batchSize = Math.Clamp(_sync.ContentBatchSize, 1, 200);
            foreach (var batch in hotels.Chunk(batchSize))
            {
                ct.ThrowIfCancellationRequested();
                var ids = batch.Select(h => h.TpHotelId).ToArray();
                var call = await PostAsync<TPGetHotelsContentResponse>(_settings.Endpoints.GetHotelsContent,
                    new TPGetHotelsContentRequest { Token = _token, TpHotelIds = ids }, ct);

                if (call.Data == null || !call.Data.IsSuccess)
                {
                    var message = call.Error ?? call.Data?.Error?.Message ?? "GetHotelsContent failed";
                    AddError($"{country.CountryName} - {city.CityName}: content batch failed: {message}");
                    foreach (var h in batch)
                    {
                        _run.ContentFailed++;
                        AddItem(TravelAffiliateSyncStep.Content, "Failed", country.Alpha2Code, city.TpCityId, city.CityName, h.TpHotelId, h.HotelName,
                            message: message, httpStatus: call.Status, durationMs: call.DurationMs);
                    }
                    continue;
                }

                var contents = (call.Data.Hotels ?? new List<TPHotelContent>())
                    .Where(c => !string.IsNullOrWhiteSpace(c.TpHotelId))
                    .GroupBy(c => c.TpHotelId)
                    .ToDictionary(g => g.Key, g => g.First());
                var details = await LoadDetailsAsync(ids, ct);
                var now = DateTime.UtcNow;

                foreach (var hotel in batch)
                {
                    if (!contents.TryGetValue(hotel.TpHotelId, out var content))
                    {
                        _run.ContentFailed++;
                        AddItem(TravelAffiliateSyncStep.Content, "Failed", country.Alpha2Code, city.TpCityId, city.CityName, hotel.TpHotelId, hotel.HotelName,
                            message: "Hotel not returned by GetHotelsContent", httpStatus: call.Status);
                        continue;
                    }

                    var isNew = !details.TryGetValue(hotel.TpHotelId, out var detail);
                    detail ??= NewDetail(hotel);
                    if (isNew)
                    {
                        _context.TravelAffiliateHotelDetails.Add(detail);
                        details[hotel.TpHotelId] = detail;
                    }

                    var images = (content.HotelImages ?? new List<TPHotelContentImage>())
                        .Where(i => !string.IsNullOrWhiteSpace(i.Url))
                        .OrderByDescending(i => i.IsHeroImage == true)
                        .Select(i => new TravelPrologueHotelImage { URL = i.Url!, Title = null })
                        .ToList();

                    CopyLocation(detail, hotel);
                    detail.HotelName = !string.IsNullOrWhiteSpace(content.HotelName) ? content.HotelName! : hotel.HotelName;
                    detail.Description = content.Description;
                    detail.Address = content.Address?.Line;
                    detail.PostalCode = content.Address?.PostalCode;
                    detail.Telephone = content.Telephone;
                    detail.Latitude = ToDecimal(content.Latitude);
                    detail.Longitude = ToDecimal(content.Longitude);
                    detail.StarRating = content.StarRating?.ToString("0.#", System.Globalization.CultureInfo.InvariantCulture);
                    detail.ImagesJson = JsonSerializer.Serialize(images);
                    detail.RawContentJson = JsonSerializer.Serialize(content);
                    detail.ContentSyncedAt = now;
                    detail.LastSyncedDate = now;
                    detail.IsActive = true;

                    _run.ContentSaved++;
                    AddItem(TravelAffiliateSyncStep.Content, isNew ? "Inserted" : "Updated", country.Alpha2Code, city.TpCityId, city.CityName,
                        hotel.TpHotelId, detail.HotelName, message: $"{images.Count} images", durationMs: call.DurationMs);
                }

                await _context.SaveChangesWithoutAuditAsync(ct);
                await FlushItemsAsync(ct);
                _context.ChangeTracker.Clear();
            }
        }

        #endregion

        #region Step 4 - Prices

        private async Task SyncPricesAsync(Country country, (int TpCityId, string CityName, int CityId) city,
            List<TravelAffiliateHotels> hotels, CancellationToken ct)
        {
            var nights = Math.Max(1, _sync.PriceNights);
            var adults = Math.Clamp(_sync.PriceAdults, 1, 9);
            var checkIn = DateTime.UtcNow.Date.AddDays(Math.Max(1, _sync.PriceCheckInDaysAhead));
            var checkOut = checkIn.AddDays(nights);
            var batchSize = Math.Clamp(_sync.PriceBatchSize, 1, 25);
            var batches = hotels.Chunk(batchSize).ToList();

            // HTTP calls in parallel (bounded); database writes stay sequential on this context
            using var throttle = new SemaphoreSlim(Math.Max(1, _sync.MaxParallelRequests));
            var calls = batches.Select(async batch =>
            {
                await throttle.WaitAsync(ct);
                try
                {
                    var request = new TPGetHotelListRequest
                    {
                        Token = _token,
                        SubToken = string.IsNullOrEmpty(_settings.SubToken) ? null : _settings.SubToken,
                        TPHotelIds = batch.Select(h => h.TpHotelId).ToArray(),
                        CheckIn = checkIn.ToString("yyyy-MM-dd"),
                        CheckOut = checkOut.ToString("yyyy-MM-dd"),
                        RoomFormat = $"room1={adults},0",
                        Nationality = _sync.PriceNationality
                    };
                    return (Batch: batch, Call: await PostAsync<TPGetHotelListResponse>(_settings.Endpoints.GetHotelList, request, ct));
                }
                finally
                {
                    throttle.Release();
                }
            }).ToList();
            var results = await Task.WhenAll(calls);

            foreach (var (batch, call) in results)
            {
                var ids = batch.Select(h => h.TpHotelId).ToArray();
                var noContent = call.Status == (int)HttpStatusCode.NoContent;
                if (!noContent && (call.Data == null || (!call.Data.IsSuccess && call.Error != null)))
                {
                    var message = call.Error ?? "GetHotelList failed";
                    AddError($"{country.CountryName} - {city.CityName}: price batch failed: {message}");
                    foreach (var h in batch)
                    {
                        _run.PricesFailed++;
                        AddItem(TravelAffiliateSyncStep.Price, "Failed", country.Alpha2Code, city.TpCityId, city.CityName, h.TpHotelId, h.HotelName,
                            message: message, httpStatus: call.Status, durationMs: call.DurationMs);
                    }
                    continue;
                }

                var ratesByHotel = (call.Data?.Hotels ?? new List<TPHotelRate>())
                    .Where(r => !string.IsNullOrWhiteSpace(r.TPHotelID) && r.TotalCostInclusive > 0)
                    .GroupBy(r => r.TPHotelID)
                    .ToDictionary(g => g.Key, g => g.ToList());

                await using var transaction = await _context.Database.BeginTransactionAsync(ct);
                var details = await LoadDetailsAsync(ids, ct);
                await _context.TravelAffiliateHotelRoomPrices.Where(p => ids.Contains(p.TpHotelId)).ExecuteDeleteAsync(ct);
                var now = DateTime.UtcNow;

                foreach (var hotel in batch)
                {
                    if (!details.TryGetValue(hotel.TpHotelId, out var detail))
                    {
                        detail = NewDetail(hotel);
                        _context.TravelAffiliateHotelDetails.Add(detail);
                        details[hotel.TpHotelId] = detail;
                    }
                    CopyLocation(detail, hotel);
                    detail.PriceCheckIn = checkIn;
                    detail.PriceCheckOut = checkOut;
                    detail.PriceAdults = adults;
                    detail.PriceSyncedAt = now;
                    detail.LastSyncedDate = now;

                    if (!ratesByHotel.TryGetValue(hotel.TpHotelId, out var rates) || rates.Count == 0)
                    {
                        detail.MinPrice = null;
                        detail.PriceCurrency = null;
                        detail.MinPriceRoomName = null;
                        detail.PriceInfoJson = null;
                        _run.HotelsWithoutRates++;
                        AddItem(TravelAffiliateSyncStep.Price, "NoRates", country.Alpha2Code, city.TpCityId, city.CityName, hotel.TpHotelId, hotel.HotelName,
                            message: $"No rates for {checkIn:yyyy-MM-dd} ({nights} night, {adults} adults)", httpStatus: call.Status, durationMs: call.DurationMs);
                        continue;
                    }

                    // cheapest rate for each room type (room category + bed type)
                    var perRoomType = rates
                        .GroupBy(r => $"{(r.RoomId ?? r.RoomName ?? string.Empty).Trim().ToUpperInvariant()}|{(r.RoomTypeCode ?? r.RoomType ?? string.Empty).Trim().ToUpperInvariant()}")
                        .Select(g => g.OrderBy(r => r.TotalCostInclusive).First())
                        .OrderBy(r => r.TotalCostInclusive)
                        .ToList();

                    foreach (var rate in perRoomType)
                    {
                        _context.TravelAffiliateHotelRoomPrices.Add(new TravelAffiliateHotelRoomPrice
                        {
                            TpHotelId = hotel.TpHotelId,
                            RoomId = Truncate(rate.RoomId, 100),
                            RoomName = rate.RoomName,
                            RoomTypeCode = Truncate(rate.RoomTypeCode, 50),
                            RoomType = rate.RoomType,
                            RatePlanCode = Truncate(rate.RatePlanCode, 100),
                            RateCode = rate.RateCode,
                            IsBreakfastIncluded = rate.IsBreakfastIncluded,
                            OnRequest = rate.OnRequest,
                            FreeCancellationDateTime = rate.FreeCancellationDateTime,
                            Price = Math.Round(rate.TotalCostInclusive, 2),
                            Currency = Truncate(rate.Currency, 10),
                            CheckIn = checkIn,
                            CheckOut = checkOut,
                            Adults = adults,
                            Rooms = 1,
                            SyncRunId = _run.Id,
                            SyncedAt = now
                        });
                    }

                    var cheapest = perRoomType[0];
                    detail.MinPrice = Math.Round(cheapest.TotalCostInclusive / nights, 2); // per night
                    detail.PriceCurrency = cheapest.Currency;
                    detail.MinPriceRoomName = cheapest.RoomName;
                    detail.PriceInfoJson = JsonSerializer.Serialize(perRoomType);
                    if (string.IsNullOrEmpty(detail.StarRating) && cheapest.StarRating.HasValue)
                    {
                        detail.StarRating = cheapest.StarRating.Value.ToString("0.#", System.Globalization.CultureInfo.InvariantCulture);
                    }

                    _run.HotelsPriced++;
                    _run.PriceRowsSaved += perRoomType.Count;
                    AddItem(TravelAffiliateSyncStep.Price, "Saved", country.Alpha2Code, city.TpCityId, city.CityName, hotel.TpHotelId, hotel.HotelName,
                        message: $"{perRoomType.Count} room types, from {cheapest.Currency} {cheapest.TotalCostInclusive:0.00} ({cheapest.RoomName})",
                        httpStatus: call.Status, durationMs: call.DurationMs);
                }

                await _context.SaveChangesWithoutAuditAsync(ct);
                await transaction.CommitAsync(ct);
                await FlushItemsAsync(ct);
                _context.ChangeTracker.Clear();
            }
        }

        #endregion

        #region Cleanup / bookkeeping

        private async Task CleanupAsync(CancellationToken ct)
        {
            SetProgress(TravelAffiliateSyncStep.Cleanup, "Removing old run logs");
            var retention = Math.Max(1, _sync.RunItemRetentionDays);
            var cutoff = DateTime.UtcNow.AddDays(-retention);
            var deleted = await _context.TravelAffiliateSyncRunItems.Where(i => i.CreatedAt < cutoff).ExecuteDeleteAsync(ct);
            if (deleted > 0)
            {
                AddItem(TravelAffiliateSyncStep.Cleanup, "Deleted", message: $"{deleted} run log items older than {retention} days deleted");
            }
        }

        // runs left "Running" on this machine by a previous process (restart / crash) can never finish,
        // nor can runs that stayed "Queued" for a day (their job trigger was lost)
        private async Task MarkInterruptedRunsAsync(CancellationToken ct)
        {
            var machine = Environment.MachineName;
            var queuedCutoff = DateTime.UtcNow.AddDays(-1);
            var stale = await _context.TravelAffiliateSyncRuns
                .Where(r => r.Id != _run.Id &&
                            ((r.Status == TravelAffiliateSyncStatus.Running && r.MachineName == machine) ||
                             (r.Status == TravelAffiliateSyncStatus.Queued && r.QueuedAt < queuedCutoff)))
                .ToListAsync(ct);
            foreach (var r in stale)
            {
                r.Status = TravelAffiliateSyncStatus.Failed;
                r.FinishedAt ??= DateTime.UtcNow;
                r.ErrorSummary = (r.ErrorSummary + Environment.NewLine + (r.StartedAt.HasValue
                    ? "Interrupted: application stopped while the run was in progress."
                    : "Never started: the scheduler did not pick up this run.")).Trim();
                r.ErrorCount++;
            }
            if (stale.Count > 0)
            {
                await _context.SaveChangesWithoutAuditAsync(ct);
            }
        }

        private async Task<bool> ResolveSupplierSettingsAsync(CancellationToken ct)
        {
            var supplier = await _context.HotelSupplierSettings.AsNoTracking()
                .Where(s => s.IsActive && !s.IsDeleted && s.SupplierName.ToUpper() == TravelAffiliateSupplier)
                .FirstOrDefaultAsync(ct);

            _baseUrl = (string.IsNullOrWhiteSpace(supplier?.ApiEndpoint) ? _settings.BaseUrl : supplier!.ApiEndpoint).Trim();
            _token = (string.IsNullOrWhiteSpace(supplier?.ApiKey) ? _settings.Token : supplier!.ApiKey).Trim();
            if (!_baseUrl.EndsWith('/')) _baseUrl += "/";

            if (string.IsNullOrWhiteSpace(_token))
            {
                AddError("No Travel Affiliate API key: set it on the TRAVEL AFFILIATE supplier setting or TravelPrologueSettings.Token.");
                return false;
            }
            return true;
        }

        private async Task<List<Country>> GetCountriesAsync(CancellationToken ct)
        {
            var query = _context.Country.AsNoTracking().Where(c => c.Alpha2Code != null && c.Alpha2Code != "");
            if (_run.TPCityId.HasValue)
            {
                var tpCityId = _run.TPCityId.Value;
                query = query.Where(c => c.State!.Any(s => s.City!.Any(ci => ci.TravelAffiliatesId == tpCityId)));
            }
            else if (!string.IsNullOrEmpty(_run.CountryIds))
            {
                var ids = _run.CountryIds.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList();
                query = query.Where(c => ids.Contains(c.Id));
            }
            else
            {
                query = query.Where(c => c.EnableTravelAffiliate);
            }
            return await query.OrderBy(c => c.CountryName).ToListAsync(ct);
        }

        private async Task<Dictionary<string, TravelAffiliateHotelDetails>> LoadDetailsAsync(string[] ids, CancellationToken ct)
        {
            var rows = await _context.TravelAffiliateHotelDetails.Where(d => ids.Contains(d.TpHotelId) && !d.IsDeleted).ToListAsync(ct);
            var result = new Dictionary<string, TravelAffiliateHotelDetails>();
            foreach (var group in rows.GroupBy(d => d.TpHotelId))
            {
                var ordered = group.OrderByDescending(d => d.LastSyncedDate).ToList();
                result[group.Key] = ordered[0];
                // duplicates from the previous sync would be listed twice in search
                foreach (var dup in ordered.Skip(1))
                {
                    dup.IsDeleted = true;
                    dup.IsActive = false;
                }
            }
            return result;
        }

        private static TravelAffiliateHotelDetails NewDetail(TravelAffiliateHotels hotel) => new()
        {
            TpHotelId = hotel.TpHotelId,
            HotelName = hotel.HotelName,
            CityName = hotel.CityName,
            CountryName = hotel.CountryName,
            ImagesJson = "[]",
            LastSyncedDate = DateTime.UtcNow
        };

        private static void CopyLocation(TravelAffiliateHotelDetails detail, TravelAffiliateHotels hotel)
        {
            detail.CityId = hotel.CityId;
            detail.CityName = hotel.CityName;
            detail.TPCityId = hotel.TPCityId;
            detail.CountryId = hotel.CountryId;
            detail.CountryName = hotel.CountryName;
            detail.TPCountryCode = hotel.TPCountryCode;
            detail.IsActive = hotel.IsActive;
            if (string.IsNullOrWhiteSpace(detail.HotelName)) detail.HotelName = hotel.HotelName;
        }

        private async Task EndCityAsync(CancellationToken ct)
        {
            await FlushItemsAsync(ct);
            await SaveRunAsync(ct);
        }

        private void SetProgress(string step, string message)
        {
            _run.CurrentStep = step;
            _run.ProgressMessage = Truncate(message, 1000);
        }

        private bool HasSavedAnything() =>
            _run.CitiesAdded + _run.CitiesUpdated + _run.HotelsInserted + _run.HotelsUpdated + _run.ContentSaved + _run.HotelsPriced > 0;

        private void AddError(string message)
        {
            _run.ErrorCount++;
            if (_errors.Count < 200) _errors.Add(message);
            _run.ErrorSummary = string.Join(Environment.NewLine, _errors);
        }

        private void AddItem(string step, string action, string? countryCode = null, int? tpCityId = null, string? cityName = null,
            string? tpHotelId = null, string? hotelName = null, string? message = null, int? httpStatus = null, long? durationMs = null)
        {
            _pendingItems.Add(new TravelAffiliateSyncRunItem
            {
                SyncRunId = _run.Id,
                CreatedAt = DateTime.UtcNow,
                Step = step,
                Action = action,
                CountryCode = Truncate(countryCode, 10),
                TPCityId = tpCityId,
                CityName = Truncate(cityName, 200),
                TpHotelId = Truncate(tpHotelId, 100),
                HotelName = Truncate(hotelName, 300),
                Message = message,
                HttpStatus = httpStatus,
                DurationMs = durationMs.HasValue ? (int)Math.Min(durationMs.Value, int.MaxValue) : null
            });
        }

        private async Task FlushItemsAsync(CancellationToken ct)
        {
            if (_pendingItems.Count == 0) return;
            _context.TravelAffiliateSyncRunItems.AddRange(_pendingItems);
            await _context.SaveChangesWithoutAuditAsync(ct);
            foreach (var item in _pendingItems)
            {
                _context.Entry(item).State = EntityState.Detached;
            }
            _pendingItems.Clear();
        }

        private async Task SaveRunAsync(CancellationToken ct)
        {
            _run.ApiCalls = _apiCalls;
            _run.ApiFailures = _apiFailures;
            var entry = _context.Entry(_run);
            if (entry.State == EntityState.Detached)
            {
                _context.TravelAffiliateSyncRuns.Attach(_run);
                entry = _context.Entry(_run);
            }
            entry.State = EntityState.Modified;
            await _context.SaveChangesWithoutAuditAsync(ct);
            entry.State = EntityState.Detached;
        }

        #endregion

        #region HTTP

        private sealed record ApiResult<T>(T? Data, int? Status, long DurationMs, string? Error);

        private async Task<ApiResult<T>> PostAsync<T>(string endpoint, object body, CancellationToken ct) where T : class
        {
            var url = _baseUrl + endpoint.TrimStart('/');
            var json = JsonSerializer.Serialize(body, body.GetType(), JsonOptions);
            var attempts = Math.Max(0, _sync.MaxRetries) + 1;
            var stopwatch = Stopwatch.StartNew();
            int? status = null;
            string? error = null;

            for (var attempt = 1; attempt <= attempts; attempt++)
            {
                ct.ThrowIfCancellationRequested();
                Interlocked.Increment(ref _apiCalls);
                try
                {
                    var client = _httpClientFactory.CreateClient(nameof(TravelPrologueService));
                    using var content = new StringContent(json, Encoding.UTF8, "application/json");
                    using var response = await client.PostAsync(url, content, ct);
                    status = (int)response.StatusCode;
                    var responseBody = await response.Content.ReadAsStringAsync(ct);

                    if (response.StatusCode == HttpStatusCode.NoContent || string.IsNullOrWhiteSpace(responseBody))
                    {
                        return new ApiResult<T>(null, status, stopwatch.ElapsedMilliseconds, null);
                    }
                    if (response.IsSuccessStatusCode)
                    {
                        var data = JsonSerializer.Deserialize<T>(responseBody, JsonOptions);
                        var apiError = ReadApiError(responseBody);
                        return new ApiResult<T>(data, status, stopwatch.ElapsedMilliseconds, apiError);
                    }

                    error = $"HTTP {status} {response.ReasonPhrase}: {Truncate(responseBody, 500)}";
                    // client errors will not get better with a retry, except throttling
                    if (status is >= 400 and < 500 && status != 429) break;
                }
                catch (OperationCanceledException) when (ct.IsCancellationRequested)
                {
                    throw;
                }
                catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
                {
                    error = ex is TaskCanceledException ? "Timeout" : ex.Message;
                    if (ex is JsonException) break;
                }

                if (attempt < attempts)
                {
                    await Task.Delay(TimeSpan.FromSeconds(2 * attempt), ct);
                }
            }

            Interlocked.Increment(ref _apiFailures);
            _logger.LogWarning("Travel Prologue call {Endpoint} failed: {Error}", endpoint, error);
            return new ApiResult<T>(null, status, stopwatch.ElapsedMilliseconds, error ?? "Unknown error");
        }

        // TP returns { IsSuccess:false, Error:{ Message } } with HTTP 200 for business errors
        private static string? ReadApiError(string body)
        {
            try
            {
                using var doc = JsonDocument.Parse(body);
                if (doc.RootElement.ValueKind != JsonValueKind.Object) return null;
                if (doc.RootElement.TryGetProperty("IsSuccess", out var ok) && ok.ValueKind == JsonValueKind.False
                    && doc.RootElement.TryGetProperty("Error", out var err))
                {
                    if (err.ValueKind == JsonValueKind.Object && err.TryGetProperty("Message", out var msg) && msg.ValueKind == JsonValueKind.String)
                    {
                        var text = msg.GetString();
                        return string.IsNullOrWhiteSpace(text) ? null : text;
                    }
                    if (err.ValueKind == JsonValueKind.String) return err.GetString();
                }
            }
            catch (JsonException)
            {
            }
            return null;
        }

        #endregion

        private static decimal ToDecimal(double? value) =>
            value.HasValue && !double.IsNaN(value.Value) && Math.Abs(value.Value) <= 180 ? Math.Round((decimal)value.Value, 6) : 0;

        private static string? Truncate(string? value, int max) =>
            value == null || value.Length <= max ? value : value[..max];
    }
}
