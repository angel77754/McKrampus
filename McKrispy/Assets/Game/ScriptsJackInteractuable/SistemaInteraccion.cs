using UnityEngine;

public class SistemaInteraccion : MonoBehaviour
{
    LayerMask mask;
    // Marcador de distancia
    public float distance = 50;
    GameObject ultimoReconocido = null;
    void Start()
    {
        //Objeto que se usara para que sobresalga cuando detecte
        mask = LayerMask.GetMask("ObjetoSobresalientePrueba", "Player");

    }



    void Update()
    {
        // Para reconocer el objeto interactuable
        RaycastHit Hit;
        if (Physics.Raycast(transform.position, transform.TransformDirection(Vector3.forward), out Hit, distance))
        {

            Deselect();
            SelectedObject(Hit.transform);
            if (Hit.collider.tag == "ObjetoInteractivoPrueba")
            {
                if (Input.GetMouseButtonDown(0))
                {
                    Hit.collider.transform.GetComponent<ObjetoInteractivo>().ActiveObject();
                    Debug.Log("Se ha interactuado");
                }
            }

            Debug.DrawRay(transform.position, transform.TransformDirection(Vector3.forward) * distance, Color.red);
        }

        else
        {
            Deselect();
        }
    }

    void SelectedObject(Transform transform)
    {
        transform.GetComponent<MeshRenderer>().material.color = Color.black;
        ultimoReconocido = transform.gameObject;
    }

    void Deselect()
    {
        //Funci�n para deseleccionar el objeto interactuable
        if (ultimoReconocido)
        {
            ultimoReconocido.GetComponent<Renderer>().material.color = Color.white;
            ultimoReconocido = null;
        }
    }
}
