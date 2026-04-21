using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngineInternal;

public class Player2DController : MonoBehaviour
{
    public float speed = 5.0f;
    public float jumpforce = 600f;


    private bool isgrounded = false;
    private float moveValue;
    private Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current != null)
        {
            moveValue = (Keyboard.current.dKey.isPressed ? 1:0) - (Keyboard.current.aKey.isPressed ? 1:0);
        }

        rb.linearVelocity = new Vector2(moveValue * speed, rb.linearVelocity.y);

  

        if (Keyboard.current.spaceKey.wasPressedThisFrame && isgrounded
            )
        {
            rb.AddForce(new Vector2(rb.linearVelocity.x, jumpforce));
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isgrounded = true;
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isgrounded = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isgrounded = false;
        }
    }
}


