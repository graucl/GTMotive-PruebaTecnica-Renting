using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.Entities;

namespace GtMotive.Estimate.Microservice.Domain.Interfaces
{
    /// <summary>
    /// Repository interface for persistence operations on <see cref="Rental"/>.
    /// </summary>
    public interface IRentalRepository
    {
        /// <summary>
        /// Gets the active rental associated with a customer.
        /// </summary>
        /// <param name="customerId">Identifier of the customer.</param>
        /// <param name="cancellationToken">Token to cancel the operation (optional).</param>
        /// <returns>A task that returns the active <see cref="Rental"/>, or <c>null</c> if not found.</returns>
        Task<Rental> GetActiveRentalByCustomerAsync(Guid customerId, CancellationToken cancellationToken);

        /// <summary>
        /// Gets the active rental associated with a vehicle.
        /// </summary>
        /// <param name="vehicleId">Identifier of the vehicle.</param>
        /// <param name="cancellationToken">Token to cancel the operation (optional).</param>
        /// <returns>A task that returns the active <see cref="Rental"/>, or <c>null</c> if not found.</returns>
        Task<Rental> GetActiveRentalByVehicleAsync(Guid vehicleId, CancellationToken cancellationToken);

        /// <summary>
        /// Adds a new rental.
        /// </summary>
        /// <param name="rental">Entity <see cref="Rental"/> to add.</param>
        /// <param name="cancellationToken">Token to cancel the operation (optional).</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        Task AddAsync(Rental rental, CancellationToken cancellationToken);

        /// <summary>
        /// Updates an existing rental.
        /// </summary>
        /// <param name="rental">Entity <see cref="Rental"/> to update.</param>
        /// <param name="cancellationToken">Token to cancel the operation (optional).</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        Task UpdateAsync(Rental rental, CancellationToken cancellationToken);
    }
}
