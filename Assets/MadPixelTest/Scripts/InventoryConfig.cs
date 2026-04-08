using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "InventoryConfig", menuName = "GameConfig/Inventory", order = 1)]
public class InventoryConfig : ScriptableObject
{
    [Header("Dimentions")]
    public Vector2 cellSize;
    public Vector2Int defaultGridSize;
    [Header("Items")]
    public List<ItemProto> itemProtos;
    public List<Color> debugLevelColors;
    public float itemSnapAnimationTime;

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
        defaultGridSize.x = Mathf.Clamp(defaultGridSize.x, 3, 50);
        defaultGridSize.y = Mathf.Clamp(defaultGridSize.y, 3, 50);

        itemProtos ??= new List<ItemProto>();
        foreach (var itemProto in itemProtos)
        {
            itemProto.OnValidate();
        }
    }
}
