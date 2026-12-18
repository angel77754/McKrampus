using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed;
    [SerializeField] private Animator animator;
    private SpriteRenderer playerSprite;
    private Camera mainCam;
    private Vector2 targetPos;
    private Vector2 screenBounds;
    private float playerHalfWidth;
    private float playerHalfHeight;
    public bool isHoldingKnife { get; private set; } = false;
    public bool isHoldingStick { get; private set; } = false;
    public bool isHoldingGun { get; private set; } = false;
    public bool isHoldingKey { get; private set; } = false;

    private GameObject clickedTarget;
    void Start()
    {
        mainCam = Camera.main;
        targetPos = transform.position;
        screenBounds = Camera.main.ScreenToWorldPoint(new Vector2(Screen.width, Screen.height));
        GetPlayerHalfSize();
        playerSprite = GetComponentInChildren<SpriteRenderer>();
        isHoldingGun = false;
        gameObject.SetActive(true);
    }

    void Update()
    {
        if (GameManager.gmInstance != null && GameManager.gmInstance._isTransitioning)
        {
            Debug.Log("Cant move");
            StopMovement();
            return;
        }
        else if (GameManager.gmInstance != null && !GameManager.gmInstance._isTransitioning)
        {
            Debug.Log("Can move now");
            MoveOnclick();
        }
    }

    /// <summary>
    /// Sets the holding knife boolean to true
    /// </summary>
    public void PickUpKnife()
    {
        isHoldingKnife = true;
    }
    public void PickUpStick()
    {
        isHoldingStick = true;
    }

    /// <summary>
    /// Toggle for holding or not the gun
    /// </summary>
    public bool PickUpGun()
    {
        if (!isHoldingGun)
        {
            isHoldingGun = true;
            animator.SetBool("isHoldingGun", isHoldingGun);
        }
        else if (isHoldingGun == true)
        {
            isHoldingGun = false;
            animator.SetBool("isHoldingGun", isHoldingGun);
        }
        return isHoldingGun;
    }
    public void PickUpKey()
    {
        isHoldingKey = true;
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
        float camLimitY = Mathf.Clamp(targetPos.y, -screenBounds.y + playerHalfHeight, screenBounds.y / 5f - playerHalfHeight);
        targetPos.x = camLimitX;
        targetPos.y = camLimitY;
    }

    /// <summary>
    /// Controls Player movement on mouse click and checks if items have been clicked on before moving
    /// </summary>
    private void MoveOnclick()
    {
        Debug.Log("Im activating MoveOnClick");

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

        SpriteAnimations();
        SetScreenBoundaries();
        transform.position = Vector2.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);

    }

    private void StopMovement()
    {
        clickedTarget = null;
        targetPos = transform.position;

        animator.SetBool("isRunning", false);
        animator.SetBool("isKnifeRunning", false);
        animator.SetBool("isGunRunning", false);
        animator.SetBool("isStickRunning", false);
    }

    /// <summary>
    /// Controls the Player animations, flips depending on X direction, and run animation only when moving to targetPos
    /// </summary>
    private void SpriteAnimations()
    {
        float directionX = targetPos.x - transform.position.x;

        if (directionX < -0.05f)
        {
            playerSprite.flipX = false;
        }
        else if (directionX > 0.05f)
        {
            playerSprite.flipX = true;
        }

        bool isMoving = Vector2.Distance(transform.position, targetPos) > 0.01f;
        if (!isHoldingKnife && !isHoldingGun && !isHoldingStick)
        {
            animator.SetBool("isRunning", isMoving);
        }
        else if (isHoldingKnife == true)
        {
            animator.SetBool("isKnifeRunning", isMoving);
        }
        else if (isHoldingGun)
        {
            animator.SetBool("isGunRunning", isMoving);
        }
        else if (isHoldingStick)
        {
            animator.SetBool("isStickRunning", isMoving);
        }

    }

    /// <summary>
    /// If player clicks in the item, when player enters the collider range fires the interaction
    /// </summary>
    /// <param name="other"></param>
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
        if (GameManager.gmInstance != null && GameManager.gmInstance._isTransitioning) return;
        if (clickedTarget == null || other.gameObject != clickedTarget) return;

        if (other.TryGetComponent(out IInteractable interactable))
        {
            clickedTarget = null;
            targetPos = transform.position;

            animator.SetBool("isRunning", false);
            animator.SetTrigger("touch");

            interactable.Interact(this);
        }
    }
}
