using UnityEngine;

public class HighlightItems : MonoBehaviour
{
    public SpriteRenderer itemSprite;
    public Color highlightedColor = Color.yellow;
    private Color originalColor = Color.white;

    void Start()
    {
        itemSprite = GetComponentInChildren<SpriteRenderer>();
        if (itemSprite != null) originalColor = itemSprite.color;
    }

    private void OnMouseEnter()
    {
        if (itemSprite != null) itemSprite.color = highlightedColor;
    }

    private void OnMouseExit()
    {
        if (itemSprite != null) itemSprite.color = originalColor;
    }
}
