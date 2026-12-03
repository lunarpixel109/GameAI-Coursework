
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public struct Transition {
    public string TransitionName;
    public string FromState;
    public string ToState;
}

public class StateMachine {

    public string currentState;

    public AllyAgent attachedAgent;

    public Dictionary<string, StateBase> states;

    public List<Transition> transitions;


    public StateMachine(AllyAgent agent, Dictionary<string, StateBase> states, List<Transition> transitions) {
        this.attachedAgent = agent;
        this.states = states;
        this.transitions = transitions;
        this.currentState = states.First().Key;
    }

    public void Initialise() {
        states[currentState].Enter(attachedAgent);
    }

    public void Update() {
        string transition;
        if (states[currentState].UpdateAndEvaluate(out transition)) {
            if (transitions.Exists(t => t.TransitionName == transition)) {
                Transition t = transitions.Find(t => t.TransitionName == transition);
                states[currentState].Exit();
                currentState = t.ToState;
                states[currentState].Enter(attachedAgent);
            }
        }
    }

    public void ForceState(string stateName) {
        if (states.ContainsKey(stateName)) {
            states[currentState].Exit();
            currentState = stateName;
            states[currentState].Enter(attachedAgent);
        }
    }

    public void Exit() {
        states[currentState].Exit();
    }


}
