using Unity.Profiling;
using UnityEngine;

public class SupportState : StateBase
{

    static ProfilerMarker _profilerMarkerUpdate = new ProfilerMarker("SupportState.UpdateAndEvaluate");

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

        using (_profilerMarkerUpdate.Auto()) {

            SteeringAgent closestEnemy =
                SteeringAgent.GetNearestAgent(attachedAgent.transform.position, GameData.Instance.enemies);
            bool hasLineOfSight = closestEnemy != null &&
                                  Helpers.HasLineOfSight(attachedAgent.transform.position,
                                      closestEnemy.transform.position);
            if ((closestEnemy != null) &&
                ((closestEnemy.transform.position - attachedAgent.transform.position).magnitude <
                 Attack.AllyGunData.range) && hasLineOfSight) {
                transition = "EngagingEnemy";
                return true;
            }

            AllyAgent closestInCombatGeneral = GameManager.Instance.AreAnyInCombat(attachedAgent);
            if (closestInCombatGeneral != null &&
                (attachedAgent.transform.position - closestInCombatGeneral.transform.position).magnitude < 2.0f) {
                transition = "ArrivedAtSupport";
                return true;
            }

            if (closestInCombatGeneral == null) {
                transition = "SupportCancelled";
                return true;
            }

            transition = "";
            return false;
        }
    }

    public override void Exit() {
        attachedAgent.GetComponent<PathfindBehaviour>().enabled = false;
    }
}
