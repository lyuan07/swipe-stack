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

