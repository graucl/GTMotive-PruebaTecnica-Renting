using System;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using GtMotive.Estimate.Microservice.Domain.Entities;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using GtMotive.Estimate.Microservice.Infrastructure.Interfaces;
using MediatR;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.CreateVehicle
{
    /// <summary>
    /// Handler who processes the request to create a vehicle.
    /// </summary>
    public class CreateVehicleHandler : IRequestHandler<CreateVehicleRequest, CreateVehicleResponse>
    {
        private readonly IVehicleRepository _vehicleRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateVehicleHandler"/> class.
        /// </summary>
        /// <param name="vehicleRepository">Repository used to persist vehicle entities.</param>
        /// <param name="unitOfWork">Unit of work to manage database transactions.</param>
        /// <param name="mapper">Mapper used to map entities to DTOs.</param>
        public CreateVehicleHandler(IVehicleRepository vehicleRepository, IUnitOfWork unitOfWork, IMapper mapper)
        {
            _vehicleRepository = vehicleRepository ?? throw new ArgumentNullException(nameof(vehicleRepository));
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        /// <summary>
        /// Handle the request to create a vehicle.
        /// </summary>
        /// <param name="request">Input data to create the vehicle.</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>Response with the data of the created vehicle.</returns>
        public async Task<CreateVehicleResponse> Handle(CreateVehicleRequest request, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request);

            // Check if the plate already exists
            var existingVehicle = await _vehicleRepository.GetByPlateAsync(
                request.Plate,
                cancellationToken);

            if (existingVehicle is not null)
            {
                throw new InvalidOperationException(
                    $"A vehicle with plate '{request.Plate}' already exists.");
            }

            var vehicle = new Vehicle(
                Guid.NewGuid(),
                request.Brand,
                request.Model,
                request.Plate,
                request.ManufacturingDate);

            await _vehicleRepository.AddAsync(vehicle, cancellationToken);
            await _unitOfWork.Save();

            return _mapper.Map<CreateVehicleResponse>(vehicle);
        }
    }
}
