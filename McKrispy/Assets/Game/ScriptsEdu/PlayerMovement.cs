using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed;
    private Camera mainCam;
    private Vector2 targetPos;
    void Start()
    {
        mainCam = Camera.main;
        transform.position = targetPos;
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
            //targetPos.y = transform.position.y;
        }
        if ((Vector2)transform.position != targetPos)
        {
            transform.position = Vector2.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);
        }
    }
}
