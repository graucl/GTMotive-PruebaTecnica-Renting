using System;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using GtMotive.Estimate.Microservice.Domain;
using GtMotive.Estimate.Microservice.Domain.Entities;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using GtMotive.Estimate.Microservice.Infrastructure.Interfaces;
using MediatR;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.RentVehicle
{
    /// <summary>
    /// Handler who processes the request to rent a vehicle.
    /// </summary>
    public class RentVehicleHandler : IRequestHandler<RentVehicleRequest, RentVehicleResponse>
    {
        private readonly IRentalRepository _rentalRepository;
        private readonly IVehicleRepository _vehicleRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        /// <summary>
        /// Initializes a new instance of the <see cref="RentVehicleHandler"/> class.
        /// </summary>
        /// <param name="rentalRepository">Repository used to persist rental entities.</param>
        /// <param name="vehicleRepository">Repository used to persist vehicle entities.</param>
        /// <param name="unitOfWork">Unit of work for persisting changes.</param>
        /// <param name="mapper">AutoMapper instance for mapping entities to DTOs.</param>
        public RentVehicleHandler(IRentalRepository rentalRepository, IVehicleRepository vehicleRepository, IUnitOfWork unitOfWork, IMapper mapper)
        {
            _rentalRepository = rentalRepository ?? throw new ArgumentNullException(nameof(rentalRepository));
            _vehicleRepository = vehicleRepository ?? throw new ArgumentNullException(nameof(vehicleRepository));
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        /// <summary>
        /// Handles the request to rent a vehicle.
        /// </summary>
        /// <param name="request">The request containing VehicleId and CustomerId.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The response with the rental details.</returns>
        public async Task<RentVehicleResponse> Handle(RentVehicleRequest request, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request);
            var vehicle = await _vehicleRepository.GetByIdAsync(request.VehicleId, cancellationToken);

            if (vehicle == null)
            {
                throw new DomainException($"Vehicle '{request.VehicleId}' was not found.");
            }

            var activeRental = await _rentalRepository
                .GetActiveRentalByCustomerAsync(
                    request.CustomerId,
                    cancellationToken);

            if (activeRental is not null)
            {
                throw new DomainException($"Customer '{request.CustomerId}' already has an active rental.");
            }

            vehicle.Rent();

            var rental = new Rental(
                Guid.NewGuid(),
                vehicle.Id,
                request.CustomerId,
                DateTime.UtcNow);

            await _vehicleRepository.UpdateAsync(vehicle, cancellationToken);

            await _rentalRepository.AddAsync(rental, cancellationToken);

            await _unitOfWork.Save();

            return _mapper.Map<RentVehicleResponse>(vehicle);
        }
    }
}
