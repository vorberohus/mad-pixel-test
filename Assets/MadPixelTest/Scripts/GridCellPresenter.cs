using UnityEngine;
using UnityEngine.UI;

public class GridCellPresenter : MonoBehaviour
{
    [SerializeField] RectTransform rectTransform;
    [SerializeField] Image background;

    public void SetPosition(Vector2 newPosition)
    {
        rectTransform.anchoredPosition = newPosition;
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
