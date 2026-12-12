namespace Checkers.Core.Boards;

public readonly record struct Cell(int Row, int Col)
{
    public override string ToString() => $"({Row},{Col})";
}