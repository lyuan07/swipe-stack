namespace SwipeStack.Core
{
    public readonly struct SwapMove
    {
        public SwapMove(BoardCell from, BoardCell to, int selectedTileId, int displacedTileId)
        {
            From = from;
            To = to;
            SelectedTileId = selectedTileId;
            DisplacedTileId = displacedTileId;
        }

        public BoardCell From { get; }

        public BoardCell To { get; }

        public int SelectedTileId { get; }

        public int DisplacedTileId { get; }
    }
}

