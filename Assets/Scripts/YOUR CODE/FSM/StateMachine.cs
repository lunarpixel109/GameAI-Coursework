
using System.Collections.Generic;

public class StateMachine {

    public int currentState;

    public AllyAgent attachedAgent;

    public List<StateBase> states;

    public Dictionary<string, int> transitions = new Dictionary<string, int>();

    public void Initialise() {
        foreach (StateBase state in states) {
            state.stateMachine = this;
        }
    }

    public void Update() {
        states[currentState].Update();
        string transition;
        if (states[currentState].Evaluate(out transition)) {
            if (transitions.ContainsKey(transition)) {
                states[currentState].Exit();
                currentState = transitions[transition];
                states[currentState].Init(attachedAgent);
            }
        }
    }




}
