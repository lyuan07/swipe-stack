using System;
using System.Collections.Generic;

namespace SwipeStack.Core
{
    public static class StackRaiser
    {
        public static bool TryRaise(SwipeBoard board, IReadOnlyList<int> newBottomRow)
        {
            if (board == null)
            {
                throw new ArgumentNullException(nameof(board));
            }

            if (newBottomRow == null)
            {
                throw new ArgumentNullException(nameof(newBottomRow));
            }

            if (newBottomRow.Count != board.Width)
            {
                throw new ArgumentException("The new row must match the board width.", nameof(newBottomRow));
            }

            for (var column = 0; column < board.Width; column += 1)
            {
                if (newBottomRow[column] <= SwipeBoard.EmptyTile)
                {
                    throw new ArgumentException("A rising row cannot contain empty or negative tiles.", nameof(newBottomRow));
                }

                if (board.GetTile(new BoardCell(column, board.Height - 1)) != SwipeBoard.EmptyTile)
                {
                    return false;
                }
            }

            for (var row = board.Height - 1; row >= 1; row -= 1)
            {
                for (var column = 0; column < board.Width; column += 1)
                {
                    var tileId = board.GetTile(new BoardCell(column, row - 1));
                    board.SetTile(new BoardCell(column, row), tileId);
                }
            }

            for (var column = 0; column < board.Width; column += 1)
            {
                board.SetTile(new BoardCell(column, 0), newBottomRow[column]);
            }

            return true;
        }
    }
}
