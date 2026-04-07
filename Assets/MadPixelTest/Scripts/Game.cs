using UnityEngine;

public class Game : MonoBehaviour
{
    [SerializeField] InventoryConfig inventoryConfig;
    [SerializeField] InventoryPresenter inventoryPresenter;

    private void Awake()
    {
        var inventory = new Inventory(inventoryConfig.gridSize);
        inventory.AddFreeItem(inventoryConfig.CreateItemByName("Knife"));
        inventory.AddFreeItem(inventoryConfig.CreateItemByName("Axe"));

        inventoryPresenter.Construct(inventory);
    }
}
