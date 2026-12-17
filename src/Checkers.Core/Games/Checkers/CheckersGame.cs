using Checkers.Core.Boards;
using Checkers.Core.Rules;
using Checkers.Core.State;

namespace Checkers.Core.Games.Checkers;

public sealed class CheckersGame : GameBase
{
    private const int BoardSize = 8;

    public CheckersGame() : base(new Board(BoardSize), new CheckersRuleEngine()){ }

    public override GameType Type => GameType.Checkers;

    protected override void SetupInitialPosition(IBoard board)
    {
        // black is up and white is down
        for (var row = 0; row < board.Size; row++)
            for (var col = 0; col < board.Size; col++)
            {
                var cell = new Cell(row, col);
                board.SetPiece(cell, null); //clean all board first
                if(cell.IsDarkSquare())
                {
                    if(row < 3)
                        board.SetPiece(cell, new CheckersPiece(Player.Black));
                    else if(row > 4)
                        board.SetPiece(cell, new CheckersPiece(Player.White));
                } 
            }
    }
}