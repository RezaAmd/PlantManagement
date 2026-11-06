namespace SharedKernel.Domain.Primitives;

public interface IRequest<TResponse> { }

public interface IRequest : IRequest<Unit> { }

public readonly struct Unit : IEquatable<Unit>
{
    public static readonly Unit Value = new();
    public static Task<Unit> Task => System.Threading.Tasks.Task.FromResult(Value);

    public override int GetHashCode() => 0;
    public override bool Equals(object? obj) => obj is Unit;
    public bool Equals(Unit other) => true;
    public static bool operator ==(Unit first, Unit second) => true;
    public static bool operator !=(Unit first, Unit second) => false;
}