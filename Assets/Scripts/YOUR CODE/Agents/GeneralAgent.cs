using UnityEngine;

public class GeneralAgent : AllyAgent
{
    protected override void InitialiseFromAwake() {

        _role = Role.General;

        gameObject.name = "GeneralAgent";


        base.InitialiseFromAwake();
    }
}
