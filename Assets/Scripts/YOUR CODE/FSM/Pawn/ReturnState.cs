using Unity.Profiling;

public class ReturnState : StateBase {

    static ProfilerMarker _profilerMarkerUpdate = new ProfilerMarker("ReturnState.UpdateAndEvaluate");

    public int minTicksInReturn = 15;
    private int ticksInReturn = 0;


    public override void Enter(AllyAgent agent) {
        base.Enter(agent);

        attachedAgent.GetComponent<ArriveBehaviour>().enabled = false;
        attachedAgent.GetComponent<PathfindBehaviour>().enabled = true;

        attachedAgent.GetComponent<PathfindBehaviour>().targetPosition = agent.General.transform.position;

    }

    public override bool UpdateAndEvaluate(out string transition) {
        using (_profilerMarkerUpdate.Auto()) {

            ticksInReturn++;
            if (ticksInReturn >= minTicksInReturn &&
                ((Helpers.HasLineOfSight(attachedAgent.transform.position, attachedAgent.General.transform.position) ||
                  (attachedAgent.transform.position - attachedAgent.General.transform.position).magnitude < 4f))) {
                transition = "BackInRange";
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