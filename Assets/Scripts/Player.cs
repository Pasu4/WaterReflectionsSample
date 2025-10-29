using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    InputAction moveAction;
    Animator animator;

    public float speed = 1f;

    void Start()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        animator = GetComponent<Animator>();
    }

    void FixedUpdate()
    {
        // FixedUpdate because movement is physics-based
        Vector2 moveInput = moveAction.ReadValue<Vector2>();

        if(moveInput != Vector2.zero)
        {
            transform.Translate(speed * Time.fixedDeltaTime * moveInput);

            // Animation
            animator.SetBool("Moving", true);

            animator.SetBool("MoveUp", moveInput.y >= Mathf.Abs(moveInput.x));
            animator.SetBool("MoveDown", -moveInput.y >= Mathf.Abs(moveInput.x));
            animator.SetBool("MoveRight", moveInput.x > Mathf.Abs(moveInput.y));
            animator.SetBool("MoveLeft", -moveInput.x > Mathf.Abs(moveInput.y));
        }
        else
        {
            animator.SetBool("Moving", false);
        }
    }
}
