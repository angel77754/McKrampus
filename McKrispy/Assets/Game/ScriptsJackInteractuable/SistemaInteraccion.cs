using UnityEngine;

public class SistemaInteraccion : MonoBehaviour
{


    public SpriteRenderer itemSprite;
    public Color highlightedColor = Color.yellow;
    private Color originalColor = Color.white;
    private bool isOnRange = false;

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

    /// <summary>
    /// Checks if Player is in range of the object in order to interact with it
    /// </summary>
    /// <param name="other"></param>
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isOnRange = true;
            Debug.Log("He interactuado");
        }
    }
}







