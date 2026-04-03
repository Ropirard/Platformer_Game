using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField] private float moveForce = 10f;
    [SerializeField] private float jumpForce = 16f;

    private float movementX;
    private bool isJumpPressed; // Variable pour stocker l'intention de sauter
    
    private Rigidbody2D rb;

    private bool isGrounded = true;
    private bool isWall = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        // 1. Déplacement horizontal
        if (Keyboard.current != null)
        {
            float left = Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed ? -1f : 0f;
            float right = Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed ? 1f : 0f;
            movementX = left + right;

            // 2. Capture du saut (On vérifie ici pour ne pas rater le clic)
            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                if (isGrounded || isWall)
                {
                    isJumpPressed = true;
        
                    if (isWall)
                    {
                        isWall = false;
                        rb.gravityScale = 3f;
                    }
                    isGrounded = false;
                }
            }
        }

        if (!isWall)
        {
            transform.position += new Vector3(movementX, 0f, 0f) * Time.deltaTime * moveForce;
        }
    }

    private void FixedUpdate()
    {
        if (isWall)
        {
            // FORCE L'ARRÊT : On coupe la vitesse verticale et la gravité
            rb.linearVelocity = Vector2.zero;
            rb.gravityScale = 0f; 
        }
        else
        {
            // RÉTABLIT LA GRAVITÉ quand on n'est plus sur le mur
            rb.gravityScale = 3f; // Remets ici ta valeur de gravité habituelle (par défaut 1)
            
            if (movementX == 0)
                rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            else
                rb.linearVelocity = new Vector2(movementX * moveForce * Time.fixedDeltaTime, rb.linearVelocity.y);
        }

        if (isJumpPressed)
        {
            rb.AddForce(new Vector2(0, jumpForce), ForceMode2D.Impulse);
            isJumpPressed = false;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground")) isGrounded = true;
    }

// Cette fonction tourne à chaque frame où tu touches le mur
    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Wall"))
        {
            // On ne se recolle au mur que si on n'est pas en train de sauter
            // (pour éviter de s'arrêter net au moment précis où on appuie sur Espace)
            if (!isJumpPressed) 
            {
                isWall = true;
            }
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Wall"))
        {
            isWall = false;
            rb.gravityScale = 3f;
        }
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }
}