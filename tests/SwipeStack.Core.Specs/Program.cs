using SwipeStack.Core;

var specs = new (string Name, Action Run)[]
{
    ("tap selects without swapping", TapSelectsWithoutSwapping),
    ("vertical drag does not swap", VerticalDragDoesNotSwap),
    ("drag right swaps one cell", DragRightSwapsOneCell),
    ("continuous drag swaps through multiple cells", ContinuousDragSwapsMultipleCells),
    ("drag left swaps through multiple cells", DragLeftSwapsMultipleCells),
    ("drag clamps at the board edge", DragClampsAtBoardEdge),
    ("touch offset prevents an immediate edge swap", TouchOffsetPreventsImmediateSwap),
    ("empty cells cannot be selected", EmptyCellCannotBeSelected),
    ("locked cells block selection and swaps", LockedCellsBlockInteraction),
    ("unrelated pointers are ignored", UnrelatedPointersAreIgnored),
    ("ending the gesture clears selection", EndingGestureClearsSelection),
    ("horizontal matches clear and score", HorizontalMatchesClearAndScore),
    ("vertical matches clear and gravity compacts", VerticalMatchesClearAndGravityCompacts),
    ("falling blocks create scored chains", FallingBlocksCreateScoredChains),
    ("unsupported blocks fall without a match", UnsupportedBlocksFallWithoutMatch),
    ("fast drags stop and fall at the first gap", FastDragsStopAndFallAtFirstGap),
    ("a new row raises the stack", NewRowRaisesTheStack),
    ("an occupied top row ends the raise", OccupiedTopRowEndsTheRaise),
    ("continuous rising preserves the board before a full row", ContinuousRisePreservesBoardBeforeFullRow),
    ("continuous rising commits the pending row at one cell", ContinuousRiseCommitsPendingRow),
    ("a top tile travels before hitting the ceiling", TopTileTravelsBeforeCeilingHit),
};

var failures = 0;

foreach (var spec in specs)
{
    try
    {
        spec.Run();
        Console.WriteLine($"PASS {spec.Name}");
    }
    catch (Exception exception)
    {
        failures += 1;
        Console.Error.WriteLine($"FAIL {spec.Name}: {exception.Message}");
    }
}

Console.WriteLine($"{specs.Length - failures}/{specs.Length} specifications passed.");
return failures == 0 ? 0 : 1;

static void TapSelectsWithoutSwapping()
{
    var (board, input) = CreateRowBoard();
    Expect(input.Begin(7, 50, 50), "Expected the first tile to be selectable.");
    ExpectSequence(board, 1, 2, 3, 4);
    Expect(input.SelectedCell == new BoardCell(0, 0), "Expected the first cell to remain selected.");
}

static void VerticalDragDoesNotSwap()
{
    var (board, input) = CreateRowBoard();
    input.Begin(7, 50, 50);
    var moves = input.Move(7, 50, 390);
    Expect(moves.Count == 0, "Vertical movement must not create swaps.");
    ExpectSequence(board, 1, 2, 3, 4);
}

static void DragRightSwapsOneCell()
{
    var (board, input) = CreateRowBoard();
    input.Begin(7, 50, 50);
    var moves = input.Move(7, 120, 50);
    Expect(moves.Count == 1, "Expected exactly one swap.");
    ExpectSequence(board, 2, 1, 3, 4);
    Expect(input.SelectedCell == new BoardCell(1, 0), "The selected tile must follow the drag.");
}

static void ContinuousDragSwapsMultipleCells()
{
    var (board, input) = CreateRowBoard();
    input.Begin(7, 50, 50);
    var moves = input.Move(7, 360, 50);
    Expect(moves.Count == 3, "Expected a swap at every crossed cell boundary.");
    ExpectSequence(board, 2, 3, 4, 1);
    Expect(input.SelectedCell == new BoardCell(3, 0), "The selected tile must end in the final column.");
}

