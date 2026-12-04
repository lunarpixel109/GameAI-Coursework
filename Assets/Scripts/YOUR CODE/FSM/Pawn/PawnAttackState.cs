
using Unity.Profiling;
using UnityEngine;

public class PawnAttackState: StateBase {

    // Store previous flocking behaviour settings to restore them when exiting the attack state
    static ProfilerMarker _profilerMarkerUpdate = new ProfilerMarker("PawnAttackState.UpdateAndEvaluate");

    public override void Enter(AllyAgent agent) {
        base.Enter(agent);

        attachedAgent.GetComponent<ArriveBehaviour>().enabled = true;
        attachedAgent.GetComponent<FlockingBehaviour>().enabled = true;
        attachedAgent.GetComponent<AvoidBehaviour>().enabled = true;

        // Change flocking spread when implemented
        attachedAgent.GetComponent<FlockingBehaviour>().separationDistance = 3f;
        attachedAgent.GetComponent<FlockingBehaviour>().separationWeight = 2.0f;
        attachedAgent.GetComponent<FlockingBehaviour>().alignmentWeight = 0.5f;
        attachedAgent.GetComponent<FlockingBehaviour>().cohesionWeight = 0.35f;
    }

    public override bool UpdateAndEvaluate(out string transition) {

        using (_profilerMarkerUpdate.Auto()) {
            attachedAgent.GetComponent<ArriveBehaviour>().targetPosition = attachedAgent.General.transform.position + attachedAgent.General.transform.up * Mathf.Abs(Attack.AllyRocketData.range - Attack.AllyGunData.range);

            if (Helpers.HasLineOfSight(attachedAgent.transform.position, attachedAgent.General.transform.position) && (attachedAgent.transform.position - attachedAgent.General.transform.position).magnitude > 10f) {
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
                case OrderType.StopAttack:
                    transition = "FallBack";
                    return true;
                default:
                    transition = "";
                    return false;
            }
        }
    }

    public override void Exit() {
        // Clean up when exiting the attack state
        attachedAgent.GetComponent<ArriveBehaviour>().enabled = false;
        attachedAgent.GetComponent<FlockingBehaviour>().enabled = false;
        attachedAgent.GetComponent<AvoidBehaviour>().enabled = false;
    }
}