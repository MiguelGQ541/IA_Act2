using UnityEngine;
using UnityEngine.AI;

public class Chaser : MonoBehaviour
{
    private NavMeshAgent agent;
    [SerializeField] private Transform player;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        Chase();
    }

    private void Chase()
    {
        agent.SetDestination(player.position);
    }
}
