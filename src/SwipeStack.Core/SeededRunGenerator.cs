using System;

namespace SwipeStack.Core
{
    public sealed class SeededRunGenerator
    {
        private readonly int _columns;
        private readonly int _tileTypeCount;
        private uint _state;
        private int[] _bottomRow = Array.Empty<int>();
        private int[] _secondRow = Array.Empty<int>();
        private bool _initialized;

        public SeededRunGenerator(int seed, int columns, int tileTypeCount)
        {
            if (columns <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(columns));
            }

            if (tileTypeCount < 3)
            {
                throw new ArgumentOutOfRangeException(nameof(tileTypeCount));
            }

            Seed = seed;
            _columns = columns;
            _tileTypeCount = tileTypeCount;
            _state = seed == 0 ? 0x9E3779B9u : unchecked((uint)seed);
        }

        public int Seed { get; }

        public int[,] CreateInitialRows(int rows)
        {
            if (_initialized)
            {
                throw new InvalidOperationException("The initial rows have already been created for this run.");
            }

            if (rows < 2)
            {
                throw new ArgumentOutOfRangeException(nameof(rows));
            }

            var result = new int[_columns, rows];
            for (var row = 0; row < rows; row += 1)
            {
                for (var column = 0; column < _columns; column += 1)
                {
                    int candidate;
                    do
                    {
                        candidate = NextTile();
                    }
                    while (CreatesHorizontalMatch(result, column, row, candidate) ||
                           CreatesVerticalMatch(result, column, row, candidate));

                    result[column, row] = candidate;
                }
            }

            _bottomRow = CopyRow(result, 0);
            _secondRow = CopyRow(result, 1);
            _initialized = true;
            return result;
        }

        public int[] CreateNextRow()
        {
            if (!_initialized)
            {
                throw new InvalidOperationException("Create the initial rows before requesting rising rows.");
            }

            var row = new int[_columns];
            for (var column = 0; column < _columns; column += 1)
            {
                int candidate;
                do
                {
                    candidate = NextTile();
                }
                while ((column >= 2 && row[column - 1] == candidate && row[column - 2] == candidate) ||
                       (_bottomRow[column] == candidate && _secondRow[column] == candidate));

                row[column] = candidate;
            }

            _secondRow = _bottomRow;
            _bottomRow = (int[])row.Clone();
            return row;
        }

        private int NextTile()
        {
            _state ^= _state << 13;
            _state ^= _state >> 17;
            _state ^= _state << 5;
            return (int)(_state % (uint)_tileTypeCount) + 1;
        }

        private static bool CreatesHorizontalMatch(int[,] rows, int column, int row, int candidate)
        {
            return column >= 2 &&
                   rows[column - 1, row] == candidate &&
                   rows[column - 2, row] == candidate;
        }

        private static bool CreatesVerticalMatch(int[,] rows, int column, int row, int candidate)
        {
            return row >= 2 &&
                   rows[column, row - 1] == candidate &&
                   rows[column, row - 2] == candidate;
        }

        private int[] CopyRow(int[,] rows, int row)
        {
            var copy = new int[_columns];
            for (var column = 0; column < _columns; column += 1)
            {
                copy[column] = rows[column, row];
            }

            return copy;
        }
    }
}
