using Checkers.Core.State;

namespace Checkers.Core.Boards;

public enum CheckersPieceKind
{
    Man,
    King
}

public sealed class CheckersPiece : Piece
{
    public CheckersPiece(Player owner, CheckersPieceKind kind = CheckersPieceKind.Man, Guid id = default)
        : base(owner) => Kind = kind;

    public CheckersPieceKind Kind { get; private set; }
    public bool IsKing => Kind == CheckersPieceKind.King;
    public bool IsMan => Kind == CheckersPieceKind.Man;

    public void Promote() => Kind = CheckersPieceKind.King;

    public override Piece Clone() => new CheckersPiece(Owner, Kind, Id);
}