using System;
using System.Collections.Generic;

namespace SwipeStack.Core
{
    public enum RiseAdvanceResult
    {
        Advancing,
        RowCommitted,
        CeilingHit,
    }

    public sealed class ContinuousStackRiser
    {
        private readonly float _ceilingTravelFraction;

        public ContinuousStackRiser(float ceilingTravelFraction)
        {
            if (ceilingTravelFraction <= 0f || ceilingTravelFraction >= 1f)
            {
                throw new ArgumentOutOfRangeException(nameof(ceilingTravelFraction));
            }

            _ceilingTravelFraction = ceilingTravelFraction;
        }

        public float Progress { get; private set; }

        public RiseAdvanceResult Advance(
            SwipeBoard board,
            IReadOnlyList<int> pendingBottomRow,
            float normalizedDistance)
        {
            if (board == null)
            {
                throw new ArgumentNullException(nameof(board));
            }

            if (pendingBottomRow == null)
            {
                throw new ArgumentNullException(nameof(pendingBottomRow));
            }

            if (normalizedDistance < 0f || normalizedDistance > 1f)
            {
                throw new ArgumentOutOfRangeException(nameof(normalizedDistance));
            }

            var targetProgress = Progress + normalizedDistance;
            if (HasTileInTopRow(board))
            {
                if (targetProgress >= _ceilingTravelFraction)
                {
                    Progress = _ceilingTravelFraction;
                    return RiseAdvanceResult.CeilingHit;
                }

                Progress = targetProgress;
                return RiseAdvanceResult.Advancing;
            }

            if (targetProgress < 1f)
            {
                Progress = targetProgress;
                return RiseAdvanceResult.Advancing;
            }

            if (!StackRaiser.TryRaise(board, pendingBottomRow))
            {
                throw new InvalidOperationException("The stack could not commit a row after passing the ceiling check.");
            }

            Progress = targetProgress - 1f;
            return RiseAdvanceResult.RowCommitted;
        }

        public void Reset()
        {
            Progress = 0f;
        }

        private static bool HasTileInTopRow(SwipeBoard board)
        {
            var topRow = board.Height - 1;
            for (var column = 0; column < board.Width; column += 1)
            {
                if (board.GetTile(new BoardCell(column, topRow)) != SwipeBoard.EmptyTile)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
