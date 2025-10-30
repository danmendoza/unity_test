using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerMovement : MonoBehaviour
{
    [Header("PLAYER_CONFIG")]
    [Space(5)]
    public float moveSpeed = 5f; //players movement speed

    private Rigidbody2D rb;

    private Vector2 movement;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>(); //gets rigidbody
       
    }

    void Update()
    {
        // Get input
        /*
        movement.x = Input.GetAxisRaw("Horizontal"); // -1 (left), 1 (right)
        movement.y = Input.GetAxisRaw("Vertical");   // -1 (down), 1 (up)
*/
        movement.x = Keyboard.current.aKey.isPressed ? -1 :
                   Keyboard.current.dKey.isPressed ? 1 : 0;
        movement.y = Keyboard.current.sKey.isPressed ? -1 :
                   Keyboard.current.wKey.isPressed ? 1 : 0;
        
        movement = movement.normalized; // Normalize movement so diagonal movement isn't faster
        
    }

    void FixedUpdate()
    {
        
        rb.linearVelocity = movement * moveSpeed; // Apply movement to Rigidbody2D
    }
}
