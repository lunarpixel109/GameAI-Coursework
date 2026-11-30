using UnityEngine;

public abstract class StateBase {

    public StateMachine stateMachine;

    public abstract void Init(SteeringAgent agent);
    public abstract bool Evaluate(out string transition);
    public abstract void Update();
    public abstract void Exit();
}
