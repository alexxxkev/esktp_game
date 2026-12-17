using Checkers.Core.Boards;
using Checkers.Core.Moves;
using Checkers.Core.State;

namespace Checkers.Core.Rules;

public sealed class CheckersRuleEngine : IRuleEngine
{
    private static int ForwardDirection(Player owner)
    {
        if(owner == Player.White)
            return -1;
        if(owner == Player.Black)
            return 1;
        throw new ArgumentOutOfRangeException(nameof(owner));
    }

    private static bool IsPromotionRow(Cell cell, Player owner, int boardSize)
    {
        if(owner == Player.White)
            return cell.Row == 0;
        if(owner == Player.Black)
            return cell.Row == boardSize - 1;
        throw new ArgumentOutOfRangeException(nameof(owner));
    }

    private static readonly (int dRow, int dCol)[] AllDiagonals = { (-1,-1), (-1,1), (1,-1), (1,1) };

    private static IEnumerable<Cell> WalkDiagonal(Cell from, int dRow, int dCol, int boardSize)
    {
        Cell cell = from;
        while (true)
        {
            cell = new Cell(cell.Row + dRow, cell.Col + dCol);
            if(!cell.IsValid(boardSize))
                yield break;
            yield return cell;
        }
    }

    private static IEnumerable<SimpleMove> GenerateManSimpleMoves(IBoard board, Cell from, Player owner) //need for GetAvailableMoves
    {
        var dir = ForwardDirection(owner);
        Cell cellLeft = new Cell(from.Row + dir, from.Col - 1);
        Cell cellRight = new Cell(from.Row + dir, from.Col + 1);

        if(cellLeft.IsValid(board.Size) && board.GetPiece(cellLeft) is null)
            yield return new SimpleMove(from, cellLeft);

        if(cellRight.IsValid(board.Size) && board.GetPiece(cellRight) is null)
            yield return new SimpleMove(from, cellRight);
    }

    private static IEnumerable<SimpleMove> GenerateKingSimpleMoves(IBoard board, Cell from)
    {
        foreach (var (dRow, dCol) in AllDiagonals)
        {
            foreach (var cell in WalkDiagonal(from, dRow, dCol, board.Size))
            {
                if (board.GetPiece(cell) is not null) break;
                yield return new SimpleMove(from, cell);
            }
        }
    }

    private static IEnumerable<SimpleMove> GenerateSimpleMovesForPiece(IBoard board, Cell from, CheckersPiece piece)
    {
        if (piece.IsKing) 
            return GenerateKingSimpleMoves(board, from);
        return GenerateManSimpleMoves(board, from, piece.Owner);
    }

    public IReadOnlyList<IMove> GetAvailableMoves(IBoard board, Player player) =>
        //todo: implement for russian checkers (mandatory captures, chains, king moves)
        Array.Empty<IMove>();

    public bool IsMoveValid(IBoard board, Player player, IMove move, out string? reason)
    {
        //todo: implement for russian checkers
        reason = "Not implemented yet";
        return false;
    }

    public void ApplyMove(IBoard board, IMove move)
    {
        //todo: implement for russian checkers
        throw new NotImplementedException();
    }

    public GameResult EvaluateResult(IBoard board, Player playerToMove) =>
        //todo: implement for russian checkers
        GameResult.None;

}