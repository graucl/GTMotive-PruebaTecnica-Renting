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
            if (id == Guid.Empty)
            {
                throw new ArgumentException("Vehicle id cannot be empty.", nameof(id));
            }

            if (string.IsNullOrWhiteSpace(brand))
            {
                throw new ArgumentException("Brand is required.", nameof(brand));
            }

            if (string.IsNullOrWhiteSpace(model))
            {
                throw new ArgumentException("Model is required.", nameof(model));
            }

            if (string.IsNullOrWhiteSpace(plate))
            {
                throw new ArgumentException("Plate is required.", nameof(plate));
            }

            if (manufacturingDate.Date < DateTime.Today.AddYears(-5).Date)
            {
                throw new DomainException("Vehicle older than five years.");
            }

            Id = id;
            Brand = brand;
            Model = model;
            Plate = plate.ToUpperInvariant();
            ManufacturingDate = manufacturingDate.Date;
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

        /// <summary>
        /// Rent the vehicle.
        /// </summary>
        /// <exception cref="DomainException">Thrown if the vehicle is already rented.</exception>
        public void Rent()
        {
            if (Status == VehicleStatus.Rented)
            {
                throw new DomainException("Vehicle is already rented.");
            }

            Status = VehicleStatus.Rented;
        }

        /// <summary>
        /// Return the vehicle (makes it available).
        /// </summary>
        /// <exception cref="DomainException">Thrown if the vehicle is already available.</exception>
        public void Return()
        {
            if (Status == VehicleStatus.Available)
            {
                throw new DomainException("Vehicle is already available.");
            }

            Status = VehicleStatus.Available;
        }
    }
}
