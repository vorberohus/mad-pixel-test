using System;
using System.Collections.Generic;
using UnityEngine;

public class Inventory
{
    public event Action<Item> ItemAdded;
    public event Action<Item> ItemDestroyed;
    public event Action<Item> ItemPicked;
    public event Action<Item> ItemMovedToSlot;

    public int MaxItems => _maxItems;
    public Vector2Int Size => new(_sizeX, _sizeY);
    public int SizeX => _sizeX;
    public int SizeY => _sizeY;

    readonly int _sizeX;
    readonly int _sizeY;
    readonly int _maxItems;

    public IReadOnlyList<Vector2Int> StagedCells => _stagedCells;
    public IReadOnlyCollection<Item> AllItems => _allItems;
    public IReadOnlyCollection<Item> ItemsInSlots => _itemsInSlots;

    readonly List<CellState> _cells = new();
    readonly List<Vector2Int> _stagedCells = new();

    readonly Dictionary<Vector2Int, Item> _coordsToItem = new();
    readonly Dictionary<Item, Vector2Int> _itemToCoords = new(); // top left corner
    readonly HashSet<Item> _itemsInSlots = new();
    readonly HashSet<Item> _allItems = new();

    public Inventory(int sizeX, int sizeY, int maxItems)
    {
        _sizeX = sizeX;
        _sizeY = sizeY;

        _maxItems = Mathf.Max(0, maxItems);

        _cells.Clear();
        for (int i = 0; i < _sizeY * _sizeX; i++)
            _cells.Add(CellState.Empty);
    }

    public Inventory(Vector2Int size, int maxItems) : this(size.x, size.y, maxItems)
    {
    }

    public bool AreCoordsInBounds(int x, int y)
    {
        return x >= 0 && x < _sizeX && y >= 0 && y < _sizeY;
    }

    public bool AreCoordsInBounds(Vector2Int coords) => AreCoordsInBounds(coords.x, coords.y);

    public bool IsCellBlocked(int x, int y)
    {
        if (!AreCoordsInBounds(x, y))
            return true;

        var id = GetCellIndexAtPosition(x, y);
        return _cells[id] == CellState.Blocked;
    }

    public bool IsCellOccupied(int x, int y)
    {
        if (!AreCoordsInBounds(x, y))
            return false;

        return _cells[GetCellIndexAtPosition(x, y)] == CellState.Occupied;
    }

    public CellState GetCellStateAt(int x, int y)
    {
        if (!AreCoordsInBounds(x, y))
            return CellState.Blocked;

        return _cells[GetCellIndexAtPosition(x, y)];
    }

    public bool TryAddItem(Item item)
    {
        if (_allItems.Count >= _maxItems)
            return false;

        _itemsInSlots.Add(item);
        _allItems.Add(item);

        ItemAdded?.Invoke(item);

        return true;
    }

    public bool TryGetItemGridCoords(Item item, out Vector2Int coords)
    {
        return _itemToCoords.TryGetValue(item, out coords);
    }

    public bool TryFitItemToGrid(Item item, int x, int y)
    {
        bool result = true;
        var offset = new Vector2Int(x, y);
        _stagedCells.Clear();

        foreach (var itemCellCoords in item.Proto.shape)
        {
            var testCoords = itemCellCoords + offset;
            result &= !IsCellBlocked(testCoords.x, testCoords.y);

            if (AreCoordsInBounds(testCoords.x, testCoords.y))
            {
                _stagedCells.Add(testCoords);
            }
        }

        return result;
    }

    public bool CommitItemToGrid(Item item, int x, int y)
    {
        if (!_allItems.Contains(item))
            return false;

        bool result = TryFitItemToGrid(item, x, y);
        var offset = new Vector2Int(x, y);

        if (result)
        {
            if (!TryUpgradeItemOnGrid(offset, item))
            {
                ReplaceItemsCoveredBy(offset, item);
                _itemToCoords.Add(item, offset);
            }
        }
        else
        {
            if (_itemsInSlots.Add(item))
                ItemMovedToSlot?.Invoke(item);
        }

        _stagedCells.Clear();

        return result;
    }

    public void DestroyItem(Item item)
    {
        RemoveItemFromGrid(item);
        _itemsInSlots.Remove(item);
        _allItems.Remove(item);

        ItemDestroyed?.Invoke(item);
    }

    public void BlockCell(int x, int y)
    {
        if (!AreCoordsInBounds(x, y))
            return;

        var id = GetCellIndexAtPosition(x, y);
        _cells[id] = CellState.Blocked;

        // remove item if cell is occupied
    }

    public void PickItem(Item item)
    {
        RemoveItemFromGrid(item);
        _itemsInSlots.Remove(item);

        ItemPicked?.Invoke(item);
    }

    public void RemoveItemFromGrid(Item item)
    {
        if (_itemToCoords.Remove(item, out var offset))
        {
            foreach (var shapePoint in item.Proto.shape)
            {
                var coords = shapePoint + offset;
                _coordsToItem.Remove(coords);
                _cells[GetCellIndexAtPosition(coords.x, coords.y)] = CellState.Empty;
            }
        }
    }

    bool TryUpgradeItemOnGrid(Vector2Int offset, Item item)
    {
        Item itemOnGrid;
        if (!_coordsToItem.TryGetValue(offset, out itemOnGrid))
        {
            foreach (var shapePoint in item.Proto.shape)
            {
                var testPoint = offset + shapePoint;
                if (_coordsToItem.TryGetValue(testPoint, out itemOnGrid))
                    break;
            }
        }
        if (itemOnGrid == null)
            return false;

        if (_itemToCoords.TryGetValue(itemOnGrid, out var coords) &&
                coords == offset &&
                itemOnGrid.IsTheSameAs(item))
        {
            DestroyItem(item);
            itemOnGrid.Upgrade();
            return true;
        }

        return false;
    }

    void ReplaceItemsCoveredBy(Vector2Int offset, Item item)
    {
        foreach (var shapePoint in item.Proto.shape)
        {
            var replaceCoords = shapePoint + offset;
            if (_coordsToItem.Remove(replaceCoords, out var removedItem))
            {
                RemoveItemFromGrid(removedItem);

                if (_itemsInSlots.Add(removedItem))
                {
                    ItemMovedToSlot?.Invoke(removedItem);
                }
            }

            _coordsToItem.Add(replaceCoords, item);
            _cells[GetCellIndexAtPosition(replaceCoords.x, replaceCoords.y)] = CellState.Occupied;
        }
    }


    int GetCellIndexAtPosition(int x, int y)
    {
        return y * _sizeX + x;
    }

    public enum CellState
    {
        Empty,
        Blocked,
        Occupied
    };
}
