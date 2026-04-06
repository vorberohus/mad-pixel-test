using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[ExecuteAlways]
public class InventoryPresenter : MonoBehaviour
{
    [SerializeField] InventoryConfig inventoryConfig;
    [SerializeField] RectTransform grid;
    [SerializeField] RectTransform gridCellsParent;
    [SerializeField] GridCellPresenter gridCellPrefab;
    [SerializeField] InputActionReference pointerActionRef;

    InputAction _pointerAction;
    InventoryGrid _inventoryGrid;
    Vector2 _currentCellSize;
    Vector2Int _curretGridSize;
    List<GridCellPresenter> _gridCells = new();

    bool IsLayoutDirty =>
        _currentCellSize != inventoryConfig.cellSize ||
        _curretGridSize != inventoryConfig.gridSize ||
        _inventoryGrid == null;

    void Awake()
    {
        _pointerAction = pointerActionRef.action;
    }

    void Start()
    {
        UpdateLayout();
    }

    void Update()
    {
        if (IsLayoutDirty)
        {
            _currentCellSize = inventoryConfig.cellSize;
            _curretGridSize = inventoryConfig.gridSize;

            UpdateLayout();
        }

        var gridCoords = ScreenPointToGridCellCoords(_pointerAction.ReadValue<Vector2>());

        for (int y = 0; y < _curretGridSize.y; y++)
        {
            for (int x = 0; x < _curretGridSize.x; x++)
            {
                TrySetCellColorAtPosition(new Vector2Int(x, y), Color.white);
            }
        }

        TrySetCellColorAtPosition(gridCoords, Color.rebeccaPurple);
    }

    Vector2Int ScreenPointToGridCellCoords(Vector2 screenPoint)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(grid, screenPoint, null, out var pointerUICoords);
        var adjustedX = pointerUICoords.x + grid.sizeDelta.x * grid.pivot.x;
        var adjustedY = -pointerUICoords.y + grid.sizeDelta.y * grid.pivot.y;
        var pointerUIAdjustedTopLeftCoords = new Vector2(adjustedX, adjustedY);
        var gridX = Mathf.FloorToInt(pointerUIAdjustedTopLeftCoords.x / _currentCellSize.x);
        var gridY = Mathf.FloorToInt(pointerUIAdjustedTopLeftCoords.y / _currentCellSize.y);

        var gridCoords = new Vector2Int(gridX, gridY);
        return gridCoords;
    }

    void UpdateLayout()
    {
        var gridSize = _curretGridSize;
        var cellSize = _currentCellSize;

        _inventoryGrid = new InventoryGrid(gridSize.x, gridSize.y);
        grid.sizeDelta = new Vector2(cellSize.x * gridSize.x, cellSize.y * gridSize.y);

        ClearGridCells();
        CreateGridCells();
    }

    bool TryGetCellAtPosition(Vector2Int gridCoords, out GridCellPresenter cell)
    {
        cell = null;
        if (!_inventoryGrid.AreCoordsInBounds(gridCoords))
        {
            return false;
        }

        cell = _gridCells[GetCellIndexAtPosition(gridCoords)];

        return true;
    }

    int GetCellIndexAtPosition(Vector2Int gridCoords)
    {
        return gridCoords.y * _curretGridSize.x + gridCoords.x;
    }

    bool TrySetCellColorAtPosition(Vector2Int gridCoords, Color color)
    {
        if (!TryGetCellAtPosition(gridCoords, out var cell))
            return false;

        cell.SetColor(color);

        return true;
    }

    void CreateGridCells()
    {
        for (int yCoord = 0; yCoord < _curretGridSize.y; yCoord++)
            for (int xCoord = 0; xCoord < _curretGridSize.x; xCoord++)
            {
                var gridCell = Instantiate(gridCellPrefab, gridCellsParent);
                gridCell.SetPosition(new Vector2(xCoord * _currentCellSize.x, -yCoord * _currentCellSize.y));
                gridCell.SetSize(_currentCellSize);

                _gridCells.Add(gridCell);
            }
    }

    void ClearGridCells()
    {
        var childCount = gridCellsParent.childCount;
#if UNITY_EDITOR        
        for (int i = 0; i < childCount; i++)
            DestroyImmediate(gridCellsParent.GetChild(0).gameObject);
#else
        for (int i = 0; i < childCount; i++)
            Destroy(gridBackground.GetChild(0).gameObject);
#endif
        _gridCells.Clear();

    }
}
