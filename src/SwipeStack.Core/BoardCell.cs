using System;

namespace SwipeStack.Core
{
    public readonly struct BoardCell : IEquatable<BoardCell>
    {
        public BoardCell(int column, int row)
        {
            Column = column;
            Row = row;
        }

        public int Column { get; }

        public int Row { get; }

        public bool Equals(BoardCell other) => Column == other.Column && Row == other.Row;

        public static bool operator ==(BoardCell left, BoardCell right) => left.Equals(right);

        public static bool operator !=(BoardCell left, BoardCell right) => !left.Equals(right);

        public override bool Equals(object obj) => obj is BoardCell other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(Column, Row);

        public override string ToString() => $"({Column}, {Row})";
    }
}

