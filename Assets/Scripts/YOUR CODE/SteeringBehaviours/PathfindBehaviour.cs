
using System.Collections.Generic;
using Unity.Profiling;
using UnityEngine;

public class PathfindBehaviour: WeightedSteeringBehaviour {

    static ProfilerMarker _profilerMarker = new ProfilerMarker("PathfindBehaviour.UpdateBehaviour");

    public Vector3 targetPosition;
    private Vector3 previousTargetPosition;

    public List<Node> path { get; private set; }

    private int nodeIndex = 0;
    private bool hasPathTarget;

    public override Vector3 UpdateBehaviour(SteeringAgent steeringAgent) {

        using (_profilerMarker.Auto()) {

            if (!hasPathTarget || targetPosition != previousTargetPosition) {
                previousTargetPosition = targetPosition;
                hasPathTarget = true;
                Vector2Int startGridPos = new Vector2Int(Mathf.FloorToInt(steeringAgent.transform.position.x),
                    Mathf.FloorToInt(steeringAgent.transform.position.y));
                Vector2Int targetGridPos =
                    new Vector2Int(Mathf.FloorToInt(targetPosition.x), Mathf.FloorToInt(targetPosition.y));
                path = PathFinding.FindPath(startGridPos, targetGridPos);
                nodeIndex = 0;
            }

            if (path == null) {
                desiredVelocity = Vector3.zero;
                steeringVelocity = -steeringAgent.CurrentVelocity;
                return steeringVelocity;
            }

            while (nodeIndex < path.Count) {
                Node waypoint = path[nodeIndex];
                Vector3 waypointPosition = new Vector3(waypoint.x + 0.5f, waypoint.y + 0.5f, 0);
                if ((waypointPosition - steeringAgent.transform.position).sqrMagnitude > 0.25f) {
                    break;
                }

                nodeIndex++;
            }

            if (nodeIndex >= path.Count) {
                desiredVelocity = Vector3.zero;
                steeringVelocity = -steeringAgent.CurrentVelocity;
                return steeringVelocity; // No path or reached the end of the path
            }

            Node nextNode = path[nodeIndex];

            Vector3 nextNodeWorldPos = new Vector3(nextNode.x + 0.5f, nextNode.y + 0.5f, 0); // Center of the node

            desiredVelocity = Vector3.Normalize(nextNodeWorldPos - steeringAgent.transform.position) *
                              SteeringAgent.GetMaxSpeedAllowed(steeringAgent);
            steeringVelocity = desiredVelocity - steeringAgent.CurrentVelocity;
            return steeringVelocity;
        }

    }

}