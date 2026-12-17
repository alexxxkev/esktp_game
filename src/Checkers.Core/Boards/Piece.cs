using Checkers.Core.State;

namespace Checkers.Core.Boards;

public abstract class Piece
{
    protected Piece(Player owner, Guid id = default)
    {
        Owner = owner;
        Id = id == default ? Guid.NewGuid() : id;
    }

    public Player Owner { get; }
    public Guid Id { get; }

    // for moves guid
    public abstract Piece Clone();
}