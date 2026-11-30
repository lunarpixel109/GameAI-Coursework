using UnityEngine;

public class GeneralAgent : AllyAgent
{

    protected override void InitialiseFromAwake() {

        gameObject.name = "GeneralAgent";
        gameObject.AddComponent<WanderBehaviour>().weight = 0.5f;
        gameObject.AddComponent<AvoidBehaviour>().weight = 1f;

        base.InitialiseFromAwake();
    }

    protected override void CooperativeArbitration(float deltaTime) {

        attackType = Attack.AttackType.AllyRocket;

        base.CooperativeArbitration(deltaTime);
    }
}
