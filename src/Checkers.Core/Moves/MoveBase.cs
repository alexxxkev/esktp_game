using Checkers.Core.Boards;

namespace Checkers.Core.Moves;

public abstract class MoveBase : IMove
{
    protected MoveBase(Cell from, Cell to)
    {
        From = from;
        To = to;
    }

    public Cell From { get; }
    public Cell To { get; }
    public abstract IReadOnlyList<Cell> CapturedCells { get;}
}