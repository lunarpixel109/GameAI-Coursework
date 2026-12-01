using UnityEngine;

public class PawnAgent: AllyAgent {

    public GeneralAgent general;

    private ArriveBehaviour arrive;


    protected override void InitialiseFromStart() {
        general = GetNearestAgent(transform.position, GameData.Instance.allies.FindAll(agent => agent is GeneralAgent)) as GeneralAgent;
    }

    protected override void InitialiseFromAwake() {



        arrive = gameObject.AddComponent<ArriveBehaviour>();
        arrive.weight = 0.5f;

        gameObject.AddComponent<AvoidBehaviour>().weight = 1f;

        gameObject.name = "Pawn";


        base.InitialiseFromAwake();

    }

    protected override void CooperativeArbitration(float deltaTime) {

        arrive.targetPosition = general == null ? Vector3.zero : general.transform.position;

        attackType = Attack.AttackType.AllyGun;

        base.CooperativeArbitration(deltaTime);
    }

}