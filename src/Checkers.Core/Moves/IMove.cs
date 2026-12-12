using Checkers.Core.Boards;

namespace Checkers.Core.Moves;

public interface IMove
{
    Cell From { get; }
    Cell To { get; }
    IReadOnlyList<Cell> CapturedCells { get; }
}