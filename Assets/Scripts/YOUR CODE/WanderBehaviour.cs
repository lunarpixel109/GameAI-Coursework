using UnityEngine;

// AI Used to generate pseudocode for the Wander Behaviour. The code itself has been written by me.
public class WanderBehaviour : WeightedSteeringBehaviour {

    [SerializeField] private float wanderAngle = 0;
    [SerializeField] private float wanderDistance = 5;
    [SerializeField] private float wanderRadius = 4;
    [SerializeField] private float wanderJitter = 5.5f;


    Vector3 storedHeading = Vector3.zero;

    public override Vector3 UpdateBehaviour(SteeringAgent steeringAgent) {

        wanderAngle += Random.Range(-1f, 1f) * (Mathf.Deg2Rad * wanderJitter);

        if (steeringAgent.CurrentVelocity.magnitude > 0.0001f) {
            storedHeading = steeringAgent.CurrentVelocity.normalized;
        }

        Vector3 heading = storedHeading;

        Vector3 circleCentre = transform.position + heading * wanderDistance;
        Vector3 wanderTarget = circleCentre + new Vector3(Mathf.Cos(wanderAngle), Mathf.Sin(wanderAngle)) * wanderRadius;


        desiredVelocity = Vector3.Normalize(wanderTarget - transform.position) * SteeringAgent.GetMaxSpeedAllowed(steeringAgent);

        steeringVelocity = desiredVelocity - steeringAgent.CurrentVelocity;
        return steeringVelocity;

    }
}
