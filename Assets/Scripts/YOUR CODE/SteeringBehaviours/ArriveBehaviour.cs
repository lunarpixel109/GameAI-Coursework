using Unity.Profiling;
using UnityEngine;

public class ArriveBehaviour: WeightedSteeringBehaviour {

    static ProfilerMarker _profilerMarker = new ProfilerMarker("ArriveBehaviour.UpdateBehaviour");

    [SerializeField] private float slowingRadius = 4f;
    [SerializeField] private float stopRadius = 1f;

    public float pathfindingUpdateTime = 2; // if pathfinding is required, update the pathfinding every 2 seconds
    public float pathfindingUpdateTimer;

    public Vector3 targetPosition;

    public override Vector3 UpdateBehaviour(SteeringAgent steeringAgent) {
        using (_profilerMarker.Auto()) {

            Vector3 toTarget = targetPosition - transform.position;
            float distance = toTarget.magnitude;



            if (distance < stopRadius) {
                desiredVelocity = Vector3.zero;
                steeringVelocity = -steeringAgent.CurrentVelocity;
                return steeringVelocity; // Stop moving if within stop radius
            }

            float speed = SteeringAgent.GetMaxSpeedAllowed(steeringAgent);

            if (distance < slowingRadius) {
                float t = Mathf.Clamp01((distance - stopRadius) / (slowingRadius - stopRadius));
                speed *= t;
            }

            desiredVelocity = toTarget.normalized * speed;
            steeringVelocity = desiredVelocity - steeringAgent.CurrentVelocity;
            return steeringVelocity; // Steering force
        }
    }

    void Update() {

        pathfindingUpdateTimer += Time.deltaTime;
        if (pathfindingUpdateTimer >= pathfindingUpdateTime) {
            pathfindingUpdateTimer = 0f;
            if (GetComponent<PathfindBehaviour>().enabled) {
                GetComponent<PathfindBehaviour>().targetPosition = targetPosition;
            }
        }
    }

}
