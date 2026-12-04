using hotelBooking.Application.Features.TravelPrologue.Sync;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.Common
{
    /// <summary>Travel Affiliate (Travel Prologue) hotel sync: start runs and read the run history / run logs.</summary>
    [Authorize]
    public class TravelAffiliateSyncController : BaseController
    {
        /// <summary>Sync all countries enabled for Travel Affiliate (cities, hotels, content, prices unless Steps says otherwise).</summary>
        [HttpPost("All")]
        public async Task<IActionResult> SyncAll([FromBody] StartTravelAffiliateSyncCommand? command)
        {
            command ??= new StartTravelAffiliateSyncCommand();
            command.CountryIds = new List<int>();
            command.TPCityId = null;
            return Ok(await Mediator.Send(command));
        }

        /// <summary>Sync the given countries (Region.Country ids), whether or not they are enabled.</summary>
        [HttpPost("Country")]
        public async Task<IActionResult> SyncCountry([FromBody] StartTravelAffiliateSyncCommand command)
        {
            if (command.CountryIds == null || command.CountryIds.Count == 0)
            {
                return BadRequest("CountryIds is required");
            }
            command.TPCityId = null;
            return Ok(await Mediator.Send(command));
        }

        /// <summary>Sync one Travel Prologue city (Region.City.TravelAffiliatesId).</summary>
        [HttpPost("City")]
        public async Task<IActionResult> SyncCity([FromBody] StartTravelAffiliateSyncCommand command)
        {
            if (!command.TPCityId.HasValue)
            {
                return BadRequest("TPCityId is required");
            }
            command.CountryIds = new List<int>();
            return Ok(await Mediator.Send(command));
        }

        [HttpGet("Runs")]
        public async Task<IActionResult> GetRuns([FromQuery] GetTravelAffiliateSyncRunsQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpGet("Runs/{id:guid}")]
        public async Task<IActionResult> GetRun(Guid id)
        {
            return Ok(await Mediator.Send(new GetTravelAffiliateSyncRunQuery { Id = id }));
        }

        [HttpGet("Runs/{id:guid}/Items")]
        public async Task<IActionResult> GetRunItems(Guid id, [FromQuery] GetTravelAffiliateSyncRunItemsQuery query)
        {
            query.RunId = id;
            return Ok(await Mediator.Send(query));
        }
    }
}
