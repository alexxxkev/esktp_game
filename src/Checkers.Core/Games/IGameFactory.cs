namespace Checkers.Core.Games;

public interface IGameFactory
{
    GameType Type { get; }
    string DisplayName { get; }
    IGame Create();
}