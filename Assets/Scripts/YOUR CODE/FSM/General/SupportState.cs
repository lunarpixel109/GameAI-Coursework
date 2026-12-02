using UnityEngine;

public class SupportState : StateBase
{



    public override void Init(AllyAgent agent) {
        base.Init(agent);

        attachedAgent.GetComponent<WanderBehaviour>().enabled = false;
        attachedAgent.GetComponent<PathfindBehaviour>().enabled = true;

    }

    public override bool UpdateAndEvaluate(out string transition) {

        SteeringAgent closestEnemy = SteeringAgent.GetNearestAgent(attachedAgent.transform.position, GameData.Instance.enemies);
        if ((closestEnemy != null) && ((closestEnemy.transform.position - attachedAgent.transform.position).magnitude < Attack.AllyRocketData.range)) {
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
        throw new System.NotImplementedException();
    }
}
