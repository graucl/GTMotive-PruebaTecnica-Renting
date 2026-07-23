using System;
using MediatR;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.CreateVehicle
{
    /// <summary>
    /// Request to create a new vehicle.
    /// </summary>
    public class CreateVehicleRequest : IRequest<CreateVehicleResponse>
    {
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
