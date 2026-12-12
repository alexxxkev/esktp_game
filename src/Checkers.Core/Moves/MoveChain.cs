using Checkers.Core.Boards;

namespace Checkers.Core.Moves;

public sealed class MoveChain : IMove
{
    private readonly List<CaptureMove> _segments;

    public MoveChain(IEnumerable<CaptureMove> segments)
    {
        _segments = new List<CaptureMove>(segments);
        if (_segments.Count == 0) throw new ArgumentException("Empty chain.", nameof(segments));
    }

    public Cell From => _segments[0].From;
    public Cell To => _segments[^1].To;
    public IReadOnlyList<CaptureMove> Segments => _segments;
    public IReadOnlyList<Cell> CapturedCells => _segments.SelectMany(s => s.CapturedCells).ToList();
    
}