static void DragLeftSwapsMultipleCells()
{
    var (board, input) = CreateRowBoard();
    input.Begin(7, 350, 50);
    var moves = input.Move(7, 40, 50);
    Expect(moves.Count == 3, "Expected a swap at every crossed cell boundary.");
    ExpectSequence(board, 4, 1, 2, 3);
}

static void DragClampsAtBoardEdge()
{
    var (board, input) = CreateRowBoard();
    input.Begin(7, 50, 50);
    var moves = input.Move(7, 900, 50);
    Expect(moves.Count == 3, "Dragging outside the board must stop at the last valid cell.");
    ExpectSequence(board, 2, 3, 4, 1);
}

static void TouchOffsetPreventsImmediateSwap()
{
    var (board, input) = CreateRowBoard();
    input.Begin(7, 99, 50);
    var moves = input.Move(7, 110, 50);
    Expect(moves.Count == 0, "A small movement from the edge of a tile must not cause an immediate swap.");
    ExpectSequence(board, 1, 2, 3, 4);
}

static void EmptyCellCannotBeSelected()
{
    var (board, input) = CreateRowBoard();
    board.SetTile(new BoardCell(0, 0), SwipeBoard.EmptyTile);
    Expect(!input.Begin(7, 50, 50), "Empty cells must not start a gesture.");
}

static void LockedCellsBlockInteraction()
{
    var (board, input) = CreateRowBoard();
    board.SetLocked(new BoardCell(0, 0), true);
    Expect(!input.Begin(7, 50, 50), "Locked tiles must not be selectable.");

    board.SetLocked(new BoardCell(0, 0), false);
    board.SetLocked(new BoardCell(1, 0), true);
    input.Begin(7, 50, 50);
    var moves = input.Move(7, 250, 50);
    Expect(moves.Count == 0, "A locked neighbor must block the drag path.");
    ExpectSequence(board, 1, 2, 3, 4);
}

static void UnrelatedPointersAreIgnored()
{
    var (board, input) = CreateRowBoard();
    input.Begin(7, 50, 50);
    Expect(!input.Begin(8, 150, 50), "A second pointer must not replace the active gesture.");
    var moves = input.Move(8, 350, 50);
    Expect(moves.Count == 0, "Movement from another pointer must be ignored.");
    ExpectSequence(board, 1, 2, 3, 4);
}

static void EndingGestureClearsSelection()
{
    var (_, input) = CreateRowBoard();
    input.Begin(7, 50, 50);
    Expect(input.End(7), "The active pointer should end its gesture.");
    Expect(!input.IsDragging, "The controller must not remain active after release.");
    Expect(input.SelectedCell is null, "Selection must clear after release.");
}

static void HorizontalMatchesClearAndScore()
{
    var board = new SwipeBoard(4, 4);
    board.SetTile(new BoardCell(0, 0), 1);
    board.SetTile(new BoardCell(1, 0), 1);
    board.SetTile(new BoardCell(2, 0), 1);
    board.SetTile(new BoardCell(0, 1), 4);
    board.SetTile(new BoardCell(1, 1), 5);

    var result = BoardResolver.Resolve(board);

    Expect(result.TotalCleared == 3, "Expected three horizontally matched tiles to clear.");
    Expect(result.ChainDepth == 1, "A direct match must count as one resolution wave.");
    Expect(result.Score == 30, "Three tiles in the first wave must score 30 points.");
    Expect(board.GetTile(new BoardCell(0, 0)) == 4, "Gravity must drop the first remaining tile.");
    Expect(board.GetTile(new BoardCell(1, 0)) == 5, "Gravity must drop the second remaining tile.");
}

static void VerticalMatchesClearAndGravityCompacts()
{
    var board = new SwipeBoard(4, 5);
    board.SetTile(new BoardCell(0, 0), 2);
    board.SetTile(new BoardCell(0, 1), 2);
    board.SetTile(new BoardCell(0, 2), 2);
    board.SetTile(new BoardCell(0, 3), 4);

    var result = BoardResolver.Resolve(board);

    Expect(result.TotalCleared == 3, "Expected three vertically matched tiles to clear.");
    Expect(board.GetTile(new BoardCell(0, 0)) == 4, "The tile above a vertical match must fall to the bottom.");
    Expect(board.GetTile(new BoardCell(0, 1)) == SwipeBoard.EmptyTile, "Cells above the compacted column must be empty.");
}

