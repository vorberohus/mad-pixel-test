using System.Collections.Generic;
using UnityEngine;

public class GridPresenter : MonoBehaviour
{
    [SerializeField] protected RectTransform grid;
    [SerializeField] RectTransform gridCellsParent;
    [SerializeField] GridCellPresenter gridCellPresenterPrefab;

    protected Vector2 _currentCellSize;
    protected Vector2Int _curretGridSize;

    protected readonly List<GridCellPresenter> _gridCells = new();

    protected Vector2Int ScreenPointToGridCellCoords(Vector2 screenPoint)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(grid, screenPoint, null, out var localPoint);
        return LocalPointToGridCellCoords(localPoint);
    }

    protected Vector2Int WorldPointToGridCellCoords(Vector3 worldPoint)
    {
        var localPoint = grid.InverseTransformPoint(worldPoint);
        return LocalPointToGridCellCoords(localPoint);
    }

    protected Vector2Int LocalPointToGridCellCoords(Vector2 localPoint)
    {
        var adjustedX = localPoint.x + grid.sizeDelta.x * grid.pivot.x;
        var adjustedY = -localPoint.y + grid.sizeDelta.y * grid.pivot.y;
        var pointerUIAdjustedTopLeftCoords = new Vector2(adjustedX, adjustedY);
        var gridX = Mathf.FloorToInt(pointerUIAdjustedTopLeftCoords.x / _currentCellSize.x);
        var gridY = Mathf.FloorToInt(pointerUIAdjustedTopLeftCoords.y / _currentCellSize.y);

        var gridCoords = new Vector2Int(gridX, gridY);
        return gridCoords;
    }

    protected Vector3 GridCoordsToWorldPoint(Vector2Int gridCoords)
    {
        return grid.TransformPoint(GridCoordsToLocalPoint(gridCoords));
    }

    protected Vector2 GridCoordsToLocalPoint(Vector2Int gridCoords)
    {
        var x = gridCoords.x * _currentCellSize.x;
        var y = -gridCoords.y * _currentCellSize.y;
        var adjustedX = x - grid.sizeDelta.x * grid.pivot.x;
        var adjustedY = y + grid.sizeDelta.y * grid.pivot.y;
        var localPoint = new Vector2(adjustedX, adjustedY);
        return localPoint;
    }

    protected int GetCellIndexAtPosition(Vector2Int gridCoords)
    {
        return gridCoords.y * _curretGridSize.x + gridCoords.x;
    }

    protected void CreateGridCells() => CreateGridCells(Color.indianRed, 1f);

    protected void CreateGridCells(Color color, float cellSizeScaler)
    {
        var gridOffset = new Vector2(-_curretGridSize.x * _currentCellSize.x * .5f, _curretGridSize.y * _currentCellSize.y * .5f);
        var cellOffset = new Vector2(_currentCellSize.x * .5f, -_currentCellSize.y * .5f);
        var offset = gridOffset + cellOffset;

        for (int yCoord = 0; yCoord < _curretGridSize.y; yCoord++)
            for (int xCoord = 0; xCoord < _curretGridSize.x; xCoord++)
            {
                var pos = offset + new Vector2(xCoord * _currentCellSize.x, -yCoord * _currentCellSize.y);
                var gridCell = Instantiate(gridCellPresenterPrefab, gridCellsParent);

                gridCell.SetPosition(pos);
                gridCell.SetSize(_currentCellSize * cellSizeScaler);
                gridCell.SetColor(color);

                _gridCells.Add(gridCell);
            }

        var uiSizeX = _curretGridSize.x * _currentCellSize.x;
        var uiSizeY = _curretGridSize.y * _currentCellSize.y;
        grid.sizeDelta = new Vector2(uiSizeX, uiSizeY);
    }

    protected void ClearGridCells()
    {

#if UNITY_EDITOR
        var childCount = gridCellsParent.childCount;
        for (int i = 0; i < childCount; i++)
            DestroyImmediate(gridCellsParent.GetChild(0).gameObject);
#else
        foreach (Transform child in gridCellsParent)
        {
            Destroy(child.gameObject);
        }        
#endif
        _gridCells.Clear();

    }
}
