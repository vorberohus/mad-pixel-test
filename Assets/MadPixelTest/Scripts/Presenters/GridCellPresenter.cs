using UnityEngine;
using UnityEngine.UI;

public class GridCellPresenter : MonoBehaviour
{
    [SerializeField] RectTransform rectTransform;
    [SerializeField] Image background;

    public void SetPosition(Vector2 newPosition)
    {
        var sizeDelta = rectTransform.sizeDelta;
        var pivot = rectTransform.pivot;

        rectTransform.anchoredPosition = newPosition;// + new Vector2(sizeDelta.x, -sizeDelta.y);
    }

    public void SetSize(Vector2 newSize)
    {
        rectTransform.sizeDelta = newSize;
    }

    public void SetFit()
    {
        background.color = Color.green;
    }

    public void SetNoFit()
    {
        background.color = Color.yellow;
    }

    public void SetBlocked()
    {
        gameObject.SetActive(false);
    }

    public void SetColor(Color newColor)
    {
        background.color = newColor;
    }
}