static void FallingBlocksCreateScoredChains()
{
    var board = new SwipeBoard(3, 6);
    board.SetTile(new BoardCell(0, 0), 2);
    board.SetTile(new BoardCell(0, 1), 1);
    board.SetTile(new BoardCell(0, 2), 1);
    board.SetTile(new BoardCell(0, 3), 1);
    board.SetTile(new BoardCell(0, 4), 2);
    board.SetTile(new BoardCell(0, 5), 2);

    var result = BoardResolver.Resolve(board);

    Expect(result.TotalCleared == 6, "Both waves must clear six tiles in total.");
    Expect(result.ChainDepth == 2, "The falling tiles must produce a two-wave chain.");
    Expect(result.Score == 90, "The first wave scores 30 and the second wave scores 60.");
    Expect(board.GetTile(new BoardCell(0, 0)) == SwipeBoard.EmptyTile, "The chained column must finish empty.");
}

static void UnsupportedBlocksFallWithoutMatch()
{
    var board = new SwipeBoard(3, 5);
    board.SetTile(new BoardCell(1, 3), 5);

    var result = BoardResolver.Resolve(board);

    Expect(result.TotalCleared == 0, "Falling without a match must not report a clear.");
    Expect(result.ChainDepth == 0, "Falling without a match must not create a chain wave.");
    Expect(result.Score == 0, "Falling without a match must not score points.");
    Expect(board.GetTile(new BoardCell(1, 0)) == 5, "An unsupported tile must fall to the bottom.");
    Expect(board.GetTile(new BoardCell(1, 3)) == SwipeBoard.EmptyTile, "The unsupported tile's old cell must be empty.");
}

static void FastDragsStopAndFallAtFirstGap()
{
    var board = new SwipeBoard(4, 4);
    board.SetTile(new BoardCell(0, 0), 2);
    board.SetTile(new BoardCell(0, 1), 5);
    board.SetTile(new BoardCell(2, 0), 1);
    board.SetTile(new BoardCell(2, 1), 3);
    board.SetTile(new BoardCell(3, 0), 2);
    board.SetTile(new BoardCell(3, 1), 4);
    var input = new DragInteractionController(board, 100, 100);

    Expect(input.Begin(7, 50, 150), "Expected the supported tile to be selectable.");
    var moves = input.Move(7, 360, 150, move =>
    {
        var hasEmptyBelow = false;
        for (var row = 0; row < move.To.Row; row += 1)
        {
            hasEmptyBelow |= board.GetTile(new BoardCell(move.To.Column, row)) == SwipeBoard.EmptyTile;
        }

        if (!hasEmptyBelow)
        {
            return true;
        }

        BoardResolver.ApplyGravity(board);
        return false;
    });

    Expect(moves.Count == 1, "A fast drag must stop at the first unsupported destination.");
    Expect(board.GetTile(new BoardCell(1, 0)) == 5, "The dragged tile must fall in the first unsupported column.");
    Expect(board.GetTile(new BoardCell(2, 1)) == 3, "The drag must not skip over the gap into a later column.");
    Expect(board.GetTile(new BoardCell(3, 1)) == 4, "Cells beyond the first gap must remain unchanged.");
    input.Cancel();
}

static void NewRowRaisesTheStack()
{
    var board = new SwipeBoard(3, 4);
    board.SetTile(new BoardCell(0, 0), 4);
    board.SetTile(new BoardCell(1, 0), 5);
    board.SetTile(new BoardCell(2, 0), 1);

    var raised = StackRaiser.TryRaise(board, new[] { 1, 2, 3 });

    Expect(raised, "A stack with an empty top row must rise.");
    Expect(board.GetTile(new BoardCell(0, 0)) == 1, "The new row must occupy the bottom.");
    Expect(board.GetTile(new BoardCell(1, 0)) == 2, "The complete new row must be copied.");
    Expect(board.GetTile(new BoardCell(0, 1)) == 4, "The previous bottom row must move up one cell.");
}

