using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed;
    private Camera mainCam;
    private Vector2 targetPos;
    private Vector2 screenBounds;
    private float playerHalfWidth;
    private float playerHalfHeight;
    private bool isHoldingKnife = false;

    private GameObject clickedTarget;
    private GameObject knife;
    void Start()
    {
        mainCam = Camera.main;
        targetPos = transform.position;
        screenBounds = Camera.main.ScreenToWorldPoint(new Vector2(Screen.width, Screen.height));
        GetPlayerHalfSize();
        knife = GameObject.FindGameObjectWithTag("Knife");
        knife.SetActive(false);
    }

    void Update()
    {
        MoveOnclick();
    }

    /// <summary>
    /// Gets half the size of the child component Sprite Renderer
    /// </summary>
    private void GetPlayerHalfSize()
    {
        playerHalfWidth = GetComponentInChildren<SpriteRenderer>().bounds.extents.x;
        playerHalfHeight = GetComponentInChildren<SpriteRenderer>().bounds.extents.y;
    }

    /// <summary>
    /// Sets the screen boundary to Screen width and height + or - half the sprite size
    /// </summary>
    private void SetScreenBoundaries()
    {
        float camLimitX = Mathf.Clamp(targetPos.x, -screenBounds.x + playerHalfWidth, screenBounds.x - playerHalfWidth);
        float camLimitY = Mathf.Clamp(targetPos.y, -screenBounds.y + playerHalfHeight, screenBounds.y - playerHalfHeight);
        targetPos.x = camLimitX;
        targetPos.y = camLimitY;
    }

    /// <summary>
    /// Controls Player movement on mouse click
    /// </summary>
    private void MoveOnclick()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector2 mouseWorldPos = mainCam.ScreenToWorldPoint(Input.mousePosition);
            RaycastHit2D hit = Physics2D.Raycast(mouseWorldPos, Vector2.zero);
            if (hit.collider != null)
            {
                clickedTarget = hit.collider.gameObject;
                targetPos = hit.transform.position;
            }
            else
            {
                clickedTarget = null;
                targetPos = mouseWorldPos;
            }
        }
        SetScreenBoundaries();
        transform.position = Vector2.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryInteraction(other);
    }

    /// <summary>
    /// If player is already inside the item collider, fires the interaction if clicked on it
    /// </summary>
    /// <param name="other"></param>
    private void OnTriggerStay2D(Collider2D other)
    {
        TryInteraction(other);
    }

    /// <summary>
    /// Checks if Player is in range of the object in order to interact with it
    /// </summary>
    /// <param name="other"></param>
    private void TryInteraction(Collider2D other)
    {
        if (clickedTarget == null || other.gameObject != clickedTarget) return;

        if (other.CompareTag("Knife"))
        {
            Debug.Log("You picked up the knife");
            isHoldingKnife = true;
            knife.SetActive(false);
            // Aquí cambiaríamos el sprite del player por el del player+cuchillo
            clickedTarget = null;
        }

        if (other.CompareTag("Child") && isHoldingKnife == false)
        {
            Debug.Log("Child killed you | Game Over");
            GameManager.gmInstance.CheckCompleted();
            clickedTarget = null;
        }
        else if (other.CompareTag("Child") && isHoldingKnife == true)
        {
            Debug.Log("You killed the child");
            GameManager.gmInstance.CheckCompleted();
            clickedTarget = null;
        }

        if (other.CompareTag("Fridge") && isHoldingKnife == false)
        {
            Debug.Log("The child is traumatized | Game Over");
            GameManager.gmInstance.CheckCompleted();
            clickedTarget = null;
        }
        else if (other.CompareTag("Fridge") && isHoldingKnife == true)
        {
            Debug.Log("The child is happy! | Level Completed");
            GameManager.gmInstance.CheckCompleted();
            clickedTarget = null;
        }

        if (other.CompareTag("Oven"))
        {
            Debug.Log("You turned on/off the oven");
            // Hay que meter una función de toggle para encender o apagar el horno
            clickedTarget = null;
        }

        if (other.CompareTag("Table"))
        {
            Debug.Log("You found the knife");
            // Aquí se abriría el cajón y aparecería el sprite del cuchillo
            knife.SetActive(true);
            clickedTarget = null;
        }
    }
}
