using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Game : MonoBehaviour
{
    [SerializeField] InventoryConfig inventoryConfig;
    [SerializeField] InventoryPresenter inventoryPresenter;
    [SerializeField] Button debugAddRandomItem;
    [SerializeField] Button nextInventory;
    [SerializeField] CanvasGroup errorMessageUI;
    [SerializeField] TMP_Text errorText;

    readonly List<Inventory> _inventories = new();
    Inventory ActiveInventory => _inventories[_activeInventoryId];
    int _activeInventoryId;

    Tween _errorMessageFade;

    private void Awake()
    {
        Application.targetFrameRate = 60;

        var inventory1 = new Inventory(new Vector2Int(3, 3), 3);
        inventory1.TryAddItem(inventoryConfig.CreateItemByName("Knife"));
        inventory1.TryAddItem(inventoryConfig.CreateItemByName("Knife"));

        var inventory2 = new Inventory(new Vector2Int(3, 4), 4);
        inventory2.TryAddItem(inventoryConfig.CreateItemByName("Sword"));
        inventory2.TryAddItem(inventoryConfig.CreateItemByName("Axe"));
        inventory2.TryAddItem(inventoryConfig.CreateItemByName("Axe"));

        var inventory3 = new Inventory(new Vector2Int(4, 4), 5);
        inventory3.TryAddItem(inventoryConfig.CreateItemByName("Boomerang"));
        inventory3.TryAddItem(inventoryConfig.CreateItemByName("Knife"));
        inventory3.TryAddItem(inventoryConfig.CreateItemByName("Sword"));
        inventory3.BlockCell(0, 0);
        inventory3.BlockCell(3, 0);
        inventory3.BlockCell(0, 3);
        inventory3.BlockCell(3, 3);

        _inventories.Add(inventory1);
        _inventories.Add(inventory2);
        _inventories.Add(inventory3);
        _activeInventoryId = 0;

        inventoryPresenter.Construct(ActiveInventory);

        debugAddRandomItem.onClick.AddListener(DebugAddRandomItem);
        nextInventory.onClick.AddListener(DebugNextInventory);
    }

    void DebugAddRandomItem()
    {
        if (!ActiveInventory.TryAddItem(inventoryConfig.CreateRandomItem()))
        {
            errorText.text = $"No room left!\n Max item count is {ActiveInventory.MaxItems}";
            errorMessageUI.alpha = 1f;

            if (_errorMessageFade != null && _errorMessageFade.IsActive())
                _errorMessageFade.Kill();

            _errorMessageFade = errorMessageUI.DOFade(0f, 3f)
                .SetEase(Ease.InQuad)
                .OnKill(() => _errorMessageFade = null);
        }
    }

    void DebugNextInventory()
    {
        _activeInventoryId = (_activeInventoryId + 1) % _inventories.Count;
        inventoryPresenter.Construct(ActiveInventory);
    }
}
