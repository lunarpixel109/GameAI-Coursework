using Unity.Profiling;
using UnityEngine;

public class FarWanderState : StateBase {

    static ProfilerMarker _profilerMarkerUpdate = new ProfilerMarker("FarWanderState.UpdateAndEvaluate");

    public int farWanderTicks = 0;
    public int maxFarWanderTicks = 150;

    public override void Enter(AllyAgent agent) {
        base.Enter(agent);

        attachedAgent.GetComponent<WanderBehaviour>().enabled = false;
        attachedAgent.GetComponent<PathfindBehaviour>().enabled = true;
        attachedAgent.GetComponent<AvoidBehaviour>().enabled = true;
        attachedAgent.GetComponent<ArriveBehaviour>().enabled = false;
        attachedAgent.GetComponent<HoldDistanceBehaviour>().enabled = false;

        // Pick a random point on the opposite corner of the map to wander to
        Vector3 currentPosition = attachedAgent.transform.position;
        Vector3 targetPosition = Vector3.zero;

        while (targetPosition == Vector3.zero ||
               !GameData.Instance.Map.IsNavigatable((int)targetPosition.x, (int)targetPosition.y)) {
            if (currentPosition.x < Map.MapWidth / 2) {
                targetPosition.x = Random.Range(Map.MapWidth / 2, Map.MapWidth + 1);
            }
            else if (currentPosition.x >= Map.MapWidth / 2) {
                targetPosition.x = Random.Range(0, Map.MapWidth / 2);
            }

            if (currentPosition.y < Map.MapHeight / 2) {
                targetPosition.y = Random.Range(Map.MapHeight / 2, Map.MapHeight + 1);
            }
            else if (currentPosition.y >= Map.MapHeight / 2) {
                targetPosition.y = Random.Range(0, Map.MapHeight / 2);
            }
        }



        attachedAgent.GetComponent<PathfindBehaviour>().targetPosition = targetPosition;
    }


    public override bool UpdateAndEvaluate(out string transition) {
        using (_profilerMarkerUpdate.Auto()) {
            // Evaluate the current state and determine if a transition is needed


            farWanderTicks++;

            if (farWanderTicks >= maxFarWanderTicks ||
                (attachedAgent.transform.position - attachedAgent.GetComponent<PathfindBehaviour>().targetPosition)
                .magnitude < 1.0f) {
                transition = "FarWanderComplete";
                return true;
            }

            // Do Enemy checks
            SteeringAgent closestEnemy =
                SteeringAgent.GetNearestAgent(attachedAgent.transform.position, GameData.Instance.enemies);
            if (closestEnemy != null) {
                bool hasLineOfSight =
                    Helpers.HasLineOfSight(attachedAgent.transform.position, closestEnemy.transform.position);
                var distanceToEnemy = (closestEnemy.transform.position - attachedAgent.transform.position).magnitude;
                if (distanceToEnemy <= Attack.AllyGunData.range && hasLineOfSight) {
                    // If the general can attack the enemy, transition to engaging state allowing the general
                    // to order pawns to attack the enemy
                    transition = "EngagingEnemy";
                    return true;
                }
            }

            // Do Support checks
            AllyAgent closestInCombatGeneral = GameManager.Instance.AreAnyInCombat(attachedAgent);
            if (closestInCombatGeneral != null) {
                // If there is an in-combat general, transition to supporting state
                transition = "SupportNeeded";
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