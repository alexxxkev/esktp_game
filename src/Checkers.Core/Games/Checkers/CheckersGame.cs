using Checkers.Core.Boards;
using Checkers.Core.Rules;

namespace Checkers.Core.Games.Checkers;

public sealed class CheckerGame : GameBase
{
    private const int BoardSize = 8;

    public CheckerGame() : base(new Board(BoardSize), new CheckersRuleEngine()){ }

    public override GameType Type => GameType.Checkers;

    protected override void SetupInitialPosition(IBoard board)
    {
        //todo: implement russian checkers
        for (var row = 0; row < board.Size; row++)
            for (var col = 0; col < board.Size; col++)
                board.SetPiece(new Cell(row, col), null);
    }
}