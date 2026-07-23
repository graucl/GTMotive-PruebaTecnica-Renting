using System;
using MediatR;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.RentVehicle
{
    /// <summary>
    /// Request for the rent vehicle use case.
    /// </summary>
    public class RentVehicleRequest : IRequest<RentVehicleResponse>
    {
        /// <summary>
        /// Gets the unique identifier of the vehicle to be rented.
        /// </summary>
        public Guid VehicleId { get; init; }

        /// <summary>
        /// Gets the unique identifier of the customer renting the vehicle.
        /// </summary>
        public Guid CustomerId { get; init; }
    }
}
