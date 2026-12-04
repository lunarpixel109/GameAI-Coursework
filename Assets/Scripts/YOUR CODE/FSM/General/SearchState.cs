
using Unity.Profiling;
using UnityEngine;

public class SearchState: StateBase {

    static ProfilerMarker _profilerMarkerUpdate = new ProfilerMarker("SearchState.UpdateAndEvaluate");

    public int numRandomSearchPoints = 5;
    public int currentSearchPointIndex = 0;

    public override void Enter(AllyAgent agent) {
        base.Enter(agent);

        attachedAgent.gameObject.GetComponent<PathfindBehaviour>().enabled = true;
        attachedAgent.gameObject.GetComponent<PathfindBehaviour>().targetPosition = new Vector3(Random.Range(0, Map.MapWidth), Random.Range(0, Map.MapHeight));
    }

    public override bool UpdateAndEvaluate(out string transition) {

        using (_profilerMarkerUpdate.Auto()) {
            Vector3 targetPosition = attachedAgent.gameObject.GetComponent<PathfindBehaviour>().targetPosition;

            if ((targetPosition - attachedAgent.transform.position).magnitude < 1.2f ||
                !GameData.Instance.Map.IsNavigatable((int)targetPosition.x, (int)targetPosition.y) ||
                attachedAgent.GetComponent<PathfindBehaviour>().path == null ||
                attachedAgent.GetComponent<PathfindBehaviour>().path.Count == 0) {
                attachedAgent.gameObject.GetComponent<PathfindBehaviour>().targetPosition =
                    new Vector3(Random.Range(0, Map.MapWidth), Random.Range(0, Map.MapHeight));
                currentSearchPointIndex++;
            }

            if (currentSearchPointIndex >= numRandomSearchPoints) {
                transition = "SearchComplete";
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
        attachedAgent.GetComponent<PathfindBehaviour>().enabled = false;
    }
}
