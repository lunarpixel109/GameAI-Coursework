using UnityEngine;

public class SupportState : StateBase
{



    public override void Enter(AllyAgent agent) {
        base.Enter(agent);

        attachedAgent.GetComponent<WanderBehaviour>().enabled = false;

        attachedAgent.GetComponent<PathfindBehaviour>().enabled = true;

        AllyAgent closestInCombatGeneral = GameManager.Instance.AreAnyInCombat(attachedAgent);
        if (closestInCombatGeneral != null) {
            attachedAgent.GetComponent<PathfindBehaviour>().targetPosition = closestInCombatGeneral.transform.position;
        }

    }

    public override bool UpdateAndEvaluate(out string transition) {

        SteeringAgent closestEnemy = SteeringAgent.GetNearestAgent(attachedAgent.transform.position, GameData.Instance.enemies);
        if ((closestEnemy != null) && ((closestEnemy.transform.position - attachedAgent.transform.position).magnitude < Attack.AllyGunData.range)) {
            transition = "EngagingEnemy";
            return true;
        }

        AllyAgent closestInCombatGeneral = GameManager.Instance.AreAnyInCombat(attachedAgent);
        if (closestInCombatGeneral != null && (attachedAgent.transform.position - closestInCombatGeneral.transform.position).magnitude < 10.0f) {
            transition = "ArrivedAtSupport";
            return true;
        }

        if (closestInCombatGeneral != null) {

        }

        transition = "";
        return false;
    }

    public override void Exit() {
        attachedAgent.GetComponent<PathfindBehaviour>().enabled = false;
    }
}
