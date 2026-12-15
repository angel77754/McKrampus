using UnityEngine;

public class SistemaInteraccion : MonoBehaviour
{
    

    public Renderer objeto;
    public Color colorHighlight = Color.yellow;

    private Material materialOriginal;
    private Material materialHighlight;

    private bool cursorEncima = false;

    void Start()
    {
        materialOriginal = objeto.material;

        materialHighlight = new Material(materialOriginal);
        materialHighlight.color = colorHighlight;
    }

    void OnMouseEnter()
    {
        cursorEncima = true;
    }

    void OnMouseExit()
    {
        cursorEncima = false;
    }

    void Update()
    {
        // para hacer que el cursor destaque el objeto cuando este sobre el cursor
        if (Input.GetMouseButton(0) && cursorEncima)
        {
            objeto.material = materialHighlight;
        }
        else
        {
            objeto.material = materialOriginal;
           
        }
    }
}

    





