using UnityEngine;

public class ArriveBehaviour: WeightedSteeringBehaviour {

    [SerializeField] private float slowingRadius = 4f;
    [SerializeField] private float stopRadius = 1f;

    public Vector3 targetPosition;

    public override Vector3 UpdateBehaviour(SteeringAgent steeringAgent) {

        PawnAgent pawnAgent = steeringAgent as PawnAgent;
        if (pawnAgent == null) {
            desiredVelocity = Vector3.zero;
            steeringVelocity = Vector3.zero;
            Debug.LogError("ArriveBehaviour can only be used with PawnAgent.");

            return Vector3.zero;
        }


        Vector3 toTarget = targetPosition - transform.position;
        float distance = toTarget.magnitude;

        if (distance < stopRadius) {
            desiredVelocity = Vector3.zero;
            steeringVelocity = Vector3.zero;
            return Vector3.zero; // Stop moving if within stop radius
        }

        float speed = SteeringAgent.GetMaxSpeedAllowed(steeringAgent);

        if (distance < slowingRadius) {
            speed *= distance / slowingRadius; // Slow down as we approach the target
        }

        desiredVelocity = toTarget.normalized * speed;
        steeringVelocity = desiredVelocity - steeringAgent.CurrentVelocity;
        return steeringVelocity; // Steering force
    }

}
