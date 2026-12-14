using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed;
    private Camera mainCam;
    private Vector2 targetPos;
    private bool isOnRange = false;
    void Start()
    {
        mainCam = Camera.main;
        transform.position = targetPos;
    }

    void Update()
    {
        MoveOnclick();
        if (isOnRange == true)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                Debug.Log("He interactuado");
            }
        }
    }

    private void MoveOnclick()
    {
        if (Input.GetMouseButtonDown(0))
        {
            targetPos = mainCam.ScreenToWorldPoint(Input.mousePosition);
            targetPos.y = transform.position.y;
        }
        if ((Vector2)transform.position != targetPos)
        {
            transform.position = Vector2.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("InteractableItem"))
        {
            isOnRange = true;
            Debug.Log("He colisionado");
        }
    }
}
