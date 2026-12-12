using Checkers.Core.Boards;
using Checkers.Core.Moves;
using Checkers.Core.Rules;
using Checkers.Core.State;

namespace Checkers.Core.Games;

public abstract class GameBase : IGame
{
    protected GameBase(IBoard board, IRuleEngine rules)
    {
        Board = board ?? throw new ArgumentNullException(nameof(board));
        Rules = rules ?? throw new ArgumentNullException(nameof(rules));

    }

    protected IRuleEngine Rules { get; }

    public abstract GameType Type { get; }
    public GameStatus Status { get; protected set; } = GameStatus.NotStarted;
    public Player CurrentPlayer { get; protected set; } = Player.White;
    public IBoard Board { get; protected set; }
    public GameResult Result { get; protected set; } = GameResult.None;

    public event EventHandler? StateChanged;

    public virtual void Start()
    {
        SetupInitialPosition(Board);
        Status = GameStatus.InProgress;
        CurrentPlayer = Player.White;
        Result = GameResult.None;
        RaiseStateChanged();
    }

    protected abstract void SetupInitialPosition(IBoard board);

    public IReadOnlyList<IMove> GetAvailableMoves() =>
        Status == GameStatus.InProgress
            ? Rules.GetAvailableMoves(Board, CurrentPlayer)
            : Array.Empty<IMove>();

    public bool TryMakeMove(IMove move, out string? error)
    {
        error = null;

        if ( Status != GameStatus.InProgress)
        {
            error = "Game is not in progress.";
            return false;
        }

        if (!Rules.IsMoveValid(Board, CurrentPlayer, move, out error))
            return false;

        Rules.ApplyMove(Board, move);
        SwitchPlayer();

        Result = Rules.EvaluateResult(Board, CurrentPlayer);
        if (Result != GameResult.None)
            Status = GameStatus.Finished;
        
        RaiseStateChanged();
        return true;
    }

    protected void SwitchPlayer() =>
        CurrentPlayer = CurrentPlayer == Player.White ? Player.Black : Player.White;
    
    protected void RaiseStateChanged() => StateChanged?.Invoke(this, EventArgs.Empty);
}