using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "InventoryConfig", menuName = "GameConfig/Inventory", order = 1)]
public class InventoryConfig : ScriptableObject
{
    public Vector2 cellSize;
    public Vector2Int gridSize;
    public List<ItemProto> itemProtos;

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
