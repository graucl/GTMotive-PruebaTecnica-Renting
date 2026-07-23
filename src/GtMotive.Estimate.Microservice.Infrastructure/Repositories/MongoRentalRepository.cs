using System;
using System.Threading;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.Entities;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using MongoDB.Driver;

namespace GtMotive.Estimate.Microservice.Infrastructure.Repositories
{
    public class MongoRentalRepository : IRentalRepository
    {
        private readonly IMongoCollection<Rental> _rentals;

        public MongoRentalRepository(IMongoDatabase database)
        {
            ArgumentNullException.ThrowIfNull(database);
            _rentals = database.GetCollection<Rental>("rentals");
        }

        public async Task<Rental> GetActiveRentalByCustomerAsync(Guid customerId, CancellationToken cancellationToken)
        {
            return await _rentals
                .Find(x => x.CustomerId == customerId && x.ReturnDate == null)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<Rental> GetActiveRentalByVehicleAsync(Guid vehicleId, CancellationToken cancellationToken)
        {
            return await _rentals
                .Find(x => x.VehicleId == vehicleId && x.ReturnDate == null)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task AddAsync(Rental rental, CancellationToken cancellationToken)
        {
            await _rentals.InsertOneAsync(rental, cancellationToken: cancellationToken);
        }

        public async Task UpdateAsync(Rental rental, CancellationToken cancellationToken)
        {
            await _rentals.ReplaceOneAsync(
                x => x.Id == rental.Id,
                rental,
                cancellationToken: cancellationToken);
        }
    }
}
