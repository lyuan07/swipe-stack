using System.Collections.Generic;
using SwipeStack.Core;
using UnityEngine;

namespace SwipeStack.Unity
{
    [DisallowMultipleComponent]
    public sealed class SwipeStackPrototype : MonoBehaviour
    {
        private const int Columns = 6;
        private const int Rows = 12;
        private const int FilledRows = 7;
        private const int MousePointerId = -1;
        private const float RiseIntervalSeconds = 6f;
        private const float ManualRiseSeconds = 0.45f;
        private const float CeilingTravelFraction = 0.25f;
        private const float MinimumFallSeconds = 0.18f;
        private const float FallSecondsPerRow = 0.08f;

        private static readonly Color[] TileColors =
        {
            Color.clear,
            new Color(0.95f, 0.35f, 0.42f),
            new Color(0.22f, 0.66f, 0.95f),
            new Color(0.98f, 0.74f, 0.22f),
            new Color(0.40f, 0.78f, 0.48f),
            new Color(0.67f, 0.45f, 0.92f),
        };

        private SwipeBoard _board;
        private DragInteractionController _interaction;
        private string _status = "Ready";
        private GUIStyle _tileStyle;
        private GUIStyle _statusStyle;
        private GUIStyle _titleStyle;
        private GUIStyle _secondaryButtonStyle;
        private GUIStyle _primaryButtonStyle;
        private GUIStyle _dialogBackgroundStyle;
        private GUIStyle _dialogShadowStyle;
        private GUIStyle _dialogTitleStyle;
        private GUIStyle _dialogScoreStyle;
        private GUIStyle _dialogCaptionStyle;
        private float _styleScale;
        private SeededRunGenerator _runGenerator;
        private int _runSeed;
        private ContinuousStackRiser _riser;
        private int[] _pendingBottomRow;
        private bool _manualRaise;
        private readonly Dictionary<BoardCell, int> _fallOriginRows = new Dictionary<BoardCell, int>();
        private float _fallElapsed;
        private float _fallDuration;
        private int _score;
        private bool _gameOver;

        public int CurrentRunSeed => _runSeed;

        private void Awake()
        {
            Application.targetFrameRate = 60;
#if UNITY_EDITOR || UNITY_STANDALONE
            Application.runInBackground = true;
#endif
            StartNewRun();
        }

        private void Update()
        {
            if (IsFallAnimating)
            {
                _fallElapsed += Time.deltaTime;
                if (!IsFallAnimating)
                {
                    _fallOriginRows.Clear();
                }

                return;
            }

            if (!_gameOver && Input.touchCount > 0)
            {
                ProcessTouch(Input.GetTouch(0));
            }

            if (_gameOver || _interaction.IsDragging)
            {
                return;
            }

            var normalizedDistance = Time.deltaTime / (_manualRaise ? ManualRiseSeconds : RiseIntervalSeconds);
            AdvanceRise(normalizedDistance);
        }

