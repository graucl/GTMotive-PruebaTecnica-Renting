using System;

namespace GtMotive.Estimate.Microservice.Domain.Entities
{
    /// <summary>
    /// Represents a vehicle rental.
    /// </summary>
    public class Rental
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Rental"/> class.
        /// </summary>
        /// <param name="id">The unique identifier of the rental.</param>
        /// <param name="vehicleId">The identifier of the rented vehicle.</param>
        /// <param name="customerId">The identifier of the customer.</param>
        /// <param name="rentDate">The start date of the rental.</param>
        public Rental(Guid id, Guid vehicleId, string customerId, DateTime rentDate)
        {
            Id = id;
            VehicleId = vehicleId;
            CustomerId = customerId;
            RentDate = rentDate;
        }

        /// <summary>Gets the unique identifier of the rental.</summary>
        public Guid Id { get; internal set; }

        /// <summary>Gets the vehicle identifier.</summary>
        public Guid VehicleId { get; internal set; }

        /// <summary>Gets the customer identifier.</summary>
        public string CustomerId { get; internal set; }

        /// <summary>Gets the start date.</summary>
        public DateTime RentDate { get; internal set; }

        /// <summary>Gets the end date of the rental.</summary>
        public DateTime? ReturnDate { get; internal set; }

        /// <summary>Close the rental by setting the return date to the current time (UTC) if it was not set.</summary>
        public void Close()
        {
            if (!ReturnDate.HasValue)
            {
                ReturnDate = DateTime.UtcNow;
            }
        }
    }
}
