using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.Entities;
using GtMotive.Estimate.Microservice.Infrastructure.Interfaces;
using MongoDB.Driver;

namespace GtMotive.Estimate.Microservice.Infrastructure.Repositories
{
    public class MongoVehicleRepository : IVehicleRepository
    {
        private readonly IMongoCollection<Vehicle> _vehicles;

        public MongoVehicleRepository(IMongoDatabase database)
        {
            ArgumentNullException.ThrowIfNull(database);
            _vehicles = database.GetCollection<Vehicle>("vehicles");
        }

        public async Task AddAsync(Vehicle vehicle, CancellationToken cancellationToken)
        {
            await _vehicles.InsertOneAsync(vehicle, cancellationToken: cancellationToken);
        }

        public async Task UpdateAsync(Vehicle vehicle, CancellationToken cancellationToken)
        {
            await _vehicles.ReplaceOneAsync(
                x => x.Id == vehicle.Id,
                vehicle,
                cancellationToken: cancellationToken);
        }

        public async Task<Vehicle> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            return await _vehicles
                .Find(v => v.Id == id)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<Vehicle> GetByPlateAsync(string plate, CancellationToken cancellationToken)
        {
            return await _vehicles
                .Find(v => v.Plate == plate)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<IReadOnlyCollection<Vehicle>> GetAvailableAsync(CancellationToken cancellationToken)
        {
            return await _vehicles
                .Find(v => v.Status == Domain.Enums.VehicleStatus.Available)
                .ToListAsync(cancellationToken);
        }
    }
}
