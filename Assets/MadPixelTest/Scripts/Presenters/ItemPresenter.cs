using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ItemPresenter : GridPresenter
{
    public event Action<ItemPresenter, PointerEventData> BeginDrag;
    public event Action<ItemPresenter, PointerEventData> Drag;
    public event Action<ItemPresenter, PointerEventData> EndDrag;

    [SerializeField] Image icon;
    [SerializeField] RectTransform rectTransform;
    [SerializeField] DragNotifier dragNotifier;
    [SerializeField] TMP_Text debugText;

    public Item Item => _item;
    public RectTransform Rect => rectTransform;

    Item _item;
    Vector2 _anchorPosition;
    float _snapTime;
    bool _isDirty;
    Tween _moveToAnchor;
    readonly Vector3[] _worldCorners = new Vector3[4];

    InventoryConfig _inventoryConfig;

    public void Construct(Item item, InventoryConfig inventoryConfig)
    {
        _item = item;
        _inventoryConfig = inventoryConfig;

        _snapTime = inventoryConfig.itemSnapAnimationTime;
        _currentCellSize = inventoryConfig.cellSize;
        _curretGridSize = _item.Proto.size;

        ClearGridCells();
        CreateGridCells(Color.clear, .75f);

        DebugColorItemByLevel();
        OnUpgraded(_item, _item.Level);
        _item.Upgraded += OnUpgraded;
    }

    public Vector3 GetWorldTopLeftCorner()
    {
        rectTransform.GetWorldCorners(_worldCorners);
        return _worldCorners[1];
    }

    public void SetAnchorPosition(Vector2 position, bool applyOffset)
    {
        if (applyOffset)
        {
            var halfSize = rectTransform.rect.size * .5f;
            _anchorPosition = position + new Vector2(halfSize.x, -halfSize.y);
        }
        else
        {
            _anchorPosition = position;
        }
        _isDirty = true;
    }

    public Vector2 GetSizeDelta()
    {
        return rectTransform.sizeDelta;
    }

    void OnEnable()
    {
        dragNotifier.BeginDrag += DragNotifier_BeginDrag;
        dragNotifier.EndDrag += DragNotifier_EndDrag;
        dragNotifier.Drag += DragNotifier_Drag;
    }

    void OnDisable()
    {
        dragNotifier.BeginDrag -= DragNotifier_BeginDrag;
        dragNotifier.EndDrag -= DragNotifier_EndDrag;
        dragNotifier.Drag -= DragNotifier_Drag;
    }

    void OnDestroy()
    {
        if (_item != null)
            _item.Upgraded -= OnUpgraded;

        _moveToAnchor?.Kill();
    }

    void OnUpgraded(Item item, int level)
    {
        icon.sprite = _item.GetSprite();
        DebugColorItemByLevel();
    }

    void DragNotifier_BeginDrag(PointerEventData pointerEvent)
    {
        _moveToAnchor?.Kill();

        MoveOnDrag(pointerEvent);
        BeginDrag?.Invoke(this, pointerEvent);
    }

    void DragNotifier_Drag(PointerEventData pointerEvent)
    {
        MoveOnDrag(pointerEvent);
        Drag?.Invoke(this, pointerEvent);
    }

    void DragNotifier_EndDrag(PointerEventData pointerEvent)
    {
        MoveOnDrag(pointerEvent);
        EndDrag?.Invoke(this, pointerEvent);
        MoveToAnchor();
    }

    void DebugColorItemByLevel()
    {
        int colorId = _item.Level - _item.Proto.minLevel;
        Color color;

        if (colorId >= 0 && colorId < _inventoryConfig.debugLevelColors.Count)
            color = _inventoryConfig.debugLevelColors[colorId];
        else
            color = Color.purple;

        foreach (var coords in _item.Proto.shape)
        {
            _gridCells[GetCellIndexAtPosition(coords)].SetColor(color);
        }

        debugText.text = $"{Item.Proto.name} level: <color=red>{Item.Level}</color>";
    }

    void MoveOnDrag(PointerEventData pointerEvent)
    {
        if (!RectTransformUtility.ScreenPointToWorldPointInRectangle(rectTransform, pointerEvent.position, null, out var worldPoint))
            return;

        rectTransform.position = worldPoint;
    }

    void MoveToAnchor()
    {
        _moveToAnchor = rectTransform.DOAnchorPos(_anchorPosition, _snapTime).OnKill(() => _moveToAnchor = null);
    }

    void Update()
    {
        if (!_isDirty)
            return;

        MoveToAnchor();
        _isDirty = false;
    }
}
