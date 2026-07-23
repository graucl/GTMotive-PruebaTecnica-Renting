using System;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using GtMotive.Estimate.Microservice.Domain;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using GtMotive.Estimate.Microservice.Infrastructure.Interfaces;
using MediatR;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.ReturnVehicle
{
    /// <summary>
    /// Handler who processes the request to return a vehicle.
    /// </summary>
    public class ReturnVehicleHandler : IRequestHandler<ReturnVehicleRequest, ReturnVehicleResponse>
    {
        private readonly IRentalRepository _rentalRepository;
        private readonly IVehicleRepository _vehicleRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        /// <summary>
        /// Initializes a new instance of the <see cref="ReturnVehicleHandler"/> class.
        /// </summary>
        /// <param name="rentalRepository">Repository used to persist rental entities.</param>
        /// <param name="vehicleRepository">Repository used to persist vehicle entities.</param>
        /// <param name="unitOfWork">Unit of work for persisting changes.</param>
        /// <param name="mapper">AutoMapper instance for mapping entities to DTOs.</param>
        public ReturnVehicleHandler(IRentalRepository rentalRepository, IVehicleRepository vehicleRepository, IUnitOfWork unitOfWork, IMapper mapper)
        {
            _rentalRepository = rentalRepository ?? throw new ArgumentNullException(nameof(rentalRepository));
            _vehicleRepository = vehicleRepository ?? throw new ArgumentNullException(nameof(vehicleRepository));
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        /// <summary>
        /// Handles the request to return a vehicle.
        /// </summary>
        /// <param name="request">Request containing the vehicle identifier to return.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>A <see cref="ReturnVehicleResponse"/> containing return details.</returns>
        public async Task<ReturnVehicleResponse> Handle(ReturnVehicleRequest request, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request);

            var rental = await _rentalRepository.GetActiveRentalByVehicleAsync(request.VehicleId, cancellationToken);

            if (rental == null)
            {
                throw new DomainException($"No active rental found for vehicle '{request.VehicleId}'.");
            }

            var vehicle = await _vehicleRepository.GetByIdAsync(rental.VehicleId, cancellationToken);

            if (vehicle == null)
            {
                throw new DomainException($"Vehicle '{request.VehicleId}' was not found.");
            }

            rental.Close();

            vehicle.Return();

            await _rentalRepository.UpdateAsync(rental, cancellationToken);

            await _vehicleRepository.UpdateAsync(vehicle, cancellationToken);

            await _unitOfWork.Save();

            return _mapper.Map<ReturnVehicleResponse>(vehicle);
        }
    }
}
