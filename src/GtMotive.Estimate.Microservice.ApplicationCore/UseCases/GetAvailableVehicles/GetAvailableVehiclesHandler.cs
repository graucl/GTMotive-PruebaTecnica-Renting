using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using GtMotive.Estimate.Microservice.Domain.Entities;
using GtMotive.Estimate.Microservice.Infrastructure.Interfaces;
using MediatR;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.GetAvailableVehicles
{
    /// <summary>
    /// Returns all available vehicles.
    /// </summary>
    public class GetAvailableVehiclesHandler : IRequestHandler<GetAvailableVehiclesRequest, IEnumerable<Vehicle>>
    {
        private readonly IVehicleRepository _vehicleRepository;
        private readonly IMapper _mapper;

        /// <summary>
        /// Initializes a new instance of the <see cref="GetAvailableVehiclesHandler"/> class.
        /// </summary>
        /// <param name="vehicleRepository">Vehicle repository.</param>
        /// <param name="mapper">AutoMapper instance.</param>
        public GetAvailableVehiclesHandler(
            IVehicleRepository vehicleRepository,
            IMapper mapper)
        {
            _vehicleRepository = vehicleRepository;
            _mapper = mapper;
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<Vehicle>> Handle(GetAvailableVehiclesRequest request, CancellationToken cancellationToken)
        {
            var vehicles = await _vehicleRepository.GetAvailableAsync(cancellationToken);

            return _mapper.Map<IEnumerable<Vehicle>>(vehicles);
        }
    }
}
