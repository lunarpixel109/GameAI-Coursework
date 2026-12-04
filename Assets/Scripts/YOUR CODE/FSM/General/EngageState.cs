using Unity.Profiling;
using UnityEngine;

public class EngageState : StateBase {

    static ProfilerMarker _profilerMarkerUpdate = new ProfilerMarker("EngageState.UpdateAndEvaluate");

    public override void Enter(AllyAgent agent) {
        base.Enter(agent);

        attachedAgent.GetComponent<WanderBehaviour>().enabled = false;
        attachedAgent.GetComponent<PathfindBehaviour>().enabled = false;
        attachedAgent.GetComponent<AvoidBehaviour>().enabled = false;
        attachedAgent.GetComponent<ArriveBehaviour>().enabled = false;

        attachedAgent.GetComponent<HoldDistanceBehaviour>().enabled = true;

        GameManager.Instance.IssueOrder(attachedAgent, new Order { targetCell = null, type = OrderType.Attack });
    }

    public override bool UpdateAndEvaluate(out string transition) {
        // Evaluate the current state and determine if a transition is needed
        using (_profilerMarkerUpdate.Auto()) {
            // Check if the agent is still in range of the enemy and has line of sight
            SteeringAgent closestEnemy =
                SteeringAgent.GetNearestAgent(attachedAgent.transform.position, GameData.Instance.enemies);
            if (closestEnemy == null ||
                (closestEnemy.transform.position - attachedAgent.transform.position).sqrMagnitude >
                Attack.AllyGunData.range * Attack.AllyGunData.range ||
                !Helpers.HasLineOfSight(attachedAgent.transform.position, closestEnemy.transform.position)) {
                transition = "EnemyDefeated";
                return true;
            }


            transition = "";
            return false;
        }
    }

    public override void Exit() {
        // Clean up when exiting the engage state
    }
}
