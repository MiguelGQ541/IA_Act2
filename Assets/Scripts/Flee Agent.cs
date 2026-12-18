using UnityEngine;
using UnityEngine.AI;

public class FleeAgent : MonoBehaviour
{
    //Variables para el NavMesh
    [SerializeField] GameObject PatrolZone;
    [SerializeField] GameObject PatrolZone1;
    [SerializeField] GameObject PatrolZone2;
    [SerializeField] GameObject PatrolZone3;
    [SerializeField] GameObject PatrolZone4;
    [SerializeField] GameObject PatrolZone5;
    [SerializeField] GameObject PatrolZone6;
    [SerializeField] private bool zoneReached;
    private int randomZone;
    private Vector3 destination;
    private NavMeshAgent agent;
    [SerializeField] private Transform player;

    //Variables de steering forces
    [SerializeField] private float detectionRadius;
    [SerializeField] private float avoidanceWeight;
    [SerializeField] private float maxForce;
    [SerializeField] private LayerMask playerLayer;
    [SerializeField] private LayerMask npcLayer;

    //Variables usadas para la optimización
    private float avoidanceTimer;
    private Vector3 currentSteering;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        zoneReached = true; //Se establece como falso para calcular un punto de ruta aleatorio
    }

    private void Update()
    {
        NextPatrolZone();
        DestinationReached();

        //Calculo de Steering Forces
        avoidanceTimer += Time.deltaTime;
        if (avoidanceTimer >= 0.05f)
        {
            currentSteering = CalculateAvoidance();
            avoidanceTimer = 0f;
        }
        Vector3 velocity = agent.desiredVelocity + currentSteering;

        velocity.y = 0;

        agent.velocity = Vector3.ClampMagnitude(velocity, agent.speed);
    }

    #region NavMesh
    private void NextPatrolZone() //Calculo aleatorio del siguiente punto de patrulla
    {
        if (zoneReached)
        {
            randomZone = Random.Range(0, 7);
            switch (randomZone)
            {
                case 0:
                    destination = PatrolZone.transform.position;
                    break;

                case 1:
                    destination = PatrolZone1.transform.position;
                    break;

                case 2:
                    destination = PatrolZone2.transform.position;
                    break;

                case 3:
                    destination = PatrolZone3.transform.position;
                    break;

                case 4:
                    destination = PatrolZone4.transform.position;
                    break;

                case 5:
                    destination = PatrolZone5.transform.position;
                    break;

                case 6:
                    destination = PatrolZone6.transform.position;
                    break;
            }

            agent.SetDestination(destination);
            zoneReached = false;
        }
    }

    void DestinationReached() //Se calcula la distancia del punto de patrulla para no tener que llegar al punto exacto del transform y calcular el siguiente
    {
        float distance = Vector3.Distance(transform.position, destination);

        if (distance <= 5f) //La distancia debe ser grande porque con los Steering Forces a veces se quedan cerca del punto pero se repelen, de modo que les cuesta llegar
        {
            zoneReached = true;
        }
    }
    #endregion

    #region SteeringForces
    private Vector3 CalculateAvoidance()
    {
        Vector3 avoidance = Vector3.zero;

        Collider[] nearbyObjects = Physics.OverlapSphere(transform.position, detectionRadius, playerLayer | npcLayer);

        foreach (Collider col in nearbyObjects)
        {
            Vector3 direction = transform.position - col.transform.position;
            direction.y = 0;

            float distance = direction.magnitude;

            if (distance > 0)
            {
                avoidance += direction.normalized / distance;
            }
        }

        avoidance *= avoidanceWeight;

        return Vector3.ClampMagnitude(avoidance, maxForce);
    }
    #endregion
}