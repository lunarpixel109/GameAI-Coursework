using Unity.Profiling;
using UnityEngine;

public class PatrolState : StateBase {


    static ProfilerMarker _profilerMarkerUpdate = new ProfilerMarker("PatrolState.UpdateAndEvaluate");

    public Vector3 previousPosition;
    public Vector3 currentPosition;

    public int numTicksToWander = 150;
    public int ticksInWander = 0;


    public override void Enter(AllyAgent agent) {

        base.Enter(agent);

        GameManager.Instance.IssueOrder(attachedAgent, new () {
            targetCell = null,
            type = OrderType.StopAttack
        });

        agent.GetComponent<WanderBehaviour>().enabled = true;
        agent.GetComponent<AvoidBehaviour>().enabled = true;
    }

    public override bool UpdateAndEvaluate(out string transition) {

        using (_profilerMarkerUpdate.Auto()) {
            currentPosition = attachedAgent.transform.position;

            if (ticksInWander++ >= numTicksToWander) {
                ticksInWander = 0;
                transition = "ShouldSearch";
                return true;
            }

            var nearestEnemy =
                SteeringAgent.GetNearestAgent(attachedAgent.transform.position, GameData.Instance.enemies);
            if (nearestEnemy) {
                bool hasLineOfSight =
                    Helpers.HasLineOfSight(attachedAgent.transform.position, nearestEnemy.transform.position);
                var distanceToEnemy = (nearestEnemy.transform.position - attachedAgent.transform.position).magnitude;
                if (distanceToEnemy <= Attack.AllyGunData.range && hasLineOfSight) {
                    // If the general can attack the enemy, transition to engaging state allowing the general to order pawns to attack the enemy
                    transition = "EngagingEnemy";
                    return true;
                }
            }

            AllyAgent clostestInCombatGeneral = GameManager.Instance.AreAnyInCombat(attachedAgent);
            if (clostestInCombatGeneral != null) {
                transition = "SupportNeeded";
                return true;
            }

            transition = "";
            return false;
        }
    }


    public override void Exit() {
        attachedAgent.GetComponent<WanderBehaviour>().enabled = false;
        attachedAgent.GetComponent<AvoidBehaviour>().enabled = false;
    }
}
