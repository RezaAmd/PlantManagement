using Microsoft.EntityFrameworkCore;
using Plant.Domain;
using SharedKernel.Application.Abstractions;

namespace Plant.Application.Abstractions;

public interface IPlantDbContext : IAppDbContext
{
    DbSet<PlantEntity> Plants { get; }
    DbSet<PlantObservationEntity> PlantObservations { get; }
}
