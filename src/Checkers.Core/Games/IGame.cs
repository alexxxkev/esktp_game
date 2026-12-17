using Checkers.Core.Boards;
using Checkers.Core.Moves;
using Checkers.Core.State;

namespace Checkers.Core.Games;

public interface IGame
{
    GameType Type { get; }
    GameState State { get; }

    GameStatus Status { get; }
    Player CurrentPlayer { get; }
    IBoard Board { get; }
    GameResult Result { get; }

    event EventHandler? StateChanged;

    void Start();
    IReadOnlyList<IMove> GetAvailableMoves();
    bool TryMakeMove(IMove move, out string? error);
}