using SharedKernel.Domain.Primitives;
using System.Text.Json.Serialization;

namespace Plant.Application.Plants.Commands.Add;

public sealed record AddPlantCommand : IRequest<Result>
{
    public string Name { get; set; } = string.Empty;
    public string ScientificName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid? MediaAssetId { get; set; }

    /// <summary>
    /// Resolved from the authenticated user or the upload session cookie by the host.
    /// </summary>
    [JsonIgnore]
    public Guid? UploaderId { get; set; }
}
