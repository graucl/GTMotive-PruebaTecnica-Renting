using System;
using MediatR;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.ReturnVehicle
{
    /// <summary>
    /// Request for the vehicle return use case.
    /// </summary>
    public class ReturnVehicleRequest : IRequest<ReturnVehicleResponse>
    {
        /// <summary>
        /// Gets the identifier of the vehicle being returned.
        /// </summary>
        public Guid VehicleId { get; init; }
    }
}
