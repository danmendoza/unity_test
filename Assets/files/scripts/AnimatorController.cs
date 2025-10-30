using UnityEngine;

public class AnimatorController : MonoBehaviour
{
    
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    [Header("ANIMATION_CONFIG")]
    [Space(2)]
    public string animator_x_axis_name;
    [Space(5)]
    public string animator_y_axis_name;
    [Space(5)]
    public string animator_ismoving_bool_name;

    void Start()
    {
        animator = GetComponent<Animator>(); //gets the animator component
        spriteRenderer = GetComponent<SpriteRenderer>();  //gets the sprite renderer component
    }

    void Update()
    {
        float horizontal = Input.GetAxisRaw("Horizontal"); //gets horizontal input
        float vertical = Input.GetAxisRaw("Vertical");     //gets vertical input
        
        animator.SetFloat(animator_x_axis_name, horizontal); //sets the animators x axis varible to horizontal input
        animator.SetFloat(animator_y_axis_name, vertical);   //sets the animators y axis varible to vertical input

        bool isMoving = (horizontal != 0 || vertical != 0); 
        animator.SetBool(animator_ismoving_bool_name, isMoving); //sets the animators is moving varible when moving

        if (horizontal != 0)
        {
            spriteRenderer.flipX = horizontal < 0; // flips sprite when going left
        }
    }
}
