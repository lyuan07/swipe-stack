using System;

namespace SwipeStack.Core
{
    public static class BoardResolver
    {
        public static ResolutionResult Resolve(SwipeBoard board)
        {
            if (board == null)
            {
                throw new ArgumentNullException(nameof(board));
            }

            var totalCleared = 0;
            var chainDepth = 0;
            var score = 0;

            ApplyGravity(board);

            while (true)
            {
                var matched = FindMatches(board, out var matchedCount);
                if (matchedCount == 0)
                {
                    break;
                }

                chainDepth += 1;
                totalCleared += matchedCount;
                score += matchedCount * 10 * chainDepth;
                ClearMatches(board, matched);
                ApplyGravity(board);
            }

            return new ResolutionResult(totalCleared, chainDepth, score);
        }

        public static int ApplyGravity(SwipeBoard board)
        {
            if (board == null)
            {
                throw new ArgumentNullException(nameof(board));
            }

            var movedTiles = 0;

            for (var column = 0; column < board.Width; column += 1)
            {
                var writeRow = 0;
                for (var readRow = 0; readRow < board.Height; readRow += 1)
                {
                    var tileId = board.GetTile(new BoardCell(column, readRow));
                    if (tileId == SwipeBoard.EmptyTile)
                    {
                        continue;
                    }

                    if (writeRow != readRow)
                    {
                        board.SetTile(new BoardCell(column, writeRow), tileId);
                        movedTiles += 1;
                    }

                    writeRow += 1;
                }

                while (writeRow < board.Height)
                {
                    board.SetTile(new BoardCell(column, writeRow), SwipeBoard.EmptyTile);
                    writeRow += 1;
                }
            }

            return movedTiles;
        }

        private static bool[,] FindMatches(SwipeBoard board, out int matchedCount)
        {
            var matched = new bool[board.Width, board.Height];

            for (var row = 0; row < board.Height; row += 1)
            {
                var start = 0;
                while (start < board.Width)
                {
                    var tileId = board.GetTile(new BoardCell(start, row));
                    var end = start + 1;
                    while (tileId != SwipeBoard.EmptyTile &&
                           end < board.Width &&
                           board.GetTile(new BoardCell(end, row)) == tileId)
                    {
                        end += 1;
                    }

                    if (tileId != SwipeBoard.EmptyTile && end - start >= 3)
                    {
                        for (var column = start; column < end; column += 1)
                        {
                            matched[column, row] = true;
                        }
                    }

                    start = end;
                }
            }

            for (var column = 0; column < board.Width; column += 1)
            {
                var start = 0;
                while (start < board.Height)
                {
                    var tileId = board.GetTile(new BoardCell(column, start));
                    var end = start + 1;
                    while (tileId != SwipeBoard.EmptyTile &&
                           end < board.Height &&
                           board.GetTile(new BoardCell(column, end)) == tileId)
                    {
                        end += 1;
                    }

                    if (tileId != SwipeBoard.EmptyTile && end - start >= 3)
                    {
                        for (var row = start; row < end; row += 1)
                        {
                            matched[column, row] = true;
                        }
                    }

                    start = end;
                }
            }

            matchedCount = 0;
            for (var row = 0; row < board.Height; row += 1)
            {
                for (var column = 0; column < board.Width; column += 1)
                {
                    if (matched[column, row])
                    {
                        matchedCount += 1;
                    }
                }
            }

            return matched;
        }

        private static void ClearMatches(SwipeBoard board, bool[,] matched)
        {
            for (var row = 0; row < board.Height; row += 1)
            {
                for (var column = 0; column < board.Width; column += 1)
                {
                    if (matched[column, row])
                    {
                        board.SetTile(new BoardCell(column, row), SwipeBoard.EmptyTile);
                    }
                }
            }
        }

    }
}
