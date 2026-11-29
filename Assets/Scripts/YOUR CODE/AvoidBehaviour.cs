using System.Collections.Generic;
using UnityEngine;

// AI Used to generate pseudocode for the Avoid Behaviour. The code itself has been written by me.
public class AvoidBehaviour: WeightedSteeringBehaviour {

    [SerializeField] private float baseLength = 2;
    [SerializeField] private float scalingFactor = 1;
    [SerializeField] private float baseAngle = 3;

    public override Vector3 UpdateBehaviour(SteeringAgent steeringAgent) {
        Vector3 heading = steeringAgent.CurrentVelocity.normalized;
        float feelerLength = baseLength + heading.magnitude * scalingFactor;

        Vector2Int startCell = new Vector2Int(Mathf.FloorToInt(transform.position.x), Mathf.FloorToInt(transform.position.y));
        Vector2Int endCell = startCell + new Vector2Int(Mathf.FloorToInt(heading.x), Mathf.FloorToInt(heading.y)) * Mathf.FloorToInt(feelerLength);

        List<Vector2Int> cells = Helpers.GetLineOfSight(startCell, endCell);

        Vector2Int lastCell = cells[^1];

        if (GameData.Instance.Map.IsNavigatable(lastCell.x, lastCell.y)) {
            desiredVelocity = steeringAgent.CurrentVelocity;
            steeringVelocity = Vector3.zero;
            return steeringVelocity;
        }

        float totalSteps = Mathf.Max(Mathf.Abs(endCell.x - startCell.x), Mathf.Abs(endCell.y - startCell.y));
        float stepsToHit = cells.Count - 1;

        float strength;

        if (totalSteps == 0) strength = 0;
        else strength = 1 - (stepsToHit / totalSteps);

        strength = Mathf.Clamp(strength, 0, 1);

        Vector3 wallNormal = Helpers.EstimateNormal(lastCell, cells[^2]);

        Vector3 sideways = new Vector3(-wallNormal.x, wallNormal.y);
        if (Vector3.Dot(sideways, heading) > 0) {
            sideways *= -1;
        }

        Vector3 avoidDirection = Vector3.Normalize(sideways + wallNormal);

        desiredVelocity = avoidDirection * SteeringAgent.GetMaxSpeedAllowed(steeringAgent);
        steeringVelocity = (desiredVelocity + steeringVelocity) * strength;

        return steeringVelocity;
    }
}