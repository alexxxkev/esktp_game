using Checkers.Core.Boards;

namespace Checkers.Core.Moves;

public sealed class CaptureMove : MoveBase
{
    private readonly Cell[] _capturedCells;

    public CaptureMove(Cell from, Cell capturedCell, Cell to) : base(from, to)
    {
        if (from == to)
            throw new ArgumentException("From and To must differ.");
        if (from == capturedCell || capturedCell == to)
            throw new ArgumentException("CapturedCell must be distinct from From and To.");
        if (!from.IsOnSameDiagonalAs(capturedCell) || !capturedCell.IsOnSameDiagonalAs(to))
            throw new ArgumentException("From, CapturedCell and To must be on the same diagonal.");

        CapturedCell = capturedCell;
        _capturedCells = new[] { capturedCell };
    }

    public Cell CapturedCell { get; }

    public override IReadOnlyList<Cell> CapturedCells => _capturedCells;
}