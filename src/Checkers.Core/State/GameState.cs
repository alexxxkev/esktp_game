using Checkers.Core.Boards;

namespace Checkers.Core.State;

public sealed class GameState
{
    public GameState(IBoard board)
    {
        Board = board ?? throw new ArgumentNullException(nameof(board));
    }

    public IBoard Board { get; set; }
    public Player CurrentPlayer { get; set; } = Player.White;
    public GameStatus Status { get; set; } = GameStatus.NotStarted;
    public GameResult Result { get; set; } = GameResult.None;
    public int TurnNumber { get; set; }
}