using Checkers.Core.State;

namespace Checkers.Core.Boards;

public enum CheckersPieceKind
{
    Man,
    King
}

public sealed class CheckersPiece : Piece
{
    public CheckersPiece(Player owner, CheckersPieceKind kind = CheckersPieceKind.Man)
        : base(owner) => Kind = kind;

    public CheckersPieceKind Kind { get; private set; }
    public bool IsKing => Kind == CheckersPieceKind.King;

    public CheckersPiece Promote()
    {
        Kind = CheckersPieceKind.King;
        return this;
    }
}