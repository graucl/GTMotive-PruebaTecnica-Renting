using System.Collections.Generic;
using GtMotive.Estimate.Microservice.Domain.Entities;
using MediatR;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.GetAvailableVehicles
{
    /// <summary>
    /// Request to retrieve all available vehicles.
    /// </summary>
    public class GetAvailableVehiclesRequest : IRequest<IEnumerable<Vehicle>>
    {
    }
}
