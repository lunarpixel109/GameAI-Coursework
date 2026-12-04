using System.Collections.Generic;
using Unity.Profiling;
using UnityEngine;

// AI Used to generate pseudocode for the Avoid Behaviour. The code itself has been written by me.
public class AvoidBehaviour: WeightedSteeringBehaviour {

    static ProfilerMarker _profilerMarker = new ProfilerMarker("AvoidBehaviour.UpdateBehaviour");

    [SerializeField] private float baseLength = 5;
    [SerializeField] private float scalingFactor = 1f;

    [SerializeField] private float sideScale = 0.8f;
    [SerializeField] private float whiskerAngle = 35 * Mathf.Deg2Rad;



    private Vector3 storedHeading = Vector3.zero;
    public bool IsAvoidingObstacle { get; private set; }

    public override Vector3 UpdateBehaviour(SteeringAgent steeringAgent) {
        using (_profilerMarker.Auto()) {
            if (!Mathf.Approximately(steeringAgent.CurrentVelocity.magnitude, 0)) {
                storedHeading = steeringAgent.CurrentVelocity.normalized;
            }
            else if (storedHeading == Vector3.zero) {
                storedHeading = transform.up;
            }

            Vector3 heading = storedHeading;
            IsAvoidingObstacle = false;

            Vector3 leftFeeler = Rotate2D(heading, -whiskerAngle);
            Vector3 rightFeeler = Rotate2D(heading, whiskerAngle);

            float feelerLength = baseLength + (steeringAgent.CurrentVelocity.magnitude * scalingFactor);


            (bool, float, Vector3) leftResult = CastFeeler(leftFeeler, feelerLength * sideScale);
            (bool, float, Vector3) rightResult = CastFeeler(rightFeeler, feelerLength * sideScale);
            (bool, float, Vector3) centerResult = CastFeeler(heading, feelerLength);

            Vector3 avoidDirection = Vector3.zero;
            Vector3 sideways = Vector3.zero;
            Vector3 slideTowards = Vector3.zero;
            float strength = 0;

            if (!leftResult.Item1 && !rightResult.Item1 && !centerResult.Item1) {
                desiredVelocity = steeringAgent.CurrentVelocity;
                steeringVelocity = Vector3.zero;
                return Vector3.zero;
            }

            if (!centerResult.Item1 && leftResult.Item1 && rightResult.Item1) {
                desiredVelocity = steeringAgent.CurrentVelocity;
                steeringVelocity = Vector3.zero;
                return Vector3.zero;
            }

            IsAvoidingObstacle = true;

            if (leftResult.Item1 && rightResult.Item1 && centerResult.Item1) {
                avoidDirection = -heading;
                strength = Mathf.Max(leftResult.Item2, rightResult.Item2, centerResult.Item2);
            }
            else if (centerResult.Item1) {
                sideways = new Vector3(-centerResult.Item3.y, centerResult.Item3.x);

                if (leftResult.Item1 && !rightResult.Item1) {
                    slideTowards = rightFeeler;
                }
                else if (!leftResult.Item1 && rightResult.Item1) {
                    slideTowards = leftFeeler;
                }
                else {
                    slideTowards = heading;
                }

                if (Vector3.Dot(sideways, slideTowards) < 0) {
                    sideways = -sideways;
                }

                avoidDirection = Vector3.Normalize(centerResult.Item3 + sideways);
                strength = centerResult.Item2;

            }
            else {
                Vector3 push = leftResult.Item3 * leftResult.Item2 + rightResult.Item3 * rightResult.Item2;
                avoidDirection = Vector3.Normalize(push);
                strength = Mathf.Max(leftResult.Item2, rightResult.Item2);
            }

            if (Mathf.Approximately(strength, 0)) {
                avoidDirection = -heading;
            }

            desiredVelocity = avoidDirection * SteeringAgent.GetMaxSpeedAllowed(steeringAgent);
            steeringVelocity = (desiredVelocity - steeringAgent.CurrentVelocity) * Mathf.Pow(strength, 2);
            return steeringVelocity;
        }
    }

    private (bool, float, Vector3) CastFeeler(Vector3 heading, float feelerLength) {
        Vector2Int startCell = new Vector2Int(Mathf.FloorToInt(transform.position.x), Mathf.FloorToInt(transform.position.y));

        Vector2 endPos = transform.position + heading * feelerLength;
        Vector2Int endCell = new Vector2Int(Mathf.FloorToInt(endPos.x), Mathf.FloorToInt(endPos.y));

        List<Vector2Int> cells = Helpers.GetLineOfSight(startCell, endCell);

        Vector2Int lastCell = cells[^1];

        if (GameData.Instance.Map.IsNavigatable(lastCell.x, lastCell.y)) {
            return (false, 0, Vector3.zero);
        }

        float totalSteps = Mathf.Max(Mathf.Abs(endCell.x - startCell.x), Mathf.Abs(endCell.y - startCell.y));
        float stepsToHit = cells.Count - 1;

        float strength;

        if (totalSteps == 0) strength = 0;
        else strength = 1 - (stepsToHit / totalSteps);

        strength = Mathf.Clamp(strength, 0, 1);
        Vector3 wallNormal = Vector3.zero;
        if (cells.Count >= 2) {
            wallNormal = Helpers.EstimateNormal(lastCell, cells[^2]);
        }
        else {
            wallNormal = -heading;
        }

        return (true, strength, wallNormal);
    }

    // Autocomplete filled this function
    private Vector3 Rotate2D(Vector3 vector, float angle) {
        float cos = Mathf.Cos(angle);
        float sin = Mathf.Sin(angle);
        return new Vector3(vector.x * cos - vector.y * sin, vector.x * sin + vector.y * cos, 0);
    }

    public override void DebugDraw(SteeringAgent steeringAgent) {
        base.DebugDraw(steeringAgent);

        DebugDrawLine("Left Feeler " + GetType().Name, transform.position, transform.position + Rotate2D(storedHeading, -whiskerAngle) * (baseLength + (steeringAgent.CurrentVelocity.magnitude * scalingFactor) * sideScale), Color.purple);
        DebugDrawLine("Right Feeler " + GetType().Name, transform.position, transform.position + Rotate2D(storedHeading, whiskerAngle) * (baseLength + (steeringAgent.CurrentVelocity.magnitude * scalingFactor) * sideScale), Color.purple);
        DebugDrawLine("Forward Feeler " + GetType().Name, transform.position, transform.position + storedHeading * (baseLength + (steeringAgent.CurrentVelocity.magnitude * scalingFactor)), Color.purple);
    }

}