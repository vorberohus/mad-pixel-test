using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

[ExecuteAlways]
public class InventoryPresenter : GridPresenter
{
    [SerializeField] RectTransform canvasTransform;
    [SerializeField] InventoryConfig inventoryConfig;
    [SerializeField] ItemPresenter itemPresenterPrefab;
    [SerializeField] RectTransform itemSlotsParent;
    [SerializeField] RectTransform trashRect;

    Inventory _inventory;
    bool _isNewInventory;

    readonly List<ItemPresenter> _items = new();
    readonly Dictionary<Item, ItemPresenter> _itemPresentersByItem = new();
    readonly Dictionary<Item, RectTransform> _slotByItem = new();

    Color _stageColor = Color.yellow;

    bool IsLayoutDirty =>
        _inventory == null ||
        _isNewInventory ||
        _currentCellSize != inventoryConfig.cellSize ||
        _curretGridSize != _inventory.Size;

    public void Construct(Inventory inventory)
    {
        if (_inventory != null)
        {
            _inventory.ItemAdded -= OnItemAdded;
            _inventory.ItemDestroyed -= OnItemDestroyed;
            _inventory.ItemPicked -= OnItemPicked;
            _inventory.ItemMovedToSlot -= OnItemMovedToSlot;
        }

        _inventory = inventory;
        _isNewInventory = true;

        _inventory.ItemAdded += OnItemAdded;
        _inventory.ItemDestroyed += OnItemDestroyed;
        _inventory.ItemPicked += OnItemPicked;
        _inventory.ItemMovedToSlot += OnItemMovedToSlot;
    }

    void OnItemMovedToSlot(Item item)
    {
        CreateSlotForItem(item);
        StartCoroutine(UpdateSlots());
    }

    void OnItemDestroyed(Item item)
    {
        RemoveSlot(item);

        if (_itemPresentersByItem.Remove(item, out var itemPresenter))
        {
            _items.Remove(itemPresenter);
            Destroy(itemPresenter.gameObject);
        }
    }

    void OnItemAdded(Item item)
    {
        if (_itemPresentersByItem.ContainsKey(item))
            return;

        AddItemPresenter(item);
        OnItemMovedToSlot(item);
    }

    ItemPresenter AddItemPresenter(Item item)
    {
        var itemPresenter = Instantiate(itemPresenterPrefab, canvasTransform);
        itemPresenter.Construct(item, inventoryConfig);
        _items.Add(itemPresenter);
        _itemPresentersByItem.Add(item, itemPresenter);

        itemPresenter.BeginDrag += ItemPresenter_BeginDrag;
        itemPresenter.Drag += ItemPresenter_Drag;
        itemPresenter.EndDrag += ItemPresenter_EndDrag;

        return itemPresenter;
    }

    void OnItemPicked(Item item) => RemoveSlot(item);

    Tween _trashShowAnimation;
    Tween _trashHideAnimation;

    void Start()
    {
        _trashShowAnimation = trashRect.DOAnchorPos(new Vector2(0, 0), .5f)
            .SetAutoKill(false)
            .Pause();
        _trashHideAnimation = trashRect.DOAnchorPos(new Vector2(0, -200), .35f)
            .SetAutoKill(false)
            .Pause();

        UpdateLayout();
    }

    void Update()
    {
        if (IsLayoutDirty)
        {
            UpdateLayout();
        }

        UpdateGrid();
    }

    void UpdateGrid()
    {
        for (int y = 0; y < _curretGridSize.y; y++)
        {
            for (int x = 0; x < _curretGridSize.x; x++)
            {
                UpdateCell(x, y);
            }
        }

        foreach (var stagedCellCoords in _inventory.StagedCells)
        {
            if (_inventory.GetCellStateAt(stagedCellCoords.x, stagedCellCoords.y) == Inventory.CellState.Blocked)
                continue;

            TrySetCellColorAtPosition(stagedCellCoords, _stageColor);
        }
    }

    void UpdateCell(int x, int y)
    {
        switch (_inventory.GetCellStateAt(x, y))
        {
            case Inventory.CellState.Empty:
                TrySetCellColorAtPosition(new Vector2Int(x, y), Color.indianRed);
                break;
            case Inventory.CellState.Blocked:
                TrySetCellColorAtPosition(new Vector2Int(x, y), Color.clear);
                break;
            case Inventory.CellState.Occupied:
                TrySetCellColorAtPosition(new Vector2Int(x, y), Color.blue);
                break;
            default:
                TrySetCellColorAtPosition(new Vector2Int(x, y), Color.red);
                break;
        }
    }

