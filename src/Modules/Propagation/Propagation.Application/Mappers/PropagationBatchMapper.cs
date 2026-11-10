using Production.Domain;

namespace Propagation.Application.Mappers;

[Mapper]
public partial class PropagationBatchMapper
{
    [MapperIgnoreSource(nameof(PropagationBatchEntity.Stages))]
    public partial PropagationBatchDto ToDto(PropagationBatchEntity entity);
}
