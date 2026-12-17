using Checkers.Core.State;

namespace Checkers.Core.Boards;

public static class BoardExtensions
{
    public static int CountPieces(this IBoard board, Player owner) =>
        board.EnumeratePieces().Count(p => p.Piece.Owner == owner);

    public static IEnumerable<(Cell Cell, Piece Piece)> PiecesOf(this IBoard board, Player owner) =>
        board.EnumeratePieces().Where(p => p.Piece.Owner == owner);
}