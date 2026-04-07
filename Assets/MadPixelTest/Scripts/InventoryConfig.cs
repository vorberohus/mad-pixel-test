using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "InventoryConfig", menuName = "GameConfig/Inventory", order = 1)]
public class InventoryConfig : ScriptableObject
{
    public Vector2 cellSize;
    public Vector2Int gridSize;
    public List<ItemProto> itemProtos;

    public Item CreateRandomItem()
    {
        return new Item(itemProtos[Random.Range(0, itemProtos.Count)]);
    }

    public Item CreateItemByName(string name)
    {
        var proto = itemProtos.Find((item) => item.name == name);
        return new Item(proto);
    }

    private void OnValidate()
    {
        gridSize.x = Mathf.Clamp(gridSize.x, 3, 50);
        gridSize.y = Mathf.Clamp(gridSize.y, 3, 50);

        itemProtos ??= new List<ItemProto>();
        foreach (var itemProto in itemProtos)
        {
            itemProto.OnValidate();
        }
    }
}
