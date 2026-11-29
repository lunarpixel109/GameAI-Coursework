using UnityEngine;

// AI Used to generate pseudocode for the Wander Behaviour. The code itself has been written by me.
public class WanderBehaviour : WeightedSteeringBehaviour {

    [SerializeField] private float wanderAngle = 0;
    [SerializeField] private float wanderDistance = 12;
    [SerializeField] private float wanderRadius = 14;
    [SerializeField] private float wanderJitter = 15;


    public override Vector3 UpdateBehaviour(SteeringAgent steeringAgent) {

        wanderAngle += Random.Range(-1, 1) * (Mathf.Deg2Rad * wanderJitter);

        Vector3 heading = steeringAgent.CurrentVelocity.normalized;

        Vector3 circleCentre = transform.position + heading * wanderDistance;
        Vector3 wanderTarget = circleCentre + new Vector3(Mathf.Cos(wanderAngle), Mathf.Sin(wanderAngle)) * wanderRadius;


        desiredVelocity = Vector3.Normalize(wanderTarget - transform.position) * SteeringAgent.GetMaxSpeedAllowed(steeringAgent);

        steeringVelocity = desiredVelocity - steeringAgent.CurrentVelocity;
        return steeringVelocity;

    }
}
