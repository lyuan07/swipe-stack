using System;
using System.Collections.Generic;

namespace SwipeStack.Core
{
    public sealed class DragInteractionController
    {
        private readonly SwipeBoard _board;
        private readonly float _cellWidth;
        private readonly float _cellHeight;
        private int? _activePointerId;
        private BoardCell _selectedCell;
        private float _pointerOffsetFromTileCenterX;

        public DragInteractionController(SwipeBoard board, float cellWidth, float cellHeight)
        {
            _board = board ?? throw new ArgumentNullException(nameof(board));

            if (cellWidth <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(cellWidth));
            }

            if (cellHeight <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(cellHeight));
            }

            _cellWidth = cellWidth;
            _cellHeight = cellHeight;
        }

        public bool IsDragging => _activePointerId.HasValue;

        public BoardCell? SelectedCell => IsDragging ? _selectedCell : (BoardCell?)null;

        public bool Begin(int pointerId, float localX, float localY)
        {
            if (IsDragging || !TryGetCell(localX, localY, out var cell) || !_board.CanSelect(cell))
            {
                return false;
            }

            _activePointerId = pointerId;
            _selectedCell = cell;
            _pointerOffsetFromTileCenterX = localX - GetCellCenterX(cell.Column);
            return true;
        }

        public IReadOnlyList<SwapMove> Move(int pointerId, float localX, float localY)
        {
            return Move(pointerId, localX, localY, _ => true);
        }

        public IReadOnlyList<SwapMove> Move(
            int pointerId,
            float localX,
            float localY,
            Func<SwapMove, bool> continueAfterSwap)
        {
            _ = localY;

            if (_activePointerId != pointerId)
            {
                return Array.Empty<SwapMove>();
            }

            var draggedCenterX = localX - _pointerOffsetFromTileCenterX;
            var targetColumn = Math.Max(0, Math.Min((int)Math.Floor(draggedCenterX / _cellWidth), _board.Width - 1));

            if (targetColumn == _selectedCell.Column)
            {
                return Array.Empty<SwapMove>();
            }

            var moves = new List<SwapMove>();
            var direction = Math.Sign(targetColumn - _selectedCell.Column);

            while (_selectedCell.Column != targetColumn)
            {
                var neighbor = new BoardCell(_selectedCell.Column + direction, _selectedCell.Row);

                if (!_board.TrySwap(_selectedCell, neighbor, out var move))
                {
                    break;
                }

                moves.Add(move);
                _selectedCell = neighbor;

                if (!continueAfterSwap(move))
                {
                    break;
                }
            }

            return moves;
        }

        public bool End(int pointerId)
        {
            if (_activePointerId != pointerId)
            {
                return false;
            }

            Clear();
            return true;
        }

        public void Cancel() => Clear();

        private bool TryGetCell(float localX, float localY, out BoardCell cell)
        {
            cell = default;

            if (localX < 0 || localY < 0)
            {
                return false;
            }

            var column = (int)Math.Floor(localX / _cellWidth);
            var row = (int)Math.Floor(localY / _cellHeight);
            var candidate = new BoardCell(column, row);

            if (!_board.Contains(candidate))
            {
                return false;
            }

            cell = candidate;
            return true;
        }

        private float GetCellCenterX(int column) => (column + 0.5f) * _cellWidth;

        private void Clear()
        {
            _activePointerId = null;
            _selectedCell = default;
            _pointerOffsetFromTileCenterX = 0;
        }
    }
}

