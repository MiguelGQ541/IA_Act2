using UnityEngine;
using UnityEngine.AI;

public class Chaser : MonoBehaviour
{
    private NavMeshAgent agent;
    [SerializeField] private Transform player;

    private float timer;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= 0.2f)
        {
            Chase();
            timer = 0f;
        }
    }

    private void Chase()
    {
        agent.SetDestination(player.position);
    }
}
