using System;
using GtMotive.Estimate.Microservice.Domain.Enums;

namespace GtMotive.Estimate.Microservice.Domain.Entities
{
    /// <summary>
    /// Represents a vehicle with basic data (make, model, registration, date of manufacture and availability)..
    /// </summary>
    public class Vehicle
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Vehicle"/> class.
        /// </summary>
        /// <param name="id">Unique identifier of the vehicle.</param>
        /// <param name="brand">Brand.</param>
        /// <param name="model">Model.</param>
        /// <param name="plate">Plate.</param>
        /// <param name="manufacturingDate">Manufacturing date.</param>
        public Vehicle(Guid id, string brand, string model, string plate, DateTime manufacturingDate)
        {
            if (ManufacturingDate.Year < DateTime.Today.AddYears(-5).Year)
            {
                throw new DomainException("Vehicle older than five years.");
            }

            Id = id;
            Brand = brand;
            Model = model;
            Plate = plate;
            ManufacturingDate = manufacturingDate;
            Status = VehicleStatus.Available;
        }

        /// <summary>Gets the unique identifier of the vehicle.</summary>
        public Guid Id { get; internal set; }

        /// <summary>Gets the brand.</summary>
        public string Brand { get; internal set; }

        /// <summary>Gets the model.</summary>
        public string Model { get; internal set; }

        /// <summary>Gets the plate.</summary>
        public string Plate { get; internal set; }

        /// <summary>Gets the manufacturing date.</summary>
        public DateTime ManufacturingDate { get; internal set; }

        /// <summary>Gets a value indicating whether the vehicle is available for rental.</summary>
        public VehicleStatus Status { get; internal set; }
    }
}
