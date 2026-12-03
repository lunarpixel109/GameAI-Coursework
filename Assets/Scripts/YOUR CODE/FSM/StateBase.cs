using UnityEngine;

public abstract class StateBase {

    public AllyAgent attachedAgent;

    /// <summary>
    /// Initialise the state with the given agent. This method is called when the state is entered.
    /// It is used to enable and configure the relavant behaviours
    /// </summary>
    /// <param name="agent">The agent attached to the StateMachine</param>
    public virtual void Enter(AllyAgent agent) {

        Debug.Log("Entered State: " + this.GetType().Name + " for agent: " + agent.name);

        attachedAgent = agent;
    }

    /// <summary>
    /// Evaluate the state and determine if a transition should occur. If a transition is required, the method should return true and set the transition parameter to the name of the transition.
    /// If no transition is required, the method should return false and set the transition parameter to "" even though the transition will be discarded.
    /// </summary>
    /// <param name="transition">The name of the transition</param>
    /// <returns>Whether the state should exit or not</returns>
    public abstract bool UpdateAndEvaluate(out string transition);

    /// <summary>
    /// Exit the state. This will disable the behaviours that were enabled in Init() and perform any other necessary cleanup.
    /// </summary>
    public abstract void Exit();
}
