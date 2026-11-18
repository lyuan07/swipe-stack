namespace SwipeStack.Core
{
    public readonly struct ResolutionResult
    {
        public ResolutionResult(int totalCleared, int chainDepth, int score)
        {
            TotalCleared = totalCleared;
            ChainDepth = chainDepth;
            Score = score;
        }

        public int TotalCleared { get; }

        public int ChainDepth { get; }

        public int Score { get; }
    }
}
