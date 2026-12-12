using Checkers.Core.Boards;

namespace Checkers.Core.Moves;

public sealed class SimpleMove : MoveBase
{
    private static readonly Cell[] NoCaptures = Array.Empty<Cell>();

    public SimpleMove(Cell from, Cell to) : base(from, to) { }

    public override IReadOnlyList<Cell> CapturedCells => NoCaptures;
}