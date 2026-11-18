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

        private void Awake()
        {
            Application.targetFrameRate = 60;
            ResetBoard();
        }

        private void Update()
        {
            if (Input.touchCount > 0)
            {
                ProcessTouch(Input.GetTouch(0));
            }
        }

        private void OnGUI()
        {
            ProcessGuiMouse(Event.current);
            EnsureStyles();
            var boardRect = GetBoardRect();
            var cellSize = boardRect.width / Columns;

            DrawSolidRect(new Rect(0f, 0f, Screen.width, Screen.height), new Color(0.045f, 0.065f, 0.11f));

            GUI.Label(new Rect(16f, 14f, Screen.width - 32f, 40f), "Swipe Stack", _titleStyle);
            GUI.Label(new Rect(16f, 54f, Screen.width - 32f, 28f), _status, _statusStyle);

            DrawSolidRect(
                new Rect(boardRect.x - 6f, boardRect.y - 6f, boardRect.width + 12f, boardRect.height + 12f),
                new Color(0.09f, 0.12f, 0.18f));

            for (var row = 0; row < Rows; row += 1)
            {
                for (var column = 0; column < Columns; column += 1)
                {
                    var cell = new BoardCell(column, row);
                    var cellRect = new Rect(
                        boardRect.x + column * cellSize,
                        boardRect.yMax - (row + 1) * cellSize,
                        cellSize,
                        cellSize);

                    DrawCell(cell, cellRect);
                }
            }

            var buttonWidth = Mathf.Min(180f, Screen.width - 32f);
            if (GUI.Button(new Rect((Screen.width - buttonWidth) * 0.5f, boardRect.yMax + 16f, buttonWidth, 42f), "Reset board"))
            {
                ResetBoard();
            }
        }

        private void DrawCell(BoardCell cell, Rect cellRect)
        {
            DrawSolidRect(
                new Rect(cellRect.x + 1f, cellRect.y + 1f, cellRect.width - 2f, cellRect.height - 2f),
                new Color(0.17f, 0.21f, 0.29f));

            var tileId = _board.GetTile(cell);
            if (tileId == SwipeBoard.EmptyTile)
            {
                return;
            }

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
            if (Input.touchCount > 0 || guiEvent.button != 0)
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
            var moves = _interaction.Move(pointerId, local.x, local.y);
            if (moves.Count > 0)
            {
                _status = moves.Count == 1 ? "1 swap" : moves.Count + " swaps";
            }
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
                _status = "Released";
            }
        }

        private Vector2 ToBoardLocal(Vector2 screenPosition)
        {
            var boardRect = GetBoardRect();
            var guiY = Screen.height - screenPosition.y;
            return new Vector2(screenPosition.x - boardRect.x, boardRect.yMax - guiY);
        }

        private Rect GetBoardRect()
        {
            var availableWidth = Mathf.Max(120f, Screen.width - 32f);
            var availableHeight = Mathf.Max(240f, Screen.height - 170f);
            var cellSize = Mathf.Floor(Mathf.Min(availableWidth / Columns, availableHeight / Rows));
            var width = cellSize * Columns;
            var height = cellSize * Rows;
            var x = (Screen.width - width) * 0.5f;
            var y = Mathf.Max(90f, (Screen.height - height) * 0.5f - 10f);
            return new Rect(x, y, width, height);
        }

        private void ResetBoard()
        {
            _board = new SwipeBoard(Columns, Rows);
            for (var row = 0; row < FilledRows; row += 1)
            {
                for (var column = 0; column < Columns; column += 1)
                {
                    _board.SetTile(new BoardCell(column, row), ((column * 2 + row * 3) % 5) + 1);
                }
            }

            var boardRect = GetBoardRect();
            var cellSize = boardRect.width / Columns;
            _interaction = new DragInteractionController(_board, cellSize, cellSize);
            _status = "Ready";
        }

        private void EnsureStyles()
        {
            if (_tileStyle != null)
            {
                return;
            }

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
        }
    }
}
