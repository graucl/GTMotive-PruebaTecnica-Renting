using System;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.ReturnVehicle
{
    /// <summary>
    /// Response for the vehicle return use case.
    /// </summary>
    public class ReturnVehicleResponse
    {
        /// <summary>
        /// Gets or sets the identifier of the vehicle.
        /// </summary>
        public Guid VehicleId { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the customer returning the vehicle.
        /// </summary>
        public Guid CustomerId { get; set; }

        /// <summary>
        /// Gets or sets the date and time of the return.
        /// </summary>
        public DateTime ReturnDate { get; set; }

        /// <summary>
        /// Gets or sets the resulting status of the return.
        /// </summary>
        public string Status { get; set; }
    }
}
