using AnyResults.Results;
using SharedKernel.Domain.Primitives;

namespace Media.Application.MediaAssets.Commands;

public sealed record AddMediaAssetCommand : IRequest<Result>
{
}