        private void OnGUI()
        {
            ProcessGuiMouse(Event.current);
            EnsureStyles();
            var boardRect = GetBoardRect();
            var cellSize = boardRect.width / Columns;

            DrawSolidRect(new Rect(0f, 0f, Screen.width, Screen.height), new Color(0.045f, 0.065f, 0.11f));

            GUI.Label(new Rect(16f, 14f, Screen.width - 32f, 40f), "Swipe Stack", _titleStyle);
            var riseSeconds = _manualRaise ? ManualRiseSeconds : RiseIntervalSeconds;
            var ceilingWarning = HasTileInTopRow();
            var remainingFraction = ceilingWarning
                ? CeilingTravelFraction - _riser.Progress
                : 1f - _riser.Progress;
            var riseRemaining = Mathf.Max(0f, remainingFraction * riseSeconds);
            var timerLabel = ceilingWarning ? "Ceiling " : "Rise ";
            GUI.Label(new Rect(16f, 50f, Screen.width - 32f, 24f), "Score " + _score + "  •  " + timerLabel + Mathf.CeilToInt(riseRemaining), _statusStyle);
            GUI.Label(new Rect(16f, 72f, Screen.width - 32f, 24f), _status, _statusStyle);

            DrawSolidRect(
                new Rect(boardRect.x - 6f, boardRect.y - 6f, boardRect.width + 12f, boardRect.height + 12f),
                new Color(0.09f, 0.12f, 0.18f));

            GUI.BeginGroup(boardRect);
            var risePixels = _riser.Progress * cellSize;
            for (var row = -1; row < Rows; row += 1)
            {
                for (var column = 0; column < Columns; column += 1)
                {
                    DrawCellBackground(GetCellRect(column, row, boardRect.height, cellSize, risePixels));
                }
            }

            for (var row = -1; row < Rows; row += 1)
            {
                for (var column = 0; column < Columns; column += 1)
                {
                    var cellRect = GetCellRect(column, row, boardRect.height, cellSize, risePixels);
                    if (row < 0)
                    {
                        DrawPendingTile(column, cellRect);
                    }
                    else
                    {
                        DrawBoardTile(new BoardCell(column, row), cellRect, cellSize);
                    }
                }
            }
            GUI.EndGroup();

            if (!_gameOver)
            {
                var uiScale = GetUiScale();
                var gap = 12f * uiScale;
                var buttonWidth = (boardRect.width - gap) * 0.5f;
                var buttonHeight = 56f * uiScale;
                var buttonY = Mathf.Min(
                    boardRect.yMax + 10f * uiScale,
                    Screen.height - buttonHeight - 10f * uiScale);
                if (GUI.Button(
                        new Rect(boardRect.x, buttonY, buttonWidth, buttonHeight),
                        "New game",
                        _secondaryButtonStyle))
                {
                    StartNewRun();
                }

                var previousEnabled = GUI.enabled;
                GUI.enabled = !_manualRaise && !IsFallAnimating && !_interaction.IsDragging;
                if (GUI.Button(
                        new Rect(boardRect.x + buttonWidth + gap, buttonY, buttonWidth, buttonHeight),
                        "Raise row",
                        _primaryButtonStyle))
                {
                    _manualRaise = true;
                    _status = "Raising…";
                }
                GUI.enabled = previousEnabled;
            }

            if (_gameOver)
            {
                DrawGameOverDialog();
            }
        }

        private static Rect GetCellRect(int column, int row, float boardHeight, float cellSize, float risePixels)
        {
            return new Rect(
                column * cellSize,
                boardHeight - (row + 1) * cellSize - risePixels,
                cellSize,
                cellSize);
        }

        private static void DrawCellBackground(Rect cellRect)
        {
            DrawSolidRect(
                new Rect(cellRect.x + 1f, cellRect.y + 1f, cellRect.width - 2f, cellRect.height - 2f),
                new Color(0.17f, 0.21f, 0.29f));
        }

        private void DrawBoardTile(BoardCell cell, Rect cellRect, float cellSize)
        {
            var tileId = _board.GetTile(cell);
            if (tileId == SwipeBoard.EmptyTile)
            {
                return;
            }

            var fallOffsetRows = GetFallOffsetRows(cell);
            cellRect.y -= fallOffsetRows * cellSize;

            var selected = _interaction.SelectedCell == cell;
            if (selected)
            {
                DrawSolidRect(
                    new Rect(cellRect.x + 2f, cellRect.y + 2f, cellRect.width - 4f, cellRect.height - 4f),
                    new Color(1f, 0.95f, 0.58f));
            }

            var inset = selected ? 6f : 4f;
            var tileRect = new Rect(cellRect.x + inset, cellRect.y + inset, cellRect.width - inset * 2f, cellRect.height - inset * 2f);
            DrawSolidRect(tileRect, TileColors[tileId]);
            GUI.Label(tileRect, tileId.ToString(), _tileStyle);
        }

