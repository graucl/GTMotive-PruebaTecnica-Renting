using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.Entities;

namespace GtMotive.Estimate.Microservice.Infrastructure.Interfaces
{
    /// <summary>
    /// Repository interface for persistence operations on <see cref="Vehicle"/>.
    /// </summary>
    public interface IVehicleRepository
    {
        /// <summary>
        /// Adds a vehicle asynchronously.
        /// </summary>
        /// <param name="vehicle">Instance of <see cref="Vehicle"/> to add.</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        Task AddAsync(Vehicle vehicle, CancellationToken cancellationToken);

        /// <summary>
        /// Updates a vehicle asynchronously.
        /// </summary>
        /// <param name="vehicle">Instance of <see cref="Vehicle"/> to update.</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        Task UpdateAsync(Vehicle vehicle, CancellationToken cancellationToken);

        /// <summary>
        /// Gets a vehicle by its identifier asynchronously.
        /// </summary>
        /// <param name="id">Identifier of the vehicle.</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>The vehicle if it exists, or <c>null</c> if not found.</returns>
        Task<Vehicle> GetByIdAsync(Guid id, CancellationToken cancellationToken);

        /// <summary>
        /// Gets a vehicle by its license plate asynchronously.
        /// </summary>
        /// <param name="plate">License plate of the vehicle.</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>The vehicle if it exists, or <c>null</c> if not found.</returns>
        Task<Vehicle> GetByPlateAsync(string plate, CancellationToken cancellationToken);

        /// <summary>
        /// Gets the collection of available vehicles asynchronously.
        /// </summary>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>Collection of available vehicles.</returns>
        Task<IReadOnlyCollection<Vehicle>> GetAvailableAsync(CancellationToken cancellationToken);
    }
}
