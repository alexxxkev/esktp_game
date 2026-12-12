namespace Checkers.Core.Boards;

public interface IBoard
{
    int Size { get; }

    Piece? GetPiece(Cell cell);
    void SetPiece(Cell cell, Piece? piece);
    bool IsInside(Cell cell);
    IBoard Clone();
    IEnumerable<(Cell Cell, Piece Piece)> EnumeratePieces();
}