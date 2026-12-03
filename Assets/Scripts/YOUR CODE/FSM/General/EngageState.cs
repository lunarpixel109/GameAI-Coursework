using UnityEngine;

public class EngageState : StateBase {

    public override void Enter(AllyAgent agent) {
        base.Enter(agent);

        attachedAgent.GetComponent<WanderBehaviour>().enabled = false;
        attachedAgent.GetComponent<PathfindBehaviour>().enabled = false;
        attachedAgent.GetComponent<AvoidBehaviour>().enabled = false;
        attachedAgent.GetComponent<ArriveBehaviour>().enabled = false;

        attachedAgent.GetComponent<HoldDistanceBehaviour>().enabled = true;
    }

    public override bool UpdateAndEvaluate(out string transition) {
        // Evaluate the current state and determine if a transition is needed

        SteeringAgent closestEnemy = SteeringAgent.GetNearestAgent(attachedAgent.transform.position, GameData.Instance.enemies);
        if (closestEnemy == null || (closestEnemy.transform.position - attachedAgent.transform.position).magnitude > Attack.AllyRocketData.range) {
            transition = "EnemyDefeated";
            return true;
        }


        transition = "";
        return false;
    }

    public override void Exit() {
        // Clean up when exiting the engage state
    }
}
