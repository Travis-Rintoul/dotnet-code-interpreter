namespace DotNetCodeInterpreter.Library.Shared;

public readonly struct Position
{
    public int Line { get; init; }
    public int Column { get; init; }
}