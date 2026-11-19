using Plant.Contract.PlantObservations.Models;
using Plant.Domain;
using Riok.Mapperly.Abstractions;

namespace Plant.Application.Plants.Mappers;

[Mapper]
public partial class PlantObservationMapper
{
    [MapperIgnoreSource(nameof(PlantObservationEntity.Plant))]
    public partial PlantObservationDto ToDto(PlantObservationEntity observation);
}
