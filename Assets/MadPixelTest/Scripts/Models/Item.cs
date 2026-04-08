using System;
using UnityEngine;

public class Item
{
    public event Action<Item, int> Upgraded;

    public readonly ItemProto Proto;
    public int Level;

    public Sprite GetSprite() => Proto.GetSpriteForLevel(Level);

    public Item(ItemProto proto)
    {
        Proto = proto;
        Level = Proto.minLevel;
    }

    public void Upgrade()
    {
        Level = Mathf.Clamp(Level + 1, Proto.minLevel, Proto.maxLevel);

        Upgraded?.Invoke(this, Level);
    }

    public bool IsTheSameAs(Item other)
    {
        return other.Level == Level && other.Proto == Proto;
    }
}
