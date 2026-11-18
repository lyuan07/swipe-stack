using System;

namespace SwipeStack.Core
{
    public sealed class SwipeBoard
    {
        public const int EmptyTile = 0;

        private readonly int[,] _tiles;
        private readonly bool[,] _locked;

        public SwipeBoard(int width, int height)
        {
            if (width <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(width));
            }

            if (height <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(height));
            }

            Width = width;
            Height = height;
            _tiles = new int[width, height];
            _locked = new bool[width, height];
        }

        public int Width { get; }

        public int Height { get; }

        public bool Contains(BoardCell cell) =>
            cell.Column >= 0 && cell.Column < Width && cell.Row >= 0 && cell.Row < Height;

        public int GetTile(BoardCell cell)
        {
            EnsureContains(cell);
            return _tiles[cell.Column, cell.Row];
        }

        public void SetTile(BoardCell cell, int tileId)
        {
            EnsureContains(cell);

            if (tileId < EmptyTile)
            {
                throw new ArgumentOutOfRangeException(nameof(tileId));
            }

            _tiles[cell.Column, cell.Row] = tileId;
        }

        public bool IsLocked(BoardCell cell)
        {
            EnsureContains(cell);
            return _locked[cell.Column, cell.Row];
        }

        public void SetLocked(BoardCell cell, bool locked)
        {
            EnsureContains(cell);
            _locked[cell.Column, cell.Row] = locked;
        }

        public bool CanSelect(BoardCell cell) =>
            Contains(cell) && GetTile(cell) != EmptyTile && !IsLocked(cell);

        public bool TrySwap(BoardCell from, BoardCell to, out SwapMove move)
        {
            move = default;

            if (!Contains(from) || !Contains(to))
            {
                return false;
            }

            if (from.Row != to.Row || Math.Abs(from.Column - to.Column) != 1)
            {
                return false;
            }

            if (!CanSelect(from) || IsLocked(to))
            {
                return false;
            }

            var selectedTile = GetTile(from);
            var displacedTile = GetTile(to);
            _tiles[to.Column, to.Row] = selectedTile;
            _tiles[from.Column, from.Row] = displacedTile;
            move = new SwapMove(from, to, selectedTile, displacedTile);
            return true;
        }

        private void EnsureContains(BoardCell cell)
        {
            if (!Contains(cell))
            {
                throw new ArgumentOutOfRangeException(nameof(cell), cell, "Cell is outside the board.");
            }
        }
    }
}

