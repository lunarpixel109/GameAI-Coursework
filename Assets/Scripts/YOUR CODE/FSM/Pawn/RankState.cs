using Unity.Profiling;
using UnityEngine;

public class RankState: StateBase {

    static ProfilerMarker _profilerMarkerUpdate = new ProfilerMarker("RankState.UpdateAndEvaluate");

    public override void Enter(AllyAgent agent) {
        base.Enter(agent);

        attachedAgent.GetComponent<ArriveBehaviour>().enabled = true;
        attachedAgent.GetComponent<FlockingBehaviour>().enabled = true;
        attachedAgent.GetComponent<AvoidBehaviour>().enabled = true;

        // Set flocking spread
        attachedAgent.GetComponent<FlockingBehaviour>().separationDistance = 2.0f; // Adjust this value to control the spread of the flocking behaviour
        attachedAgent.GetComponent<FlockingBehaviour>().separationWeight = 2.0f;
        attachedAgent.GetComponent<FlockingBehaviour>().alignmentWeight = 0.5f;
        attachedAgent.GetComponent<FlockingBehaviour>().cohesionWeight = 0.35f;

    }

    public override bool UpdateAndEvaluate(out string transition) {

        using (_profilerMarkerUpdate.Auto()) {

            if (attachedAgent.General != null) {
                attachedAgent.GetComponent<ArriveBehaviour>().targetPosition = attachedAgent.General.transform.position;
            }
            else {
                Debug.LogWarning("General is null for agent: " + attachedAgent.name);
            }

            if (Helpers.HasLineOfSight(attachedAgent.transform.position, attachedAgent.General.transform.position) &&
                (attachedAgent.transform.position - attachedAgent.General.transform.position).magnitude > 10f) {
                transition = "Return";
                return true;
            }

            Order? currentOrder = GameManager.Instance.RequestOrder(attachedAgent);
            if (currentOrder == null) {
                // No order has been issued, this shouldn't happen, but if it does, we should stay in this state and request a general
                attachedAgent.UpdateGeneral(GameManager.Instance.RequestGeneral(attachedAgent));
                transition = "";
                return false;
            }

            switch (currentOrder.Value.type) {
                case OrderType.Attack:
                    transition = "StartAttack";
                    return true;
                default:
                    transition = "";
                    return false;
            }

        }
    }

    public override void Exit() {
        attachedAgent.GetComponent<ArriveBehaviour>().enabled = false;
        attachedAgent.GetComponent<FlockingBehaviour>().enabled = false;
        attachedAgent.GetComponent<AvoidBehaviour>().enabled = false;
    }
}