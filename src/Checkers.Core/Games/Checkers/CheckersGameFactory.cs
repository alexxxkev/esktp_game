namespace Checkers.Core.Games.Checkers;

public sealed class CheckerGameFactory : IGameFactory
{
    public GameType Type => GameType.Checkers;
    public string DisplayName => "Russian checkers";
    public IGame Create() => new CheckersGame();
}