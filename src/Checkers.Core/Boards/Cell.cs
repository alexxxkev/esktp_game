namespace Checkers.Core.Boards;

public readonly record struct Cell(int Row, int Col)
{
    public override string ToString() => $"({Row},{Col})";

    // a1 - dark square
    public bool IsDarkSquare() => (Row + Col) % 2 == 0;

    public bool IsValid(int boardSize) =>
        Row >= 0 && Row < boardSize && Col >= 0 && Col < boardSize;

    public bool IsAdjacentDiagonalTo(Cell other) =>
        Math.Abs(Row - other.Row) == 1 && Math.Abs(Col - other.Col) == 1;

    public bool IsOnSameDiagonalAs(Cell other) =>
        Math.Abs(Row - other.Row) == Math.Abs(Col - other.Col);

    // sequence of cells between two on the diagonal
    public IEnumerable<Cell> CellsBetween(Cell to)
    {
        if (this == to) yield break;
        if (!IsOnSameDiagonalAs(to))
            throw new ArgumentException($"Cells {this} and {to} are not on the same diagonal.");

        var dr = Math.Sign(to.Row - Row);
        var dc = Math.Sign(to.Col - Col);
        var r = Row + dr;
        var c = Col + dc;
        while (r != to.Row || c != to.Col)
        {
            yield return new Cell(r, c);
            r += dr;
            c += dc;
        }
    }
}