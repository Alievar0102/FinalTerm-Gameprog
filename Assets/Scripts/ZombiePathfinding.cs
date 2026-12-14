using UnityEngine;
using UnityEngine.AI;

public class ZombiePathfinding : MonoBehaviour
{
    public Transform target;
    private NavMeshAgent agent;
    private Animator animator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) target = player.transform;

        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        agent.SetDestination(target.position);
        animator?.SetFloat("Speed", agent.velocity.magnitude);
    }
}
