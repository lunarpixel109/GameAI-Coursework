using UnityEngine;

public class GeneralAgent : AllyAgent {

    protected override void InitialiseFromAwake() {
        gameObject.AddComponent<WanderBehaviour>().weight = 0.5f;
        gameObject.AddComponent<AvoidBehaviour>().weight = 1f;
        gameObject.AddComponent<SeekToMouse>().enabled = false;
    }




}
