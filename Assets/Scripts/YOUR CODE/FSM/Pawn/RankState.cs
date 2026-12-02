public class RankState: StateBase {
    public override void Init(AllyAgent agent) {
        base.Init(agent);

        attachedAgent.GetComponent<ArriveBehaviour>().enabled = true;
        attachedAgent.GetComponent<ArriveBehaviour>().targetPosition = attachedAgent.transform.position;
    }

    public override bool UpdateAndEvaluate(out string transition) {

        Order? currentOrder = GameManager.Instance.RequestOrder(attachedAgent);
        if (currentOrder == null) {
            // No order has been issued, this shouldn't happen, but if it does, we should stay in this state and request a general
            attachedAgent.UpdateGeneral(GameManager.Instance.RequestGeneral(attachedAgent));
            transition = "";
            return false;
        }

        switch (currentOrder.Value.type) {
            case OrderType.Attack:
                transition = "StartAttack";
                return true;
            default:
                transition = "";
                return false;
        }

    }

    public override void Exit() {
        attachedAgent.GetComponent<ArriveBehaviour>().enabled = false;
    }
}