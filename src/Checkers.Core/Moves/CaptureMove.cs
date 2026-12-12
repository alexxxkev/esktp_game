using Checkers.Core.Boards;

namespace Checkers.Core.Moves;

public sealed class CaptureMove : MoveBase
{
    private readonly List<Cell> _captures;

    public CaptureMove(Cell from, Cell to, params Cell[] captures) : base(from, to)
    {
        if (captures.Length == 0)
            throw new ArgumentException("CaptureMove must capture at least one piece.", nameof(captures));
            _captures = new List<Cell>(captures);
    }

    public override IReadOnlyList<Cell> CapturedCells => _captures;
}