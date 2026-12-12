using Checkers.Core.Boards;
using Checkers.Core.Moves;
using Checkers.Core.Rules;
using Checkers.Core.State;

namespace Checkers.Core.Rules;

public sealed class CheckersRuleEngine : IRuleEngine
{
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