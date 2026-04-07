using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[ExecuteAlways]
public class InventoryPresenter : GridPresenter
{
    [SerializeField] Transform canvasTransform;
    [SerializeField] InventoryConfig inventoryConfig;
    [SerializeField] InputActionReference pointerActionRef;
    [SerializeField] ItemPresenter itemPresenterPrefab;

    InputAction _pointerAction;
    Inventory _inventory;
    bool _isNewInventory;

    readonly List<ItemPresenter> _items = new();

    public void Construct(Inventory inventory)
    {
        _inventory = inventory;
        _isNewInventory = true;
    }

    bool IsLayoutDirty =>
        _inventory == null ||
        _isNewInventory ||
        _currentCellSize != inventoryConfig.cellSize ||
        _curretGridSize != _inventory.Size;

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

    void UpdateItems()
    {
        for (int i = 0; i < _items.Count; i++)
            Destroy(_items[i]);
        _items.Clear();

        foreach (var item in _inventory.AllItems)
        {
            var itemPresenter = Instantiate(itemPresenterPrefab, canvasTransform);
            itemPresenter.Construct(item, inventoryConfig.cellSize);
            _items.Add(itemPresenter);
        }
    }

    void UpdateLayout()
    {
        _currentCellSize = inventoryConfig.cellSize;

        if (_inventory == null)
        {
            _curretGridSize = inventoryConfig.gridSize;
            _inventory = new Inventory(_curretGridSize.x, _curretGridSize.y);
        }
        else
        {
            _curretGridSize = _inventory.Size;
        }

        ClearGridCells();
        CreateGridCells();

        if (_isNewInventory)
        {
            UpdateItems();
            _isNewInventory = false;
        }
    }

    bool TryGetCellAtPosition(Vector2Int gridCoords, out GridCellPresenter cell)
    {
        cell = null;
        if (!_inventory.AreCoordsInBounds(gridCoords))
        {
            return false;
        }

        var cellIndex = GetCellIndexAtPosition(gridCoords);
        if (cellIndex >= _gridCells.Count)
            return false;

        cell = _gridCells[cellIndex];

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
}

public class GridPresenter : MonoBehaviour
{
    [SerializeField] RectTransform grid;
    [SerializeField] RectTransform gridCellsParent;
    [SerializeField] GridCellPresenter gridCellPresenterPrefab;

    protected Vector2 _currentCellSize;
    protected Vector2Int _curretGridSize;

    protected readonly List<GridCellPresenter> _gridCells = new();

    protected Vector2Int ScreenPointToGridCellCoords(Vector2 screenPoint)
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

    protected void CreateGridCells()
    {
        for (int yCoord = 0; yCoord < _curretGridSize.y; yCoord++)
            for (int xCoord = 0; xCoord < _curretGridSize.x; xCoord++)
            {
                var gridCell = Instantiate(gridCellPresenterPrefab, gridCellsParent);
                gridCell.SetPosition(new Vector2(xCoord * _currentCellSize.x, -yCoord * _currentCellSize.y));
                gridCell.SetSize(_currentCellSize);

                _gridCells.Add(gridCell);
            }

        var uiSizeX = _curretGridSize.x * _currentCellSize.x;
        var uiSizeY = _curretGridSize.y * _currentCellSize.y;
        grid.sizeDelta = new Vector2(uiSizeX, uiSizeY);
    }

    protected void ClearGridCells()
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
