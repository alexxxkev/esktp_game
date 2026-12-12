using Checkers.Core.Games;

namespace Checkers.Core.Services;

public interface IGameService
{
    IGame? Current { get; }
    IGame StartNew(GameType type);
    event EventHandler? CurrentChanged;
}

public sealed class GameService : IGameService
{
    private readonly GameCatalog _catalog;

    public GameService(GameCatalog catalog) => _catalog = catalog;

    public IGame? Current { get; private set; }
    public event EventHandler? CurrentChanged;

    public IGame StartNew(GameType type)
    {
        var game = _catalog.Create(type);
        game.Start();
        Current = game;
        CurrentChanged?.Invoke(this, EventArgs.Empty);
        return game;
    }
}