using System;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.CreateVehicle
{
    /// <summary>
    /// Response returned when creating a vehicle.
    /// Contains the identifying and basic data of the created vehicle.
    /// </summary>
    public class CreateVehicleResponse
    {
        /// <summary>Gets or sets the unique identifier of the vehicle.</summary>
        public Guid Id { get; set; }

        /// <summary>Gets or sets the brand.</summary>
        public string Brand { get; set; }

        /// <summary>Gets or sets the model.</summary>
        public string Model { get; set; }

        /// <summary>Gets or sets the plate.</summary>
        public string Plate { get; set; }

        /// <summary>Gets or sets the manufacturing date.</summary>
        public DateTime ManufacturingDate { get; set; }
    }
}
