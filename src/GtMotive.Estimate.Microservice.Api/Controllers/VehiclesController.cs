using System;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.CreateVehicle;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.GetAvailableVehicles;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.RentVehicle;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.ReturnVehicle;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GtMotive.Estimate.Microservice.Api.Controllers
{
    /// <summary>
    /// Vehicles management endpoints.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class VehiclesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public VehiclesController(IMediator mediator)
        {
            _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        }

        /// <summary>
        /// Creates a new vehicle.
        /// </summary>
        /// <param name="request">Vehicle information.</param>
        /// <returns>The created vehicle.</returns>
        [HttpPost]
        [ProducesResponseType(typeof(CreateVehicleResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<CreateVehicleResponse>> CreateVehicle([FromBody] CreateVehicleRequest request)
        {
            var response = await _mediator.Send(request);

            return CreatedAtAction(nameof(GetVehicleById), new { id = response.Id }, response);
        }

        /// <summary>
        /// Gets a vehicle by id.
        /// </summary>
        /// <param name="id">Vehicle id.</param>
        /// <remarks>
        /// Placeholder endpoint used by CreatedAtAction().
        /// It will be implemented later.
        /// </remarks>
        /// <returns>The requested vehicle.</returns>
        [HttpGet("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetVehicleById(Guid id)
        {
            return id == Guid.Empty ? NotFound() : Ok();
        }

        /// <summary>
        /// Lists all available vehicles in the fleet.
        /// </summary>
        /// <returns>List of available vehicles.</returns>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAvailableVehicles()
        {
            var result = await _mediator.Send(new GetAvailableVehiclesRequest());
            return Ok(result);
        }

        [HttpPost("{vehicleId:guid}/rent")]
        public async Task<ActionResult<RentVehicleResponse>> RentVehicle(Guid vehicleId, [FromBody] RentVehicleRequest request)
        {
            ArgumentNullException.ThrowIfNull(request);
            var newRequest = new RentVehicleRequest
            {
                VehicleId = vehicleId,
                CustomerId = request.CustomerId
            };

            var result = await _mediator.Send(newRequest);
            return Ok(result);
        }

        [HttpPost("return")]
        public async Task<ActionResult<ReturnVehicleResponse>> ReturnVehicle([FromBody] ReturnVehicleRequest request)
        {
            ArgumentNullException.ThrowIfNull(request);
            var result = await _mediator.Send(request);
            return Ok(result);
        }
    }
}
