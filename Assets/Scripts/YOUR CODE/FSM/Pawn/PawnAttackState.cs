
public class PawnAttackState: StateBase {

    // Store previous flocking behaviour settings to restore them when exiting the attack state


    public override void Init(AllyAgent agent) {
        base.Init(agent);

        attachedAgent.GetComponent<ArriveBehaviour>().enabled = true;
        attachedAgent.GetComponent<ArriveBehaviour>().targetPosition = attachedAgent.General.transform.position + attachedAgent.General.transform.forward * 2.0f;

        // Change flocking spread when implemented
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
            case OrderType.StopAttack:
                transition = "FallBack";
                return true;
            default:
                transition = "";
                return false;
        }
    }

    public override void Exit() {
        // Clean up when exiting the attack state
        attachedAgent.GetComponent<ArriveBehaviour>().enabled = false;
    }
}