namespace Checkers.Core.Games;

public sealed class GameCatalog
{
    private readonly Dictionary<GameType, IGameFactory> _factories;

    public GameCatalog(IEnumerable<IGameFactory> factories)
    {
        _factories = factories.ToDictionary(f => f.Type);
    }

    public IReadOnlyCollection<IGameFactory> All => _factories.Values;

    public IGameFactory GetFactory(GameType type) =>
        _factories.TryGetValue(type, out var f)
            ? f
            : throw new KeyNotFoundException($"No factory for {type}.");

    public IGame Create(GameType type) => GetFactory(type).Create();
    
}