        private void DrawPendingTile(int column, Rect cellRect)
        {
            var tileId = _pendingBottomRow[column];
            var tileRect = new Rect(cellRect.x + 4f, cellRect.y + 4f, cellRect.width - 8f, cellRect.height - 8f);
            DrawSolidRect(tileRect, TileColors[tileId]);
            GUI.Label(tileRect, tileId.ToString(), _tileStyle);
        }

        private void DrawGameOverDialog()
        {
            DrawSolidRect(new Rect(0f, 0f, Screen.width, Screen.height), new Color(0f, 0f, 0f, 0.68f));

            var uiScale = GetUiScale();
            var dialogWidth = Mathf.Min(Screen.width * 0.88f, 420f * uiScale);
            var dialogHeight = 280f * uiScale;
            var dialogRect = new Rect(
                (Screen.width - dialogWidth) * 0.5f,
                (Screen.height - dialogHeight) * 0.5f,
                dialogWidth,
                dialogHeight);

            var shadowOffset = 6f * uiScale;
            GUI.Box(
                new Rect(dialogRect.x, dialogRect.y + shadowOffset, dialogRect.width, dialogRect.height),
                GUIContent.none,
                _dialogShadowStyle);
            GUI.Box(dialogRect, GUIContent.none, _dialogBackgroundStyle);
            GUI.Label(
                new Rect(
                    dialogRect.x + 24f * uiScale,
                    dialogRect.y + 30f * uiScale,
                    dialogRect.width - 48f * uiScale,
                    48f * uiScale),
                "Game over",
                _dialogTitleStyle);
            GUI.Label(
                new Rect(
                    dialogRect.x + 24f * uiScale,
                    dialogRect.y + 86f * uiScale,
                    dialogRect.width - 48f * uiScale,
                    30f * uiScale),
                "Score " + _score,
                _dialogScoreStyle);
            GUI.Label(
                new Rect(
                    dialogRect.x + 24f * uiScale,
                    dialogRect.y + 122f * uiScale,
                    dialogRect.width - 48f * uiScale,
                    28f * uiScale),
                "Your stack reached the ceiling",
                _dialogCaptionStyle);

            if (GUI.Button(
                    new Rect(
                        dialogRect.x + 24f * uiScale,
                        dialogRect.yMax - 82f * uiScale,
                        dialogRect.width - 48f * uiScale,
                        58f * uiScale),
                    "Restart",
                    _primaryButtonStyle))
            {
                StartNewRun();
            }
        }

        private static void DrawSolidRect(Rect rect, Color color)
        {
            var previousColor = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = previousColor;
        }

        private void ProcessTouch(Touch touch)
        {
            switch (touch.phase)
            {
                case TouchPhase.Began:
                    BeginPointer(touch.fingerId, touch.position);
                    break;
                case TouchPhase.Moved:
                case TouchPhase.Stationary:
                    MovePointer(touch.fingerId, touch.position);
                    break;
                case TouchPhase.Ended:
                    EndPointer(touch.fingerId, false);
                    break;
                case TouchPhase.Canceled:
                    EndPointer(touch.fingerId, true);
                    break;
            }
        }

        private void ProcessGuiMouse(Event guiEvent)
        {
            if (_gameOver || IsFallAnimating || Input.touchCount > 0 || guiEvent.button != 0)
            {
                return;
            }

            var screenPosition = new Vector2(guiEvent.mousePosition.x, Screen.height - guiEvent.mousePosition.y);
            if (guiEvent.type == EventType.MouseDown && BeginPointer(MousePointerId, screenPosition))
            {
                guiEvent.Use();
            }
            else if (guiEvent.type == EventType.MouseDrag && _interaction.IsDragging)
            {
                MovePointer(MousePointerId, screenPosition);
                guiEvent.Use();
            }
            else if (guiEvent.type == EventType.MouseUp && _interaction.IsDragging)
            {
                EndPointer(MousePointerId, false);
                guiEvent.Use();
            }
        }

