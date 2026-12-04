public class ReturnState : StateBase {



    public override void Enter(AllyAgent agent) {
        base.Enter(agent);

        attachedAgent.GetComponent<ArriveBehaviour>().enabled = false;
        attachedAgent.GetComponent<PathfindBehaviour>().enabled = true;

        attachedAgent.GetComponent<PathfindBehaviour>().targetPosition = agent.General.transform.position;

    }

    public override bool UpdateAndEvaluate(out string transition) {

        if (Helpers.HasLineOfSight(attachedAgent.transform.position, attachedAgent.General.transform.position)) {
            transition = "BackInRange";
            return true;
        }
        transition = "";
        return false;

    }

    public override void Exit() {
        attachedAgent.GetComponent<PathfindBehaviour>().enabled = false;
    }
}