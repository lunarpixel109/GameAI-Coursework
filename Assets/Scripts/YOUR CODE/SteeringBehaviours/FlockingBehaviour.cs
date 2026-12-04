using System.Collections.Generic;
using Unity.Profiling;
using UnityEngine;

public class FlockingBehaviour: WeightedSteeringBehaviour {

    static ProfilerMarker _profilerMarker = new ProfilerMarker("FlockingBehaviour.UpdateBehaviour");

    List<AllyAgent> neighbours = new List<AllyAgent>();

    AllyAgent agent;

    public float separationWeight = 2f;
    public float alignmentWeight = 0.5f;
    public float cohesionWeight = 0.35f;


    public float separationDistance = 2f;


    Vector3 Separation() {
        Vector3 steer = Vector3.zero;
        foreach (AllyAgent neighbour in neighbours) {
            float distance = (transform.position - neighbour.transform.position).magnitude;
            if (distance > 0.0001f && distance < separationDistance) {
                Vector3 diff = transform.position - neighbour.transform.position;
                diff.Normalize();
                diff /= distance; // Weight by distance
                steer += diff;
            }
        }

        return steer;
    }

    Vector3 Alignment() {
        if (neighbours.Count == 0) return Vector3.zero;

        Vector3 averageVelocity = Vector3.zero;
        foreach (AllyAgent neighbour in neighbours) {
            averageVelocity += neighbour.CurrentVelocity;
        }
        averageVelocity /= neighbours.Count;
        return averageVelocity - agent.CurrentVelocity;
    }

    Vector3 Cohesion() {
        if (neighbours.Count == 0) return Vector3.zero;

        Vector3 centre = Vector3.zero;
        foreach (AllyAgent neighbour in neighbours) {
            centre += neighbour.transform.position;
        }
        centre /= neighbours.Count;
        return centre - transform.position;
    }

    public override Vector3 UpdateBehaviour(SteeringAgent steeringAgent) {
        using (_profilerMarker.Auto()) {
            agent = steeringAgent as AllyAgent;

            desiredVelocity = Vector3.zero;
            steeringVelocity = Vector3.zero;

            neighbours.Clear();
            if (agent.General != null) {
                neighbours = GameManager.Instance.GetAlliesAssignedToGeneral(agent.General, agent);
            }

            desiredVelocity += Separation() * separationWeight;
            desiredVelocity += Alignment() * alignmentWeight;
            desiredVelocity += Cohesion() * cohesionWeight;

            if (desiredVelocity.magnitude > 0) {
                desiredVelocity.Normalize();
                desiredVelocity *= SteeringAgent.GetMaxSpeedAllowed(steeringAgent);
            }
            else {
                desiredVelocity = steeringAgent.CurrentVelocity;
            }

            steeringVelocity = desiredVelocity - steeringAgent.CurrentVelocity;
            return steeringVelocity;
        }

    }
}