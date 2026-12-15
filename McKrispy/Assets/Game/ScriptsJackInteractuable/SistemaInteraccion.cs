using UnityEngine;

public class SistemaInteraccion : MonoBehaviour
{


    public SpriteRenderer itemSprite;
    public Color highlightedColor = Color.yellow;
    private Color originalColor = Color.white;

    void Start()
    {
        itemSprite = GetComponentInChildren<SpriteRenderer>();
    }

    private void OnMouseOver()
    {
        itemSprite.material.color = highlightedColor;
    }

    private void OnMouseExit()
    {
        itemSprite.material.color = originalColor;
    }
}







