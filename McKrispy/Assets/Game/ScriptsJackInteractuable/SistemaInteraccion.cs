using UnityEngine;

public class SistemaInteraccion : MonoBehaviour
{


    public Renderer item;
    public Color colorHighlight = Color.yellow;

    private Material materialOriginal;
    private Material materialHighlight;

    private bool mouseHover = false;

    void Start()
    {
        materialOriginal = item.material;

        materialHighlight = new Material(materialOriginal);
        materialHighlight.color = colorHighlight;
    }

    void OnMouseEnter()
    {
        mouseHover = true;
    }

    void OnMouseExit()
    {
        mouseHover = false;
    }

    void Update()
    {
        // para hacer que el cursor destaque el objeto cuando este sobre el cursor
        if (Input.GetMouseButton(0) && mouseHover)
        {
            item.material = materialHighlight;
        }
        else
        {
            item.material = materialOriginal;

        }
    }
}