        private bool BeginPointer(int pointerId, Vector2 screenPosition)
        {
            var local = ToBoardLocal(screenPosition);
            if (_interaction.Begin(pointerId, local.x, local.y))
            {
                _status = "Block selected";
                return true;
            }

            return false;
        }

        private void MovePointer(int pointerId, Vector2 screenPosition)
        {
            var local = ToBoardLocal(screenPosition);
            var fell = false;
            var moves = _interaction.Move(pointerId, local.x, local.y, move =>
            {
                if (!HasEmptyBelow(move.To))
                {
                    return true;
                }

                fell = true;
                return false;
            });

            if (fell)
            {
                _interaction.Cancel();
                var result = ResolveBoard();
                if (result.TotalCleared == 0)
                {
                    _status = "Block fell";
                }

                return;
            }

            if (moves.Count > 0)
            {
                _status = moves.Count == 1 ? "1 swap" : moves.Count + " swaps";
            }
        }

        private bool HasEmptyBelow(BoardCell cell)
        {
            for (var row = 0; row < cell.Row; row += 1)
            {
                if (_board.GetTile(new BoardCell(cell.Column, row)) == SwipeBoard.EmptyTile)
                {
                    return true;
                }
            }

            return false;
        }

        private void EndPointer(int pointerId, bool canceled)
        {
            if (canceled)
            {
                _interaction.Cancel();
                _status = "Canceled";
            }
            else if (_interaction.End(pointerId))
            {
                var result = ResolveBoard();
                if (result.TotalCleared == 0)
                {
                    _status = "No match";
                }
            }
        }

        private Vector2 ToBoardLocal(Vector2 screenPosition)
        {
            var boardRect = GetBoardRect();
            var guiY = Screen.height - screenPosition.y;
            var cellSize = boardRect.width / Columns;
            return new Vector2(
                screenPosition.x - boardRect.x,
                boardRect.yMax - guiY - _riser.Progress * cellSize);
        }

        private Rect GetBoardRect()
        {
            var availableWidth = Mathf.Max(120f, Screen.width - 32f);
            var availableHeight = Mathf.Max(240f, Screen.height - 220f);
            var cellSize = Mathf.Floor(Mathf.Min(availableWidth / Columns, availableHeight / Rows));
            var width = cellSize * Columns;
            var height = cellSize * Rows;
            var x = (Screen.width - width) * 0.5f;
            var y = Mathf.Max(104f, (Screen.height - height) * 0.5f - 10f);
            return new Rect(x, y, width, height);
        }

        private void AdvanceRise(float normalizedDistance)
        {
            var result = _riser.Advance(_board, _pendingBottomRow, normalizedDistance);
            if (result == RiseAdvanceResult.CeilingHit)
            {
                _interaction.Cancel();
                _manualRaise = false;
                _gameOver = true;
                _status = "Hit the ceiling • reset to retry";
                return;
            }

            if (result == RiseAdvanceResult.RowCommitted)
            {
                _manualRaise = false;
                var resolution = ResolveBoard();
                _pendingBottomRow = _runGenerator.CreateNextRow();
                if (resolution.TotalCleared == 0)
                {
                    _status = "Stack rose";
                }
            }
            else if (HasTileInTopRow())
            {
                _status = "Ceiling warning";
            }
        }

        private ResolutionResult ResolveBoard()
        {
            var before = CaptureBoard();
            var result = BoardResolver.Resolve(_board);
            _score += result.Score;
            StartFallAnimation(before);

            if (result.ChainDepth > 1)
            {
                _status = result.ChainDepth + "× chain • +" + result.Score;
            }
            else if (result.TotalCleared > 0)
            {
                _status = "Cleared " + result.TotalCleared + " • +" + result.Score;
            }

            return result;
        }

