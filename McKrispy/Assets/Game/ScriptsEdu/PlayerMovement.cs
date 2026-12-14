using System;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed;
    private Camera mainCam;
    private Vector2 targetPos;
    private bool isOnRange = false;
    private Vector2 screenBounds;
    private float playerHalfWidth;
    private float playerHalfHeight;
    void Start()
    {
        mainCam = Camera.main;
        transform.position = targetPos;
        screenBounds = Camera.main.ScreenToWorldPoint(new Vector2(Screen.width, Screen.height));
        GetPlayerHalfSize();
    }

    void Update()
    {
        MoveOnclick();
        CanPlayerInteract();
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
        SetScreenBoundaries();
        if (Input.GetMouseButtonDown(0))
        {
            targetPos = mainCam.ScreenToWorldPoint(Input.mousePosition);
        }
        transform.position = Vector2.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);
    }

    /// <summary>
    /// Checks if Player is in range of the object in order to interact with it
    /// </summary>
    /// <param name="other"></param>
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("InteractableItem"))
        {
            isOnRange = true;
            Debug.Log("He colisionado");
        }
    }

    /// <summary>
    /// If in range, Player can press E to interact with the object
    /// </summary>
    private void CanPlayerInteract()
    {
        if (isOnRange == true)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                Debug.Log("He interactuado");
            }
        }
    }
}