    void InitInventory()
    {
        for (int i = 0; i < _items.Count; i++)

            Destroy(_items[i].gameObject);

        _items.Clear();
        _itemPresentersByItem.Clear();

        foreach (var item in _inventory.AllItems)
        {
            var itemPresenter = AddItemPresenter(item);

            if (_inventory.TryGetItemGridCoords(item, out var itemGridCoords))
            {
                if (GridCoordsToCanvasAnchoredPosition(itemGridCoords, out var anchoredPos))
                {
                    itemPresenter.SetAnchorPosition(anchoredPos, true);
                }
            }
        }

        InitSlots();
    }

    void InitSlots()
    {
        foreach (var (_, slot) in _slotByItem)
        {
            Destroy(slot.gameObject);
        }
        _slotByItem.Clear();

        foreach (var itemInSlot in _inventory.ItemsInSlots)
        {
            CreateSlotForItem(itemInSlot);
        }

        StartCoroutine(UpdateSlots());
    }

    IEnumerator UpdateSlots()
    {
        yield return new WaitForEndOfFrame();

        foreach (var (itemInSlot, slot) in _slotByItem)
        {
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasTransform, slot.position, null, out var anchoredPos))
            {
                var itemPresenter = _itemPresentersByItem[itemInSlot];
                itemPresenter.SetAnchorPosition(anchoredPos, false);
            }
        }
    }

    void CreateSlotForItem(Item itemInSlot)
    {
        var slotGo = new GameObject("Slot", typeof(RectTransform));
        slotGo.transform.SetParent(itemSlotsParent);

        var slotRect = slotGo.GetComponent<RectTransform>();
        slotRect.sizeDelta = _itemPresentersByItem[itemInSlot].GetSizeDelta() * .75f;
        _slotByItem.Add(itemInSlot, slotRect);
    }

    void RemoveSlot(Item item)
    {
        if (_slotByItem.Remove(item, out var slot))
        {
            Destroy(slot.gameObject);
            StartCoroutine(UpdateSlots());
        }
    }

    void ItemPresenter_BeginDrag(ItemPresenter itemPresenter, PointerEventData pointerEvent)
    {
        _inventory.PickItem(itemPresenter.Item);

        var worldTopLeft = itemPresenter.GetWorldTopLeftCorner();
        var gridCoords = WorldPointToGridCellCoords(worldTopLeft);

        StageItemToGrid(itemPresenter, gridCoords);

        _trashHideAnimation.Pause();
        _trashShowAnimation.Rewind();
        _trashShowAnimation.Play();
    }

    void ItemPresenter_Drag(ItemPresenter itemPresenter, PointerEventData pointerEvent)
    {
        var worldTopLeft = itemPresenter.GetWorldTopLeftCorner();
        var gridCoords = WorldPointToGridCellCoords(worldTopLeft);

        StageItemToGrid(itemPresenter, gridCoords);
    }

    void ItemPresenter_EndDrag(ItemPresenter itemPresenter, PointerEventData pointerEvent)
    {
        if (RectTransformUtility.RectangleContainsScreenPoint(trashRect, pointerEvent.position))
        {
            _inventory.DestroyItem(itemPresenter.Item);
        }
        else
        {
            var worldTopLeft = itemPresenter.GetWorldTopLeftCorner();
            var gridCoords = WorldPointToGridCellCoords(worldTopLeft);

            if (_inventory.CommitItemToGrid(itemPresenter.Item, gridCoords.x, gridCoords.y))
            {
                if (GridCoordsToCanvasAnchoredPosition(gridCoords, out var anchoredPos))
                {
                    itemPresenter.SetAnchorPosition(anchoredPos, true);
                }
            }
        }

        _trashShowAnimation.Pause();
        _trashHideAnimation.Rewind();
        _trashHideAnimation.Play();
    }

    void StageItemToGrid(ItemPresenter itemPresenter, Vector2Int gridCoords)
    {
        var canStage = _inventory.TryFitItemToGrid(itemPresenter.Item, gridCoords.x, gridCoords.y);
        _stageColor = canStage ? Color.green : Color.yellow;
    }

    void UpdateLayout()
    {
        _currentCellSize = inventoryConfig.cellSize;

        if (_inventory == null)
        {
            _curretGridSize = inventoryConfig.defaultGridSize;
            _inventory = new Inventory(_curretGridSize.x, _curretGridSize.y, 4);
        }
        else
        {
            _curretGridSize = _inventory.Size;
        }

        ClearGridCells();
        CreateGridCells();

        if (_isNewInventory)
        {
            InitInventory();
            _isNewInventory = false;
        }
    }

    bool GridCoordsToCanvasAnchoredPosition(Vector2Int gridCoords, out Vector2 anchoredPosition)
    {
        return RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasTransform, GridCoordsToWorldPoint(gridCoords), null, out anchoredPosition);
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

    bool TrySetCellColorAtPosition(Vector2Int gridCoords, Color color)
    {
        if (!TryGetCellAtPosition(gridCoords, out var cell))
            return false;

        cell.SetColor(color);

        return true;
    }
}