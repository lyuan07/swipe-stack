const columns = 6;
const rows = 12;
const boardElement = document.querySelector("#board");
const statusElement = document.querySelector("#status");
const resetButton = document.querySelector("#reset");

let board = [];
let activeDrag = null;

function makeBoard() {
  return Array.from({ length: rows }, (_, row) =>
    Array.from({ length: columns }, (_, column) => {
      if (row >= 7) return 0;
      return ((column * 2 + row * 3) % 5) + 1;
    }),
  );
}

function resetBoard() {
  board = makeBoard();
  activeDrag = null;
  statusElement.textContent = "Ready";
  render();
}

function render() {
  const fragment = document.createDocumentFragment();

  for (let displayRow = rows - 1; displayRow >= 0; displayRow -= 1) {
    for (let column = 0; column < columns; column += 1) {
      const cell = document.createElement("div");
      const tileId = board[displayRow][column];
      cell.className = "cell";
      cell.dataset.column = String(column);
      cell.dataset.row = String(displayRow);

      if (
        activeDrag &&
        activeDrag.column === column &&
        activeDrag.row === displayRow
      ) {
        cell.classList.add("selected");
      }

      if (tileId !== 0) {
        const tile = document.createElement("div");
        tile.className = `tile tile-${tileId}`;
        tile.setAttribute("aria-hidden", "true");
        cell.append(tile);
      }

      fragment.append(cell);
    }
  }

  boardElement.replaceChildren(fragment);
}

function beginDrag(event) {
  if (activeDrag) return;

  const cell = event.target.closest(".cell");
  if (!cell) return;

  const column = Number(cell.dataset.column);
  const row = Number(cell.dataset.row);
  if (board[row][column] === 0) return;

  const boardRect = boardElement.getBoundingClientRect();
  const cellWidth = boardRect.width / columns;
  const localX = event.clientX - boardRect.left;
  const tileCenterX = (column + 0.5) * cellWidth;

  activeDrag = {
    pointerId: event.pointerId,
    column,
    row,
    offsetX: localX - tileCenterX,
  };

  boardElement.setPointerCapture(event.pointerId);
  statusElement.textContent = "Block selected";
  render();
  event.preventDefault();
}

function moveDrag(event) {
  if (!activeDrag || activeDrag.pointerId !== event.pointerId) return;

  const boardRect = boardElement.getBoundingClientRect();
  const cellWidth = boardRect.width / columns;
  const localX = event.clientX - boardRect.left;
  const draggedCenterX = localX - activeDrag.offsetX;
  const targetColumn = clamp(Math.floor(draggedCenterX / cellWidth), 0, columns - 1);
  const direction = Math.sign(targetColumn - activeDrag.column);
  let swaps = 0;

  while (activeDrag.column !== targetColumn) {
    const neighbor = activeDrag.column + direction;
    const selectedTile = board[activeDrag.row][activeDrag.column];
    board[activeDrag.row][activeDrag.column] = board[activeDrag.row][neighbor];
    board[activeDrag.row][neighbor] = selectedTile;
    activeDrag.column = neighbor;
    swaps += 1;
  }

  if (swaps > 0) {
    navigator.vibrate?.(8);
    statusElement.textContent = swaps === 1 ? "1 swap" : `${swaps} swaps`;
    render();
  }

  event.preventDefault();
}

function endDrag(event) {
  if (!activeDrag || activeDrag.pointerId !== event.pointerId) return;

  activeDrag = null;
  statusElement.textContent = "Released";
  render();
  event.preventDefault();
}

function clamp(value, minimum, maximum) {
  return Math.min(maximum, Math.max(minimum, value));
}

boardElement.addEventListener("pointerdown", beginDrag);
boardElement.addEventListener("pointermove", moveDrag);
boardElement.addEventListener("pointerup", endDrag);
boardElement.addEventListener("pointercancel", endDrag);
resetButton.addEventListener("click", resetBoard);

resetBoard();

