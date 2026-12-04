using Unity.Profiling;
using UnityEngine;

// AI Used to generate pseudocode for the Wander Behaviour. The code itself has been written by me.
public class WanderBehaviour : WeightedSteeringBehaviour {

    static ProfilerMarker _profilerMarker = new ProfilerMarker("WanderBehaviour.UpdateBehaviour");

    [SerializeField] private float wanderAngle = 0;
    [SerializeField] private float wanderDistance = 3;
    [SerializeField] private float wanderRadius = 2.5f;
    [SerializeField] private float wanderJitter = 2f;


    Vector3 storedHeading = Vector3.zero;

    private Vector3 circleCentre;
    private Vector3 wanderTarget;

    public override Vector3 UpdateBehaviour(SteeringAgent steeringAgent) {
        using (_profilerMarker.Auto()) {
            wanderAngle += Random.Range(-1f, 1f) * (Mathf.Deg2Rad * wanderJitter);

            if (steeringAgent.CurrentVelocity.magnitude > 0.0001f) {
                storedHeading = steeringAgent.CurrentVelocity.normalized;
            }

            Vector3 heading = storedHeading;

            circleCentre = transform.position + heading * wanderDistance;
            wanderTarget = circleCentre + new Vector3(Mathf.Cos(wanderAngle), Mathf.Sin(wanderAngle)) * wanderRadius;


            desiredVelocity = Vector3.Normalize(wanderTarget - transform.position) *
                              SteeringAgent.GetMaxSpeedAllowed(steeringAgent);

            steeringVelocity = desiredVelocity - steeringAgent.CurrentVelocity;
            return steeringVelocity;
        }

    }

    // AI Written DrawDebug function
    public override void DebugDraw(SteeringAgent steeringAgent)
    {
        base.DebugDraw(steeringAgent);

        DebugDrawLine("DebugWanderCentre " + GetType().Name,
            transform.position, circleCentre, Color.yellow);

        DebugDrawCircle("DebugWanderCircle " + GetType().Name,
            circleCentre, wanderRadius, Color.cyan);

        DebugDrawLine("DebugWanderTarget " + GetType().Name,
            circleCentre, wanderTarget, Color.mediumVioletRed);
    }
}
