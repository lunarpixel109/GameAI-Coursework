using UnityEngine;

public class PawnAgent : AllyAgent {
    protected override void InitialiseFromAwake() {

        _role = Role.Pawn;

        gameObject.name = "PawnAgent";

        base.InitialiseFromAwake();
    }
}
