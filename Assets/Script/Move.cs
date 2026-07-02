using UnityEngine;

public class Move : MonoBehaviour
{
    public float walkSpeed = 2f;
    public float runSpeed = 4f;

    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        float x = Input.GetAxis("Horizontal");
        float y = Input.GetAxis("Vertical");

        bool running = Input.GetKey(KeyCode.LeftShift);

        float currentWalkSpeed = walkSpeed;
        float currentRunSpeed = runSpeed;

        if (animator.GetBool("isDrunk"))
        {
            currentWalkSpeed = 1f;   // caminar más lento
            currentRunSpeed = 2f;    // correr más lento
        }

        float currentSpeed = running ? currentRunSpeed : currentWalkSpeed;

        Vector3 dir = new Vector3(x, 0, y);

        transform.Translate(dir.normalized * currentSpeed * Time.deltaTime);

        float animationSpeed = dir.magnitude;

        if (running && animationSpeed > 0)
        {
            animationSpeed = 1f; // Running
        }
        else if (animationSpeed > 0)
        {
            animationSpeed = 0.5f; // Walking
        }

        animator.SetFloat("speed", animationSpeed);
    }
}