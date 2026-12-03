
using UnityEngine;

public class StateMachineRunner: MonoBehaviour {


    public StateMachine StateMachine;

    public float updateFrequency = 5f; // Update the FSM at 5Hz
    private float _updateTimer = 0.0f;




    public void SetStateMachine(StateMachine newStateMachine) {
        StateMachine = newStateMachine;
    }

    void OnEnable() {
        if (StateMachine != null) {
            StateMachine.Initialise();
        }
    }



    void Update() {

        if (StateMachine == null) return;

        _updateTimer += Time.deltaTime;
        if (_updateTimer >= 1f / updateFrequency) {
            _updateTimer = 0f;
            StateMachine.Update();
        }
    }

    void Exit() {
        StateMachine.states[StateMachine.currentState].Exit();
        StateMachine = null;
    }


}