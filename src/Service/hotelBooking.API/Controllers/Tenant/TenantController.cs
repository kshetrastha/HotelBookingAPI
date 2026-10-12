using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.Tenant.Commands.CreateTenant;
using hotelBooking.Application.Features.Tenant.Commands.UpdateTenant;
using hotelBooking.Application.Features.Tenant.Queries.GetTenantById;
using hotelBooking.Application.Features.Tenant.Queries.GetTenantList;
using hotelBooking.Domain.Entities.Settings.DataTransferObject;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.Tenant
{
    // API/Controllers/TenantsController.cs
    [ApiController]
    [Route("api/[controller]")]
    public class TenantsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public TenantsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [ProducesResponseType(typeof(ResponseModel<TenantDto>), StatusCodes.Status201Created)]
        public async Task<IActionResult> Create([FromBody] CreateTenantCommand command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = result.Data?.Id }, result);
        }

        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(ResponseModel<TenantDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ResponseModel<TenantDto>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateTenantCommand command, CancellationToken cancellationToken)
        {
            if (id != command.Id)
                return BadRequest("Route id and body id must match.");

            var result = await _mediator.Send(command, cancellationToken);
            return result.Succeeded ? Ok(result) : NotFound(result);
        }

        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(ResponseModel<TenantDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ResponseModel<TenantDto>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetTenantByIdQuery(id), cancellationToken);
            return result.Succeeded ? Ok(result) : NotFound(result);
        }

        [HttpGet]
        [ProducesResponseType(typeof(ResponseModel<List<TenantDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetList(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetTenantListQuery(), cancellationToken);
            return Ok(result);
        }

    }
}
