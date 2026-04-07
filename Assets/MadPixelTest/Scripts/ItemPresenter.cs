using UnityEngine;
using UnityEngine.UI;

public class ItemPresenter : GridPresenter
{
    [SerializeField] Image icon;
    [SerializeField] RectTransform rectTransform;

    Item _item;

    public void Construct(Item item, Vector2 cellSize)
    {
        _item = item;
        _currentCellSize = cellSize;
        _curretGridSize = _item.Proto.size;

        ClearGridCells();
        CreateGridCells();
    }

    public void SetTargetPosition()
    {
    }
}
