using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed;
    private Camera mainCam;
    private Vector2 targetPos;
    void Start()
    {
        mainCam = Camera.main;
    }

    void Update()
    {
        MoveOnclick();
    }

    private void MoveOnclick()
    {
        if (Input.GetMouseButtonDown(0))
        {
            targetPos = mainCam.ScreenToWorldPoint(Input.mousePosition);
        }
        transform.position = Vector2.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);
    }
}
