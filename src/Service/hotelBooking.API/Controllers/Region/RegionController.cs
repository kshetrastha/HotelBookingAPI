using hotelBooking.Application.Features.Region.Command.AddUpdateCity;
using hotelBooking.Application.Features.Region.Command.AddUpdateCountry;
using hotelBooking.Application.Features.Region.Command.AddUpdateState;
using hotelBooking.Application.Features.Region.Command.EnableCountryForTp;
using hotelBooking.Application.Features.Region.Queries.CityFromCountry;
using hotelBooking.Application.Features.Region.Queries.CityListFromIds;
using hotelBooking.Application.Features.Region.Queries.GetAllCountry;
using hotelBooking.Application.Features.Region.Queries.GetCityDropdown;
using hotelBooking.Application.Features.Region.Queries.GetCountries;
using hotelBooking.Application.Features.Region.Queries.GetCountriesDropdown;
using hotelBooking.Application.Features.Region.Queries.GetCountriesPaged;
using hotelBooking.Application.Features.Region.Queries.GetCountryState;
using hotelBooking.Application.Features.Region.Queries.GetCountyCities;
using hotelBooking.Application.Features.Region.Queries.GetStateDropdown;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.Region
{
    [Route("api/[controller]")]

    public class RegionController : BaseController
    {
        [HttpGet("GetCountriesDropdown")]
        public async Task<IActionResult> GetCountriesDropdown([FromQuery] GetCountriesDropdownQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpGet("CountriesList")]
        public async Task<IActionResult> CountriesList([FromQuery] GetCountriesQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpGet("GetAllCountryList")]
        public async Task<IActionResult> GetAllCountryList()
        {
            return Ok(await Mediator.Send(new GetAllCountriesDropdownQuery()));
        }

        [HttpGet("GetStateDropdown")]
        public async Task<IActionResult> GetStateDropdownList([FromQuery] GetStateDropdownQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpGet("GetCityDropdown")]
        public async Task<IActionResult> GetCityDropdownList([FromQuery] GetCityDropdownQuery query)
        {
            return Ok(await Mediator.Send(query));
        }        
        
        [HttpPost("CityListFromId")]
        public async Task<IActionResult> CityFromCountry([FromBody] CityListFromIdQuery query)
        {
            return Ok(await Mediator.Send(query));
        }        
        
        [HttpGet("CityFromCountry")]
        public async Task<IActionResult> CityFromCountryQuery([FromQuery] CityFromCountryQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpPost("GetAllCountries")]
        public async Task<IActionResult> GetAllCountries([FromBody] GetCountriesPagedQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpPost("GetAllCities")]
        public async Task<IActionResult> GetAllCities([FromBody] GetCountyCitiesQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpPost("GetAllStates")]
        public async Task<IActionResult> GetAllStates([FromBody] GetCountryStateQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpPost("AddUpdateCountry")]
        public async Task<IActionResult> AddUpdateCountry([FromBody] AddUpdateCountryCommand query)
        {
            return Ok(await Mediator.Send(query));
        }        
        
        [HttpPost("AddUpdateCity")]
        public async Task<IActionResult> AddUpdateCity([FromBody] AddUpdateCityCommand query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpPost("AddUpdateState")]
        public async Task<IActionResult> AddUpdateState([FromBody] AddUpdateStateCommand query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpPost("EnableCountryForTp")]
        public async Task<IActionResult> EnableCountryForTp([FromBody] EnableCountryForTpCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

    }
}
