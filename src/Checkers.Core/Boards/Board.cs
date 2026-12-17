using System.Drawing;

namespace Checkers.Core.Boards;

public sealed class Board : IBoard
{
    private readonly Piece?[,] _cells;

    public Board(int size = 8)
    {
        if (size <= 0) throw new ArgumentOutOfRangeException(nameof(size));
        Size = size;
        _cells = new Piece?[size, size];
    }

    private Board(int size, Piece?[,] cells)
    {
        Size = size;
        _cells = cells;
    }

    public int Size { get; }

    public bool IsInside(Cell cell) => cell.IsValid(Size);

    public Piece? GetPiece(Cell cell)
    {
        if (!IsInside(cell)) throw new ArgumentOutOfRangeException(nameof(cell));
        return _cells[cell.Row, cell.Col];
    }    

    public void SetPiece(Cell cell, Piece? piece)
    {
        if (!IsInside(cell)) throw new ArgumentOutOfRangeException(nameof(cell));
        _cells[cell.Row, cell.Col] = piece;
    }

    public IBoard Clone()
    {
        var copy = new Piece?[Size, Size];
        for (var r = 0; r < Size; r++)
            for (var c = 0; c < Size; c++)
                copy[r, c] = _cells[r, c]?.Clone();
        return new Board(Size, copy);
    }

    public IEnumerable<(Cell Cell, Piece Piece)> EnumeratePieces()
    {
        for (var r = 0; r < Size; r++)
            for (var c = 0; c < Size; c++)
                if (_cells[r, c] is { } piece)
                    yield return (new Cell(r, c), piece);
    }
}