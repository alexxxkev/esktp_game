using Checkers.Core.Boards;
using Checkers.Core.Moves;
using Checkers.Core.Rules;
using Checkers.Core.State;

namespace Checkers.Core.Games;

public abstract class GameBase : IGame
{
    protected GameBase(IBoard board, IRuleEngine rules)
    {
        State = new GameState(board ?? throw new ArgumentNullException(nameof(board)));
        Rules = rules ?? throw new ArgumentNullException(nameof(rules));
    }

    protected IRuleEngine Rules { get; }
    public GameState State { get; }

    public abstract GameType Type { get; }

    public GameStatus Status => State.Status;
    public Player CurrentPlayer => State.CurrentPlayer;
    public IBoard Board => State.Board;
    public GameResult Result => State.Result;

    public event EventHandler? StateChanged;

    public virtual void Start()
    {
        SetupInitialPosition(State.Board);
        State.Status = GameStatus.InProgress;
        State.CurrentPlayer = Player.White;
        State.Result = GameResult.None;
        State.TurnNumber = 0;
        RaiseStateChanged();
    }

    protected abstract void SetupInitialPosition(IBoard board);

    public IReadOnlyList<IMove> GetAvailableMoves() =>
        State.Status == GameStatus.InProgress
            ? Rules.GetAvailableMoves(State.Board, State.CurrentPlayer)
            : Array.Empty<IMove>();

    public bool TryMakeMove(IMove move, out string? error)
    {
        error = null;

        if (State.Status != GameStatus.InProgress)
        {
            error = "Game is not in progress.";
            return false;
        }

        if (!Rules.IsMoveValid(State.Board, State.CurrentPlayer, move, out error))
            return false;

        Rules.ApplyMove(State.Board, move);
        State.TurnNumber++;
        State.CurrentPlayer = State.CurrentPlayer.Opponent();

        State.Result = Rules.EvaluateResult(State.Board, State.CurrentPlayer);
        if (State.Result != GameResult.None)
            State.Status = GameStatus.Finished;

        RaiseStateChanged();
        return true;
    }

    protected void RaiseStateChanged() => StateChanged?.Invoke(this, EventArgs.Empty);
}