        private int[,] CaptureBoard()
        {
            var snapshot = new int[Columns, Rows];
            for (var row = 0; row < Rows; row += 1)
            {
                for (var column = 0; column < Columns; column += 1)
                {
                    snapshot[column, row] = _board.GetTile(new BoardCell(column, row));
                }
            }

            return snapshot;
        }

        private void StartFallAnimation(int[,] before)
        {
            _fallOriginRows.Clear();
            var maximumDistance = 0;

            for (var column = 0; column < Columns; column += 1)
            {
                var usedOrigins = new bool[Rows];
                for (var finalRow = 0; finalRow < Rows; finalRow += 1)
                {
                    var tileId = _board.GetTile(new BoardCell(column, finalRow));
                    if (tileId == SwipeBoard.EmptyTile)
                    {
                        continue;
                    }

                    var originRow = FindFallOrigin(before, usedOrigins, column, finalRow, tileId);
                    if (originRow < 0)
                    {
                        continue;
                    }

                    usedOrigins[originRow] = true;
                    if (originRow <= finalRow)
                    {
                        continue;
                    }

                    _fallOriginRows[new BoardCell(column, finalRow)] = originRow;
                    maximumDistance = Mathf.Max(maximumDistance, originRow - finalRow);
                }
            }

            _fallElapsed = 0f;
            _fallDuration = maximumDistance == 0
                ? 0f
                : Mathf.Min(0.55f, MinimumFallSeconds + maximumDistance * FallSecondsPerRow);
        }

        private static int FindFallOrigin(
            int[,] before,
            bool[] usedOrigins,
            int column,
            int finalRow,
            int tileId)
        {
            for (var originRow = finalRow; originRow < Rows; originRow += 1)
            {
                if (!usedOrigins[originRow] && before[column, originRow] == tileId)
                {
                    return originRow;
                }
            }

            return -1;
        }

        private float GetFallOffsetRows(BoardCell cell)
        {
            if (!IsFallAnimating || !_fallOriginRows.TryGetValue(cell, out var originRow))
            {
                return 0f;
            }

            var progress = Mathf.Clamp01(_fallElapsed / _fallDuration);
            var gravityProgress = progress * progress;
            return (originRow - cell.Row) * (1f - gravityProgress);
        }

        private bool HasTileInTopRow()
        {
            for (var column = 0; column < Columns; column += 1)
            {
                if (_board.GetTile(new BoardCell(column, Rows - 1)) != SwipeBoard.EmptyTile)
                {
                    return true;
                }
            }

            return false;
        }

        private bool IsFallAnimating => _fallOriginRows.Count > 0 && _fallElapsed < _fallDuration;

        private void StartNewRun()
        {
            StartRunWithSeed(System.Guid.NewGuid().GetHashCode());
        }

        public void StartRunWithSeed(int seed)
        {
            _runSeed = seed;
            _board = new SwipeBoard(Columns, Rows);
            _runGenerator = new SeededRunGenerator(seed, Columns, TileColors.Length - 1);
            _riser = new ContinuousStackRiser(CeilingTravelFraction);
            _score = 0;
            _gameOver = false;
            _manualRaise = false;
            _fallOriginRows.Clear();
            _fallElapsed = 0f;
            _fallDuration = 0f;
            var initialRows = _runGenerator.CreateInitialRows(FilledRows);
            for (var row = 0; row < FilledRows; row += 1)
            {
                for (var column = 0; column < Columns; column += 1)
                {
                    _board.SetTile(new BoardCell(column, row), initialRows[column, row]);
                }
            }

            _pendingBottomRow = _runGenerator.CreateNextRow();

            var boardRect = GetBoardRect();
            var cellSize = boardRect.width / Columns;
            _interaction = new DragInteractionController(_board, cellSize, cellSize);
            _status = "Drag blocks to match 3";
            Debug.Log("Swipe Stack run seed: " + _runSeed);
        }

