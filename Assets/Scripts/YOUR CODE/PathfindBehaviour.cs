
using System.Collections.Generic;
using UnityEngine;

public class PathfindBehaviour: WeightedSteeringBehaviour {


    public Vector3 targetPosition;
    private Vector3 previousTargetPosition;

    private List<Node> path;

    private int nodeIndex = 0;

    public override Vector3 UpdateBehaviour(SteeringAgent steeringAgent) {

        if (targetPosition != previousTargetPosition) {
            // Recalculate pathfinding logic here
            previousTargetPosition = targetPosition;
            Vector2Int startGridPos = new Vector2Int(Mathf.FloorToInt(steeringAgent.transform.position.x), Mathf.FloorToInt(steeringAgent.transform.position.y));
            Vector2Int targetGridPos = new Vector2Int(Mathf.FloorToInt(targetPosition.x), Mathf.FloorToInt(targetPosition.y));
            path = PathFinding.FindPath(startGridPos, targetGridPos);
            nodeIndex = 0;
        }

        if (path == null || nodeIndex >= path.Count) {
            desiredVelocity = Vector3.zero;
            steeringVelocity = Vector3.zero;
            return Vector3.zero; // No path or reached the end of the path
        }

        Node nextNode = path[nodeIndex];

        Vector3 nextNodeWorldPos = new Vector3(nextNode.x + 0.5f, nextNode.y + 0.5f, 0); // Center of the node

        desiredVelocity = Vector3.Normalize(nextNodeWorldPos - steeringAgent.transform.position) * SteeringAgent.GetMaxSpeedAllowed(steeringAgent);
        steeringVelocity = desiredVelocity - steeringAgent.CurrentVelocity;
        return steeringVelocity;

    }

}