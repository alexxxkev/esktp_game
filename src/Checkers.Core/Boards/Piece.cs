using System.Security;
using Checkers.Core.State;

namespace Checkers.Core.Boards;

public abstract class Piece
{
    protected Piece(Player owner) => Owner = owner;

    public Player Owner { get; }
}