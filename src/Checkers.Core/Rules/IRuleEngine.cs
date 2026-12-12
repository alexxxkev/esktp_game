using Checkers.Core.Boards;
using Checkers.Core.Moves;
using Checkers.Core.State;

namespace Checkers.Core.Rules;

public interface IRuleEngine
{
    IReadOnlyList<IMove> GetAvailableMoves(IBoard board, Player player);
    bool IsMoveValid(IBoard board, Player player, IMove move, out string? reason);
    void ApplyMove(IBoard board, IMove move);
    GameResult EvaluateResult(IBoard board, Player playerToMove);
}