static void OccupiedTopRowEndsTheRaise()
{
    var board = new SwipeBoard(3, 4);
    board.SetTile(new BoardCell(1, 3), 5);

    var raised = StackRaiser.TryRaise(board, new[] { 1, 2, 3 });

    Expect(!raised, "A stack with an occupied top row must not rise.");
    Expect(board.GetTile(new BoardCell(1, 3)) == 5, "A rejected raise must leave the board unchanged.");
    Expect(board.GetTile(new BoardCell(0, 0)) == SwipeBoard.EmptyTile, "A rejected raise must not add a bottom row.");
}

static void ContinuousRisePreservesBoardBeforeFullRow()
{
    var board = new SwipeBoard(3, 4);
    board.SetTile(new BoardCell(0, 0), 4);
    var riser = new ContinuousStackRiser(0.25f);

    var result = riser.Advance(board, new[] { 1, 2, 3 }, 0.5f);

    Expect(result == RiseAdvanceResult.Advancing, "A partial rise must remain in progress.");
    Expect(Math.Abs(riser.Progress - 0.5f) < 0.001f, "The visual rise progress must preserve the partial-cell distance.");
    Expect(board.GetTile(new BoardCell(0, 0)) == 4, "A partial rise must not mutate the discrete board.");
    Expect(board.GetTile(new BoardCell(0, 1)) == SwipeBoard.EmptyTile, "The existing row must not tick upward early.");
}

static void ContinuousRiseCommitsPendingRow()
{
    var board = new SwipeBoard(3, 4);
    board.SetTile(new BoardCell(0, 0), 4);
    var riser = new ContinuousStackRiser(0.25f);

    riser.Advance(board, new[] { 1, 2, 3 }, 0.6f);
    var result = riser.Advance(board, new[] { 1, 2, 3 }, 0.4f);

    Expect(result == RiseAdvanceResult.RowCommitted, "A complete cell of travel must commit the pending row.");
    Expect(Math.Abs(riser.Progress) < 0.001f, "Progress must wrap without a visible jump after the row commits.");
    Expect(board.GetTile(new BoardCell(0, 0)) == 1, "The revealed row must become the new bottom row.");
    Expect(board.GetTile(new BoardCell(0, 1)) == 4, "The prior bottom row must finish one row higher.");
}

static void TopTileTravelsBeforeCeilingHit()
{
    var board = new SwipeBoard(3, 4);
    board.SetTile(new BoardCell(1, 3), 5);
    var riser = new ContinuousStackRiser(0.25f);

    var warning = riser.Advance(board, new[] { 1, 2, 3 }, 0.1f);
    var collision = riser.Advance(board, new[] { 1, 2, 3 }, 0.15f);

    Expect(warning == RiseAdvanceResult.Advancing, "Entering the top row must leave a short ceiling-travel window.");
    Expect(collision == RiseAdvanceResult.CeilingHit, "The run must end when the rising tile reaches the ceiling threshold.");
    Expect(Math.Abs(riser.Progress - 0.25f) < 0.001f, "The stack must stop at the ceiling collision point.");
    Expect(board.GetTile(new BoardCell(1, 3)) == 5, "A ceiling collision must not delete or shift the top tile.");
}

static (SwipeBoard Board, DragInteractionController Input) CreateRowBoard()
{
    var board = new SwipeBoard(4, 4);

    for (var column = 0; column < 4; column += 1)
    {
        board.SetTile(new BoardCell(column, 0), column + 1);
    }

    return (board, new DragInteractionController(board, 100, 100));
}

static void ExpectSequence(SwipeBoard board, params int[] expected)
{
    for (var column = 0; column < expected.Length; column += 1)
    {
        var actual = board.GetTile(new BoardCell(column, 0));
        Expect(actual == expected[column], $"Column {column}: expected {expected[column]}, got {actual}.");
    }
}

static void Expect(bool condition, string message)
{
    if (!condition)
    {
        throw new InvalidOperationException(message);
    }
}