        private void EnsureStyles()
        {
            var uiScale = GetUiScale();
            if (_tileStyle != null && Mathf.Abs(_styleScale - uiScale) < 0.01f)
            {
                return;
            }

            _styleScale = uiScale;

            _tileStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 18,
                fontStyle = FontStyle.Bold,
            };
            _tileStyle.normal.textColor = Color.white;

            _titleStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 28,
                fontStyle = FontStyle.Bold,
            };
            _titleStyle.normal.textColor = Color.white;

            _statusStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 16,
            };
            _statusStyle.normal.textColor = new Color(0.76f, 0.82f, 0.92f);

            _secondaryButtonStyle = CreateButtonStyle(
                new Color(0.16f, 0.21f, 0.31f),
                new Color(0.21f, 0.27f, 0.39f),
                uiScale);
            _primaryButtonStyle = CreateButtonStyle(
                new Color(0.24f, 0.48f, 0.95f),
                new Color(0.19f, 0.39f, 0.82f),
                uiScale);

            _dialogBackgroundStyle = CreatePanelStyle(new Color(0.10f, 0.14f, 0.22f, 1f));
            _dialogShadowStyle = CreatePanelStyle(new Color(0f, 0f, 0f, 0.34f));

            _dialogTitleStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = Mathf.RoundToInt(30f * uiScale),
                fontStyle = FontStyle.Bold,
            };
            _dialogTitleStyle.normal.textColor = Color.white;

            _dialogScoreStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = Mathf.RoundToInt(20f * uiScale),
                fontStyle = FontStyle.Bold,
            };
            _dialogScoreStyle.normal.textColor = new Color(0.84f, 0.89f, 0.98f);

            _dialogCaptionStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = Mathf.RoundToInt(15f * uiScale),
            };
            _dialogCaptionStyle.normal.textColor = new Color(0.66f, 0.73f, 0.84f);
        }

        private static GUIStyle CreateButtonStyle(Color normalColor, Color pressedColor, float uiScale)
        {
            var style = new GUIStyle(GUI.skin.button)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = Mathf.RoundToInt(18f * uiScale),
                fontStyle = FontStyle.Bold,
                border = new RectOffset(22, 22, 22, 22),
                padding = new RectOffset(12, 12, 4, 4),
            };
            style.normal.background = CreateRoundedTexture(normalColor);
            style.hover.background = CreateRoundedTexture(normalColor);
            style.active.background = CreateRoundedTexture(pressedColor);
            style.focused.background = style.normal.background;
            style.normal.textColor = Color.white;
            style.hover.textColor = Color.white;
            style.active.textColor = Color.white;
            style.focused.textColor = Color.white;
            return style;
        }

        private static GUIStyle CreatePanelStyle(Color color)
        {
            var style = new GUIStyle
            {
                border = new RectOffset(22, 22, 22, 22),
            };
            style.normal.background = CreateRoundedTexture(color);
            return style;
        }

        private static Texture2D CreateRoundedTexture(Color color)
        {
            const int size = 64;
            const float radius = 18f;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                hideFlags = HideFlags.HideAndDontSave,
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear,
            };

            var pixels = new Color[size * size];
            var half = size * 0.5f;
            var inner = half - radius;
            for (var y = 0; y < size; y += 1)
            {
                for (var x = 0; x < size; x += 1)
                {
                    var dx = Mathf.Max(Mathf.Abs(x + 0.5f - half) - inner, 0f);
                    var dy = Mathf.Max(Mathf.Abs(y + 0.5f - half) - inner, 0f);
                    pixels[y * size + x] = dx * dx + dy * dy <= radius * radius
                        ? color
                        : new Color(color.r, color.g, color.b, 0f);
                }
            }

            texture.SetPixels(pixels);
            texture.Apply();
            return texture;
        }

        private static float GetUiScale()
        {
            return Mathf.Clamp(Screen.width / 390f, 1f, 2.25f);
        }
    }
}
