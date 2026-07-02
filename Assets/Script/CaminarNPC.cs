using UnityEngine;
using UnityEngine.AI;

public class NPCPatrol : MonoBehaviour
{
    public Transform[] puntos;

    private NavMeshAgent agent;
    private Animator animator;
    private int indice;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();

        if (puntos.Length > 0)
        {
            agent.SetDestination(puntos[0].position);
        }
    }

    void Update()
    {
        if (animator.GetBool("isDrunk"))
        {
            agent.speed = 3f; // velocidad reducida
        }
        else
        {
            agent.speed = 6; // velocidad normal
        }

        animator.SetFloat(
            "speed",
            agent.velocity.magnitude
        );

        if (!agent.pathPending &&
            agent.remainingDistance < 0.5f)
        {
            indice++;

            if (indice >= puntos.Length)
                indice = 0;

            agent.SetDestination(
                puntos[indice].position
            );
        }
    }
}