using AutoMapper;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.CreateVehicle;
using GtMotive.Estimate.Microservice.Domain.Entities;

namespace GtMotive.Estimate.Microservice.ApplicationCore.Mappings
{
    /// <summary>
    /// AutoMapper profile for Vehicle mappings.
    /// </summary>
    public class VehicleProfile : Profile
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="VehicleProfile"/> class.
        /// </summary>
        public VehicleProfile()
        {
            CreateMap<Vehicle, CreateVehicleResponse>();
        }
    }
}
