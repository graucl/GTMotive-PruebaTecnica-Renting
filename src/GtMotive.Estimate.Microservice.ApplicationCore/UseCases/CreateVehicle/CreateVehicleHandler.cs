using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.CreateVehicle
{
    /// <summary>
    /// Handler who processes the request to create a vehicle.
    /// </summary>
    public class CreateVehicleHandler : IRequestHandler<CreateVehicleRequest, CreateVehicleResponse>
    {
        /// <summary>
        /// Handle the request to create a vehicle.
        /// </summary>
        /// <param name="request">Input data to create the vehicle.</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>Response with the data of the created vehicle.</returns>
        public Task<CreateVehicleResponse> Handle(CreateVehicleRequest request, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request);

            var response = new CreateVehicleResponse
            {
                Id = Guid.NewGuid(),
                Brand = request.Brand,
                Model = request.Model,
                Plate = request.Plate,
                ManufacturingDate = request.ManufacturingDate
            };

            return Task.FromResult(response);
        }
    }
}
