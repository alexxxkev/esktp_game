using Checkers.Core.Boards;

namespace Checkers.Core.Moves;

public sealed class MoveChain : MoveBase
{
    private readonly IReadOnlyList<CaptureMove> _segments;
    private readonly Cell[] _capturedCells;

    public MoveChain(IReadOnlyList<CaptureMove> segments)
        : base(
            segments is { Count: > 0 } ? segments[0].From : throw new ArgumentException("Empty chain.", nameof(segments)),
            segments[^1].To)
    {
        for (var i = 1; i < segments.Count; i++)
        {
            if (segments[i].From != segments[i - 1].To)
                throw new ArgumentException(
                    $"Segment {i} starts at {segments[i].From}, previous ends at {segments[i - 1].To}.");
        }

        var captured = segments.Select(s => s.CapturedCell).ToList();
        if (captured.Distinct().Count() != captured.Count)
            throw new ArgumentException("Turkish strike: the same piece cannot be captured twice in one chain.");

        _segments = segments;
        _capturedCells = captured.ToArray();
    }

    public IReadOnlyList<CaptureMove> Segments => _segments;

    public override IReadOnlyList<Cell> CapturedCells => _capturedCells;
    
}