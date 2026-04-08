using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ItemProto
{
    public string name;

    public int minLevel;
    public int maxLevel;

    public Vector2Int size;
    public List<Vector2Int> shape;

    [SerializeField]
    List<Sprite> _spritePerLevel;

    public Sprite GetSpriteForLevel(int level)
    {
        if (level < minLevel || level > maxLevel)
        {
            Debug.LogError($"Level {level} is out of bounds for item proto {name}");
            return null;
        }
        int index = level - minLevel;
        if (index >= _spritePerLevel.Count)
        {
            Debug.LogError($"Not enough sprites for item proto {name} at level {level}");
            return null;
        }
        return _spritePerLevel[index];
    }

    public void OnValidate()
    {
        minLevel = Mathf.Clamp(minLevel, 1, 10);
        maxLevel = Mathf.Clamp(maxLevel, minLevel, 10);

        size.x = Mathf.Clamp(size.x, 1, 5);
        size.y = Mathf.Clamp(size.y, 1, 5);

        _spritePerLevel ??= new List<Sprite>();
        int levelsCount = maxLevel - minLevel + 1;
        int adjustLength = levelsCount - _spritePerLevel.Count;

        if (adjustLength > 0)
        {
            for (int i = 0; i < adjustLength; i++)
            {
                _spritePerLevel.Add(null);
            }
        }
        else if (adjustLength < 0)
        {
            _spritePerLevel.RemoveRange(_spritePerLevel.Count + adjustLength, -adjustLength);
        }

        for (int i = 0; i < _spritePerLevel.Count; i++)
        {
            if (_spritePerLevel[i] == null)
            {
                Debug.LogError($"Sprite for level {i} is null in item proto {name}");
            }
        }

        shape ??= new List<Vector2Int>();
        if (shape.Count == 0)
        {
            shape.Add(new Vector2Int(0, 0));
            Debug.LogError($"Shape in item proto {name} was empty; assigning first cell as shape");
        }
    }
}
