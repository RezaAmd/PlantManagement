using Plant.Contract.Plants.Models;
using Plant.Domain;
using Riok.Mapperly.Abstractions;

namespace Plant.Application.Plants.Mappers;

[Mapper]
public partial class PlantMapper
{
    [MapperIgnoreSource(nameof(PlantEntity.Observations))]
    [MapperIgnoreTarget(nameof(PlantDto.Image))]
    public partial PlantDto ToDto(PlantEntity plant);
}
